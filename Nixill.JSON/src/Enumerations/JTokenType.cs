namespace Nixill.JSON.Enum;

[Flags]
public enum JTokenType
{
  None = 0,
  Whitespace = 1,
  Comment = 2,
  ObjectStart = 4,
  ObjectEnd = 8,
  ArrayStart = 16,
  ArrayEnd = 32,
  ObjectSeparator = 64,
  ValueSeparator = 128,
  ObjectKey = 256,
  NullValue = 512,
  TrueValue = 1024,
  FalseValue = 2048,
  NumericValue = 4096,
  StringValue = 8192,

  // Groups for token expectations:
  BooleanValue = TrueValue | FalseValue,
  RawValue = NullValue | BooleanValue | NumericValue | StringValue,
  ValueStart = ObjectStart | ArrayStart | RawValue,
  ObjectStarted = ObjectKey | ObjectEnd,
  ArrayStarted = ValueStart | ArrayEnd,
  ObjectKeyed = ObjectSeparator,
  ValueEndedInArray = ValueSeparator | ArrayEnd,
  ValueEndedInObject = ValueSeparator | ObjectEnd,

  // Internal use:
  ParsedToken = ObjectStart | ObjectEnd | ArrayStart | ArrayEnd | ObjectKey | RawValue
}