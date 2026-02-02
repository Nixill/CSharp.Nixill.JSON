using Nixill.JSON.Modules;

namespace Nixill.JSON.Exceptions;

public class JParsingException : Exception
{
  public JParsingException(string? message) : base(message)
  { }

  internal static string? EndOfInput(CharPosition cp)
    => $"Unexpected end of input after {PositionOf(cp)}";

  internal static object PositionOf(CharPosition cp)
    => $"line {cp.Line + 1} position {cp.Pos + 1}";

  internal static string UnexpectedCharacter(CharPosition cp)
    => $"Unexpected character at {PositionOf(cp)}: {cp.Char}";
}