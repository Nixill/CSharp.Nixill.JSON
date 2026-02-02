using Nixill.JSON.Enum;
using Nixill.JSON.Modules;

namespace Nixill.JSON.Tokens;

public readonly record struct JToken(string Contents, JTokenType TokenType, int Line, int Position)
{
  public JToken(string contents, JTokenType tokenType, CharPosition charPos) : this(contents, tokenType, charPos.Line, charPos.Pos) { }

  internal static JToken ArrayStart(int line, int pos) => new("[", JTokenType.ArrayStart, line, pos);
  internal static JToken ArrayEnd(int line, int pos) => new("]", JTokenType.ArrayEnd, line, pos);
  internal static JToken ObjectStart(int line, int pos) => new("{", JTokenType.ObjectStart, line, pos);
  internal static JToken ObjectEnd(int line, int pos) => new("}", JTokenType.ObjectEnd, line, pos);
  internal static JToken ObjectSeparator(int line, int pos) => new(":", JTokenType.ObjectSeparator, line, pos);
  internal static JToken ValueSeparator(int line, int pos) => new(",", JTokenType.ValueSeparator, line, pos);
  internal static JToken True(int line, int pos) => new("true", JTokenType.TrueValue, line, pos);
  internal static JToken False(int line, int pos) => new("false", JTokenType.FalseValue, line, pos);
  internal static JToken Null(int line, int pos) => new("null", JTokenType.NullValue, line, pos);

  internal static JToken ArrayStart(CharPosition charPos) => new("[", JTokenType.ArrayStart, charPos.Line, charPos.Pos);
  internal static JToken ArrayEnd(CharPosition charPos) => new("]", JTokenType.ArrayEnd, charPos.Line, charPos.Pos);
  internal static JToken ObjectStart(CharPosition charPos) => new("{", JTokenType.ObjectStart, charPos.Line, charPos.Pos);
  internal static JToken ObjectEnd(CharPosition charPos) => new("}", JTokenType.ObjectEnd, charPos.Line, charPos.Pos);
  internal static JToken ObjectSeparator(CharPosition charPos) => new(":", JTokenType.ObjectSeparator, charPos.Line, charPos.Pos);
  internal static JToken ValueSeparator(CharPosition charPos) => new(",", JTokenType.ValueSeparator, charPos.Line, charPos.Pos);
  internal static JToken True(CharPosition charPos) => new("true", JTokenType.TrueValue, charPos.Line, charPos.Pos);
  internal static JToken False(CharPosition charPos) => new("false", JTokenType.FalseValue, charPos.Line, charPos.Pos);
  internal static JToken Null(CharPosition charPos) => new("null", JTokenType.NullValue, charPos.Line, charPos.Pos);
}
