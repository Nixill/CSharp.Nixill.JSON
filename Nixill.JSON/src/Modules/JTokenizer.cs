using System.Globalization;
using System.Text.RegularExpressions;
using Nixill.JSON.Enum;
using Nixill.JSON.Exceptions;
using Nixill.JSON.Tokens;

namespace Nixill.JSON.Modules;

public static class JTokenizer
{
  const string WhitespaceChars = "  \r\n\v\t\f\u2028\u2029\uFEFF";
  const string ValueChars = "1234567890-.+NItnf\"\'";
  const string NumberChars = "1234567890-.+";
  const string InNumberChars = "1234567890-.+abcdefABCDEFxX";
  const string LineSeparators = "\n\r\u2029\u2029";

  public static IEnumerable<JToken> Tokenize(IEnumerable<char> input)
  {
    Stack<JToken> stack = [];

    JTokenType expectedTokenTypes = JTokenType.ValueStart;

    List<CharPosition> chars = [.. LineSplitter.GetPositions(input)];

    while (chars.Count > 0)
    {
      var cp = chars[0];
      char c = cp.Char;

      if (WhitespaceChars.Contains(c) || char.IsWhiteSpace(c))
      {
        yield return GetWhitespaceToken(ref chars);
      }
      else if (c == '/')
      {
        yield return GetCommentToken(ref chars);
      }
      else if (expectedTokenTypes.HasFlag(JTokenType.ArrayStart) && c == '[')
      {
        JToken t = JToken.ArrayStart(cp);
        yield return t;
        chars.RemoveAt(0);
        stack.Push(t);
        expectedTokenTypes = JTokenType.ArrayStarted;
      }
      else if (expectedTokenTypes.HasFlag(JTokenType.ArrayEnd) && c == ']')
      {
        yield return JToken.ArrayEnd(cp);
        chars.RemoveAt(0);
        stack.Pop();
        if (stack.TryPeek(out JToken t))
        {
          if (t.TokenType == JTokenType.ObjectStart) expectedTokenTypes = JTokenType.ValueEndedInObject;
          else if (t.TokenType == JTokenType.ArrayStart) expectedTokenTypes = JTokenType.ValueEndedInArray;
        }
        else expectedTokenTypes = JTokenType.None;
      }
      else if (expectedTokenTypes.HasFlag(JTokenType.ObjectStart) && c == '{')
      {
        JToken t = JToken.ObjectStart(cp);
        yield return t;
        chars.RemoveAt(0);
        stack.Push(t);
        expectedTokenTypes = JTokenType.ObjectStarted;
      }
      else if (expectedTokenTypes.HasFlag(JTokenType.ObjectEnd) && c == '}')
      {
        yield return JToken.ObjectEnd(cp);
        chars.RemoveAt(0);
        stack.Pop();
        if (stack.TryPeek(out JToken t))
        {
          if (t.TokenType == JTokenType.ObjectStart) expectedTokenTypes = JTokenType.ValueEndedInObject;
          else if (t.TokenType == JTokenType.ArrayStart) expectedTokenTypes = JTokenType.ValueEndedInArray;
        }
        else expectedTokenTypes = JTokenType.None;
      }
      else if (expectedTokenTypes.HasFlag(JTokenType.ObjectSeparator) && c == ':')
      {
        yield return JToken.ObjectSeparator(cp);
        chars.RemoveAt(0);
        expectedTokenTypes = JTokenType.ValueStart;
      }
      else if (expectedTokenTypes.HasFlag(JTokenType.ValueSeparator) && c == ',')
      {
        yield return JToken.ValueSeparator(cp);
        chars.RemoveAt(0);
        JToken t = stack.Peek();
        if (t.TokenType == JTokenType.ObjectStart) expectedTokenTypes = JTokenType.ObjectStarted;
        else if (t.TokenType == JTokenType.ArrayStart) expectedTokenTypes = JTokenType.ArrayStarted;
      }
      else if (expectedTokenTypes.HasFlag(JTokenType.ObjectKey) && IsObjectKeyStartCharacter(c))
      {
        yield return GetObjectKeyToken(ref chars);
        expectedTokenTypes = JTokenType.ObjectKeyed;
      }
      else if (expectedTokenTypes.HasFlag(JTokenType.RawValue) && ValueChars.Contains(c))
      {
        yield return GetValueToken(ref chars);
        if (stack.TryPeek(out JToken t))
        {
          if (t.TokenType == JTokenType.ObjectStart) expectedTokenTypes = JTokenType.ValueEndedInObject;
          else if (t.TokenType == JTokenType.ArrayStart) expectedTokenTypes = JTokenType.ValueEndedInArray;
        }
        else expectedTokenTypes = JTokenType.None;
      }
      else throw new JParsingException(JParsingException.UnexpectedCharacter(cp));
    }

    if (stack.TryPeek(out var token))
    {
      if (token.TokenType == JTokenType.ObjectStart) throw new JParsingException($"Unclosed object beginning at line {token.Line + 1} position {token.Position + 1}");
      if (token.TokenType == JTokenType.ArrayStart) throw new JParsingException($"Unclosed array beginning at line {token.Line + 1} position {token.Position + 1}");
    }
  }

  static JToken GetWhitespaceToken(ref List<CharPosition> input)
    => ExtractToken(ref input, input.Until(cp => !(char.IsWhiteSpace(cp.Char) || cp.Char == '\uFEFF')),
      JTokenType.Whitespace);

  static JToken GetCommentToken(ref List<CharPosition> input)
  {
    if (input[1].Char == '*')
    {
      var localInput = input;

      var commentLength = Enumerable
        .Range(2, input.Count - 3)
        .Select(i => localInput[i..(i + 1)])
        .Until(cps => cps[0].Char == '*' && cps[1].Char == '/')
        .Count() + 3;

      JToken token = ExtractToken(ref input, commentLength, JTokenType.Comment);
      if (!token.Contents.EndsWith("*/")) throw new JParsingException($"Unterminated block comment beginning at {JParsingException.PositionOf(input[0])}");
      return token;
    }
    else if (input[1].Char == '/')
    {
      return ExtractToken(ref input, input.Until(cp => LineSeparators.Contains(cp.Char)), JTokenType.Comment);
    }
    else throw new JParsingException(JParsingException.UnexpectedCharacter(input[1]));
  }

  static JToken GetObjectKeyToken(ref List<CharPosition> input)
  {
    if (input[0].Char == '\'' || input[0].Char == '\"')
    {
      return GetStringToken(ref input) with { TokenType = JTokenType.ObjectKey };
    }

    var unescaped = ResolveEscapes(input)
      .Until(cr => !IsIdentifierPartCharacter(cr.Char));

    return ExtractToken(ref input, unescaped, JTokenType.ObjectKey);
  }

  static JToken GetValueToken(ref List<CharPosition> input)
  {
    if (input[0].Char == 'n') return GetTokenIf(ref input, "null", JToken.Null);
    if (input[0].Char == 't') return GetTokenIf(ref input, "true", JToken.True);
    if (input[0].Char == 'f') return GetTokenIf(ref input, "false", JToken.False);
    if (input[0].Char == 'N') return GetTokenIf(ref input, "NaN", Numeric("NaN"));
    if (input[0].Char == 'I') return GetTokenIf(ref input, "Infinity", Numeric("Infinity"));

    if ("+-".Contains(input[0].Char))
    {
      char c = input[0].Char;
      if (input.Count == 1) throw new JParsingException(JParsingException.EndOfInput(input[0]));
      if (input[1].Char == 'N') return GetTokenIf(ref input, $"{c}NaN", Numeric($"{c}NaN"));
      if (input[1].Char == 'I') return GetTokenIf(ref input, $"{c}Infinity", Numeric($"{c}Infinity"));
    }

    if (NumberChars.Contains(input[0].Char)) return GetNumericToken(ref input);
    if ("\"\'".Contains(input[0].Char)) return GetStringToken(ref input);

    throw new JParsingException(JParsingException.UnexpectedCharacter(input[0]));
  }

  static JToken GetTokenIf(ref List<CharPosition> input, string expected, Func<CharPosition, JToken> tokenFunc)
  {
    foreach (int i in Enumerable.Range(0, expected.Length))
    {
      if (input.Count < i + 1) throw new JParsingException(JParsingException.EndOfInput(input.Last()));
      if (input[i].Char != expected[i]) throw new JParsingException(JParsingException.UnexpectedCharacter(input[i]));
    }

    JToken token = tokenFunc(input[0]);
    input = input[expected.Length..];
    return token;
  }

  static Func<CharPosition, JToken> Numeric(string content) => cp => new JToken(content, JTokenType.NumericValue, cp);

  static JToken GetNumericToken(ref List<CharPosition> input) => ExtractToken(ref input, GetNumberChars(input), JTokenType.NumericValue);

  static IEnumerable<CharPosition> GetNumberChars(List<CharPosition> chars)
  {
    List<CharPosition> numChars = [.. chars.Until(cp => !InNumberChars.Contains(cp.Char))];

    bool isEndOfInput = (chars.Count == numChars.Count);
    CharPosition errorCP = (isEndOfInput) ? numChars[^1] : chars[numChars.Count];

    // Get the sign first
    if ("+-".Contains(numChars[0].Char))
    {
      yield return numChars[0];
      numChars.RemoveAt(0);
    }

    // Hex numbers!
    if (numChars.Count >= 2 && numChars[0].Char == '0' && "Xx".Contains(numChars[1].Char))
    {
      yield return numChars[0];
      numChars.RemoveAt(0);
      yield return numChars[0];
      numChars.RemoveAt(0);

      if (numChars.Count == 0)
        if (isEndOfInput) throw new JParsingException(JParsingException.EndOfInput(errorCP));
        else throw new JParsingException(JParsingException.UnexpectedCharacter(errorCP));

      foreach (var cp in numChars)
      {
        if (!char.IsAsciiHexDigit(cp.Char)) throw new JParsingException(JParsingException.UnexpectedCharacter(cp));
        yield return cp;
      }

      yield break;
    }

    // Non-hex numbers!
    bool dotAllowed = true;
    bool expAllowed = true;

    while (numChars.Count > 0)
    {
      CharPosition cp = numChars[0];
      numChars.RemoveAt(0);

      if (char.IsAsciiDigit(cp.Char)) yield return cp;
      else if (dotAllowed && cp.Char == '.')
      {
        yield return cp;
        dotAllowed = false;
      }
      else if (expAllowed && "Ee".Contains(cp.Char))
      {
        yield return cp;
        if (numChars.Count > 0 && "+-".Contains(numChars[0].Char))
        {
          yield return numChars[0];
          numChars.RemoveAt(0);
        }
        if (numChars.Count == 0)
          if (isEndOfInput) throw new JParsingException(JParsingException.EndOfInput(errorCP));
          else throw new JParsingException(JParsingException.UnexpectedCharacter(errorCP));
      }
      else throw new JParsingException(JParsingException.UnexpectedCharacter(cp));
    }
  }

  static JToken GetStringToken(ref List<CharPosition> input)
  {
    char firstChar = input[0].Char;
    var unescaped = ResolveEscapes(input).Until(cr => cr.Char == firstChar && cr.Range.End.Value - cr.Range.Start.Value == 1, 1);
    return ExtractToken(ref input, unescaped.Last().Range.End.Value + 1, JTokenType.StringValue);
  }

  static IEnumerable<(char Char, Range Range)> ResolveEscapes(List<CharPosition> input)
  {
    for (int i = 0; i < input.Count; i++)
    {
      if (input[i].Char != '\\') { yield return (input[i].Char, i..(i + 1)); continue; }
      if (i == input.Count - 1) throw new JParsingException(JParsingException.EndOfInput(input[0]));

      char escapedChar = input[i + 1].Char;
      if (escapedChar.IsOneOf(@"'""\bfnrtv"))
      {
        yield return (Regex.Unescape(input[..2].FormString())[0], i..(i + 2));
        i++;
        continue;
      }

      // \0 cannot be followed by another digit.
      if (escapedChar == '0')
      {
        if (input.Count > i + 2 && char.IsAsciiDigit(input[i + 2].Char)) throw new JParsingException(JParsingException.UnexpectedCharacter(input[i + 2]));
        yield return ('\0', i..(i + 2));
        i++;
        continue;
      }

      if (escapedChar.IsOneOf("\n\u2028\u2029"))
      {
        yield return (escapedChar, i..(i + 2));
        continue;
      }

      if (escapedChar == '\r')
      {
        yield return (escapedChar, i..(i + 2));
        if (input.Count > i + 2 && input[i + 2].Char == '\n')
        {
          yield return ('\n', (i + 2)..(i + 3));
          i++;
        }
        i++;
        continue;
      }

      if (escapedChar == 'x')
      {
        if (i >= input.Count - 3) throw new JParsingException(JParsingException.EndOfInput(input.Last()));
        yield return (Regex.Unescape(input[..4].FormString())[0], i..(i + 4));
        i += 3;
        continue;
      }

      else if (input[i + 1].Char == 'u')
      {
        if (i >= input.Count - 5) throw new JParsingException(JParsingException.EndOfInput(input.Last()));
        yield return (Regex.Unescape(input[..6].FormString())[0], i..(i + 6));
        i += 5;
        continue;
      }

      throw new JParsingException(JParsingException.UnexpectedCharacter(input[i + 1]));
    }
  }

  static string FormString(this IEnumerable<CharPosition> chars)
    => new string([.. chars.Select(cp => cp.Char)]);

  static string FormString(this IEnumerable<(char Char, Range Range)> chars)
    => new string([.. chars.Select(cp => cp.Char)]);

  static JToken ExtractToken(ref List<CharPosition> input, int length, JTokenType tokenType)
  {
    JToken token = new JToken(input[..length].FormString(), tokenType, input[0]);
    input = input[length..];
    return token;
  }

  static JToken ExtractToken(ref List<CharPosition> input, IEnumerable<CharPosition> extraction, JTokenType tokenType)
  {
    input = input[extraction.Count()..];
    return new JToken(extraction.FormString(), tokenType, extraction.First());
  }

  static JToken ExtractToken(ref List<CharPosition> input, IEnumerable<(char Char, Range Range)> extraction, JTokenType tokenType)
    => ExtractToken(ref input, extraction.Last().Range.End.Value, tokenType);

  static bool IsObjectKeyStartCharacter(char c)
    => c == '\"' || c == '\'' || c == '\\' || IsIdentifierStartCharacter(c);

  static bool IsIdentifierStartCharacter(char c)
    => c == '$' || c == '_'
      || CharUnicodeInfo.GetUnicodeCategory(c).IsOneOf(
        UnicodeCategory.UppercaseLetter,
        UnicodeCategory.LowercaseLetter,
        UnicodeCategory.TitlecaseLetter,
        UnicodeCategory.ModifierLetter,
        UnicodeCategory.OtherLetter,
        UnicodeCategory.LetterNumber
      );

  static bool IsIdentifierPartCharacter(char c)
    => c == '$' || c == '_'
      || CharUnicodeInfo.GetUnicodeCategory(c).IsOneOf(
        UnicodeCategory.UppercaseLetter,
        UnicodeCategory.LowercaseLetter,
        UnicodeCategory.TitlecaseLetter,
        UnicodeCategory.ModifierLetter,
        UnicodeCategory.OtherLetter,
        UnicodeCategory.LetterNumber,
        UnicodeCategory.NonSpacingMark,
        UnicodeCategory.SpacingCombiningMark,
        UnicodeCategory.DecimalDigitNumber,
        UnicodeCategory.ConnectorPunctuation
      );
}
