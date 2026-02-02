namespace Nixill.JSON.Modules;

public static class StringParser
{
  /// <summary>
  ///   Parses a raw value into a string, removing enclosing quotes and
  ///   unescaping characters.
  /// </summary>
  /// <remarks>
  ///   Accepts double-quoted strings, single-quoted strings, or unquoted
  ///   strings. The ending quotes must match. Quotes that are part of the
  ///   string value must be escaped, unless the opposite type of quote
  ///   encloses the value.
  /// </remarks>
  /// <param name="input">The input string.</param>
  /// <exception cref="FormatException">
  ///   The input isn't a valid raw string.
  /// </exception>
  /// <returns>The parsed string.</returns>
  public static string ParseValue(string input)
  {
    if (input.Length == 0) return input;

    var reversed = input.Reverse();
    char? allowedQuote = null;
    char? matchQuote = null;

    if (input[0] == '"' || input[0] == '\'')
    {
      if (input[0] == '"') (allowedQuote, matchQuote) = ('\'', '"');
      else if (input[0] == '\'') (allowedQuote, matchQuote) = ('"', '\'');

      if (input.Length == 1) throw new FormatException("String is only an unescaped quote character.");
      if (reversed.First() != matchQuote) throw new FormatException("Quotes don't match.");
      bool evenBS = true;

      foreach (char chr in reversed.Skip(1))
      {
        if (chr == '\\') evenBS = !evenBS;
        else break;
      }

      if (!evenBS) throw new FormatException("Closing quote is escaped.");

      input = input[1..^1];
    }

    return new string(ParseChars(input, allowedQuote).ToArray());
  }

  static Dictionary<char, char> EscapeChars = new Dictionary<char, char>
  {
    ['b'] = '\b',
    ['f'] = '\f',
    ['n'] = '\n',
    ['r'] = '\r',
    ['t'] = '\t',
    ['v'] = '\v'
  };
  static char[] LineSeparators = ['\n', '\u2028', '\u2029'];
  static char[] LineSeparatorsWithCR = ['\n', '\r', '\u2028', '\u2029'];

  static IEnumerable<char> ParseChars(IEnumerable<char> chars, char? allowedQuote)
  {
    IEnumerator<char> enumerator = chars.GetEnumerator();
    bool move = true;

    while (!move || enumerator.MoveNext())
    {
      move = true;
      if (enumerator.Current == '\\')
      {
        if (!enumerator.MoveNext()) throw new FormatException("String ends with incomplete escape sequence");
        else if (enumerator.Current == 'x') yield return GetChar(enumerator, 2);
        else if (enumerator.Current == 'u') yield return GetChar(enumerator, 4);
        else if (EscapeChars.ContainsKey(enumerator.Current)) yield return EscapeChars[enumerator.Current];
        else if (enumerator.Current == '0')
        {
          yield return '\0';
          if (!enumerator.MoveNext()) yield break;
          if (enumerator.Current >= '0' && enumerator.Current <= '9')
            throw new FormatException("Null literal followed by digit");
          move = false;
        }
        else if (LineSeparators.Contains(enumerator.Current)) { }
        else if (enumerator.Current == '\r')
        {
          yield return '\r';
          if (!enumerator.MoveNext()) yield break; // not an error
          move = enumerator.Current == '\n';
          if (move) yield return '\n';
        }
        else yield return enumerator.Current;
      }
      else if (enumerator.Current == '"' && allowedQuote != '"')
        throw new FormatException("Double quote outside single quoted string");
      else if (enumerator.Current == '\'' && allowedQuote != '\'')
        throw new FormatException("Single quote outside double quoted string");
      else if (LineSeparatorsWithCR.Contains(enumerator.Current))
        throw new FormatException("Line separator within string");
      else yield return enumerator.Current;
    }
  }

  static char GetChar(IEnumerator<char> enumerator, int reads)
  {
    string str = new string(GetCharEnumerable(enumerator, reads).ToString());
    return Convert.ToChar(Convert.ToUInt16(str, 16));
  }

  static IEnumerable<char> GetCharEnumerable(IEnumerator<char> enumerator, int reads)
  {
    for (int i = 0; i < reads; i++)
    {
      if (!enumerator.MoveNext()) throw new FormatException("String ends with incomplete hex code");
      yield return enumerator.Current;
    }
  }

  /// <summary>
  ///   Formats a string into a raw value, escaping characters and adding
  ///   enclosing quotes if desired.
  /// </summary>
  /// <param name="input">The input string.</param>
  /// <param name="quoteMode">Which quotes to use.</param>
  /// <returns>The raw string value.</returns>
  public static string FormatValue(string input, QuoteMode quoteMode)
  {
    string str = new string(FormatChars(input, quoteMode).ToArray());
    switch (quoteMode)
    {
      case QuoteMode.SingleQuotes: return $"'{str}'";
      case QuoteMode.DoubleQuotes: return $"\"{str}\"";
      default: return str;
    }
  }

  static Dictionary<char, char> UnescapeChars = new Dictionary<char, char>
  {
    ['\b'] = 'b',
    ['\f'] = 'f',
    ['\n'] = 'n',
    ['\r'] = 'r',
    ['\t'] = 't',
    ['\v'] = 'v',
    ['\\'] = '\\'
  };

  static IEnumerable<char> FormatChars(IEnumerable<char> input, QuoteMode quoteMode)
  {
    IEnumerator<char> enumerator = input.GetEnumerator();

    while (enumerator.MoveNext())
    {
      if (UnescapeChars.ContainsKey(enumerator.Current))
      {
        yield return '\\';
        yield return UnescapeChars[enumerator.Current];
      }
      else if (enumerator.Current == '\'')
      {
        if (quoteMode != QuoteMode.DoubleQuotes) yield return '\\';
        yield return '\'';
      }
      else if (enumerator.Current == '"')
      {
        if (quoteMode != QuoteMode.SingleQuotes) yield return '\\';
        yield return '"';
      }
      else if (enumerator.Current == '\0')
      {
        yield return '\\';
        yield return 'u';
        yield return '0';
        yield return '0';
        yield return '0';
        yield return '0';
      }
      else if (enumerator.Current == '\u2028' || enumerator.Current == '\u2029')
      {
        yield return '\\';
        yield return 'u';
        yield return '2';
        yield return '0';
        yield return '2';
        yield return (enumerator.Current == '\u2028' ? '8' : '9');
      }
      else yield return enumerator.Current;
    }
  }
}

public enum QuoteMode
{
  NoQuotes = 0,
  SingleQuotes = 1,
  DoubleQuotes = 2
}