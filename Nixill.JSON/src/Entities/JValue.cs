using Nixill.JSON.Modules;

namespace Nixill.JSON.Structure;

/// <inheritdoc/>
/// <summary>
///   A singleton class that represents a null JSON value. Use
///   <see cref="JNull.Instance"/> to obtain the instance of this type.
/// </summary>
public class JNull : JItem
{
  private JNull() { }

  /// <summary>
  ///   Returns the single JNull instance.
  /// </summary>
  public static readonly JNull Instance = new();

  /// <summary>
  ///   Returns true, as this item is <see cref="JNull.Instance"/>.
  /// </summary>
  public override bool IsNull => true;

  /// <summary>
  ///   Returns true, as this item is <see cref="JNull.Instance"/>.
  /// </summary>
  public override bool IsUntrue => true;

  /// <summary>
  ///   Returns the literal string "<c>null</c>".
  /// </summary>
  /// <returns>"<c>null</c>"</returns>
  public override string ToJsonString() => "null";

  /// <summary>
  ///   Returns whether or not <paramref name="obj"/> is <see cref="Instance"/>.
  /// </summary>
  /// <param name="obj">The object to compare.</param>
  /// <returns>
  ///   <see langword="true"/> iff <paramref name="obj"/> is <see cref="Instance"/>.
  /// </returns>
  public override bool Equals(object? obj) => obj is JNull;

  /// <summary>
  ///   Returns 237237237 as the hash code for the JNull instance.
  /// </summary>
  /// <returns>237237237</returns>
  public override int GetHashCode() => 237237237;

  /// <summary>
  ///   Returns whether or not <paramref name="obj"/> is <see langword="null"/>
  ///   or <see cref="Instance"/>.
  /// </summary>
  /// <param name="obj">The object to compare.</param>
  /// <returns>
  ///   <see langword="true"/> iff <paramref name="obj"/> is <see langword="null"/>
  ///   or <see cref="Instance"/>.
  /// </returns>
  public override bool ValueEquals(object? obj) => obj is null || obj is JNull;
}

/// <inheritdoc/>
/// <summary>
///   Base class for numeric, string, and boolean JSON values.
/// </summary>
/// <typeparam name="T">The implementing class itself.</typeparam>
public abstract class JValue<T> : JItem, IEquatable<T>, IComparable<T> where T : JValue<T>
{
  /// <summary>
  ///   The raw value as the originally-entered JSON text. 
  /// </summary>
  public readonly string RawValue;

  internal JValue(string rawValue) => RawValue = rawValue;

  public abstract bool Equals(T? item);
  public abstract override bool Equals(object? other);
  public abstract override int GetHashCode();
  public abstract int CompareTo(T? other);
}

/// <summary>
///   Represents a string JSON value.
/// </summary>
public class JString : JValue<JString>
{
  /// <summary>
  ///   The actual value of the string.
  /// </summary>
  public readonly string Value;

  /// <summary>
  ///   Constructs a new JString from a given string value.
  /// </summary>
  /// <param name="value"></param>
  public JString(string value) : base(StringParser.FormatValue(value, QuoteMode.DoubleQuotes))
  {
    Value = value;
  }

  internal JString(string value, bool _) : base(value)
  {
    Value = StringParser.ParseValue(value);
  }

  /// <summary>
  ///   Returns the string value of this JString.
  /// </summary>
  /// <returns>The value.</returns>
  public override string AsString() => Value;

  /// <summary>
  ///   Returns <see langword="true"/>, as this object is a JString.
  /// </summary>
  public override bool IsString => true;

  /// <summary>
  ///   Returns this string as a JSON string.
  /// </summary>
  /// <returns>The JSON value of this string.</returns>
  public override string ToJsonString() => ToJsonString(QuoteMode.DoubleQuotes);

  /// <summary>
  ///   Returns this string as a JSON string.
  /// </summary>
  /// <param name="quoteMode">Which quoting mode to use.</param>
  /// <remarks>
  ///   The only valid <see cref="QuoteMode"/> for original JSON is
  ///   <see cref="QuoteMode.DoubleQuotes"/>. However,
  ///   <see cref="QuoteMode.SingleQuotes"/> is valid for JSON5 output and
  ///   can be re-parsed. <see cref="QuoteMode.NoQuotes"/> is not valid.
  /// </remarks>
  /// <returns>The formatted string.</returns>
  public string ToJsonString(QuoteMode quoteMode) => StringParser.FormatValue(Value, quoteMode);

  public override bool Equals(JString? item) => item != null && this.Value == item.Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override int CompareTo(JString? other) => other is null ? 1 : Value.CompareTo(other.Value);
  public override bool Equals(object? other) => other is null ? false :
    other is JString js ? this.Value == js.Value : false;

  public override bool ValueEquals(object? obj)
  {
    if (obj is null) return false;
    if (obj is JString js) return this.Equals(js);
    if (obj is string str) return this.Value == str;
    return false;
  }
}

public class JBool : JValue<JBool>
{
  public readonly bool Value;

  private JBool(bool value) : base(value ? "true" : "false")
  {
    Value = value;
  }

  public static readonly JBool TrueInstance = new(true);
  public static readonly JBool FalseInstance = new(false);
  public static JBool From(bool value) => value ? TrueInstance : FalseInstance;

  public override bool AsBool() => Value;
  public override bool IsBool => true;
  public override bool IsTrue => Value;
  public override bool IsFalse => !Value;
  public override bool IsUntrue => !Value;

  public override string ToJsonString() => RawValue;

  public override bool Equals(JBool? item) => item != null && this.Value == item.Value;
  public override bool Equals(object? other) => (other is null) ? false :
    (other is JBool jb) ? this.Value == jb.Value : false;
  public override bool ValueEquals(object? other) => (other is null) ? false :
    (other is JBool jb) ? this.Value == jb.Value :
    (other is bool b) ? this.Value == b : false;
  public override int GetHashCode() => this.Value ? -237902983 : 237874895;
  public override int CompareTo(JBool? other) => (other is null) ? 1 :
    this.Value ? (other!.Value ? 0 : 1) : (other!.Value ? -1 : 0);
}