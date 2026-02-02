using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Nixill.JSON.Structure;

/// <summary>
///   A JSON item that represents a single numeric value of arbitrary type.
/// </summary>
public partial class JNumber : JValue<JNumber>
{
  /// <summary>
  ///   Constructs a JNumber from a <see langword="float"/>.
  /// </summary>
  /// <param name="number">The number.</param>
  public JNumber(float number) : base(number.ToString()) { }

  /// <summary>
  ///   Constructs a JNumber from a <see langword="double"/>.
  /// </summary>
  /// <param name="number">The number.</param>
  public JNumber(double number) : base(number.ToString()) { }

  /// <summary>
  ///   Constructs a JNumber from a <see langword="decimal"/>.
  /// </summary>
  /// <param name="number">The number.</param>
  public JNumber(decimal number) : base(number.ToString()) { }

  /// <summary>
  ///   Constructs a JNumber from a <see langword="byte"/>.
  /// </summary>
  /// <param name="number">The number.</param>
  public JNumber(byte number) : base(number.ToString()) { }

  /// <summary>
  ///   Constructs a JNumber from a <see langword="sbyte"/>.
  /// </summary>
  /// <param name="number">The number.</param>
  public JNumber(sbyte number) : base(number.ToString()) { }

  /// <summary>
  ///   Constructs a JNumber from a <see langword="short"/>.
  /// </summary>
  /// <param name="number">The number.</param>
  public JNumber(short number) : base(number.ToString()) { }

  /// <summary>
  ///   Constructs a JNumber from a <see langword="ushort"/>.
  /// </summary>
  /// <param name="number">The number.</param>
  public JNumber(ushort number) : base(number.ToString()) { }

  /// <summary>
  ///   Constructs a JNumber from a <see langword="int"/>.
  /// </summary>
  /// <param name="number">The number.</param>
  public JNumber(int number) : base(number.ToString()) { }

  /// <summary>
  ///   Constructs a JNumber from a <see langword="uint"/>.
  /// </summary>
  /// <param name="number">The number.</param>
  public JNumber(uint number) : base(number.ToString()) { }

  /// <summary>
  ///   Constructs a JNumber from a <see langword="nint"/>.
  /// </summary>
  /// <param name="number">The number.</param>
  public JNumber(nint number) : base(number.ToString()) { }

  /// <summary>
  ///   Constructs a JNumber from a <see langword="nuint"/>.
  /// </summary>
  /// <param name="number">The number.</param>
  public JNumber(nuint number) : base(number.ToString()) { }

  /// <summary>
  ///   Constructs a JNumber from a <see langword="long"/>.
  /// </summary>
  /// <param name="number">The number.</param>
  public JNumber(long number) : base(number.ToString()) { }

  /// <summary>
  ///   Constructs a JNumber from a <see langword="ulong"/>.
  /// </summary>
  /// <param name="number">The number.</param>
  public JNumber(ulong number) : base(number.ToString()) { }

  /// <summary>
  ///   Constructs a JNumber from a <see cref="BigInteger"/>.
  /// </summary>
  /// <param name="number">The number.</param>
  public JNumber(BigInteger number) : base(number.ToString()) { }

  internal JNumber(string rawValue) : base(rawValue)
  {
    if (!NumberTest().IsMatch(rawValue)) throw new FormatException("The number you have provided isn't a valid number.");
  }


  /// <summary>
  ///   Attempts to get this number as a <see langword="byte"/>.
  /// </summary>
  /// <returns>The byte.</returns>
  /// <exception cref="FormatException">
  ///   The number cannot be parsed as a byte.
  /// </exception>
  public override byte AsByte() => ParseTo<byte>(RawValue, true);

  /// <summary>
  ///   Attempts to get this number as a <see langword="sbyte"/>.
  /// </summary>
  /// <returns>The sbyte.</returns>
  /// <exception cref="FormatException">
  ///   The number cannot be parsed as a sbyte.
  /// </exception>
  public override sbyte AsSByte() => ParseTo<sbyte>(RawValue, true);

  /// <summary>
  ///   Attempts to get this number as a <see langword="short"/>.
  /// </summary>
  /// <returns>The short.</returns>
  /// <exception cref="FormatException">
  ///   The number cannot be parsed as a short.
  /// </exception>
  public override short AsShort() => ParseTo<short>(RawValue, true);

  /// <summary>
  ///   Attempts to get this number as a <see langword="ushort"/>.
  /// </summary>
  /// <returns>The ushort.</returns>
  /// <exception cref="FormatException">
  ///   The number cannot be parsed as a ushort.
  /// </exception>
  public override ushort AsUShort() => ParseTo<ushort>(RawValue, true);

  /// <summary>
  ///   Attempts to get this number as an <see langword="int"/>.
  /// </summary>
  /// <returns>The int.</returns>
  /// <exception cref="FormatException">
  ///   The number cannot be parsed as an int.
  /// </exception>
  public override int AsInt() => ParseTo<int>(RawValue, true);

  /// <summary>
  ///   Attempts to get this number as a <see langword="uint"/>.
  /// </summary>
  /// <returns>The uint.</returns>
  /// <exception cref="FormatException">
  ///   The number cannot be parsed as a uint.
  /// </exception>
  public override uint AsUInt() => ParseTo<uint>(RawValue, true);

  /// <summary>
  ///   Attempts to get this number as an <see langword="nint"/>.
  /// </summary>
  /// <returns>The nint.</returns>
  /// <exception cref="FormatException">
  ///   The number cannot be parsed as an nint.
  /// </exception>
  public override nint AsNInt() => ParseTo<nint>(RawValue, true);

  /// <summary>
  ///   Attempts to get this number as an <see langword="nuint"/>.
  /// </summary>
  /// <returns>The nuint.</returns>
  /// <exception cref="FormatException">
  ///   The number cannot be parsed as an nuint.
  /// </exception>
  public override nuint AsNUInt() => ParseTo<nuint>(RawValue, true);

  /// <summary>
  ///   Attempts to get this number as a <see langword="long"/>.
  /// </summary>
  /// <returns>The long.</returns>
  /// <exception cref="FormatException">
  ///   The number cannot be parsed as a long.
  /// </exception>
  public override long AsLong() => ParseTo<long>(RawValue, true);

  /// <summary>
  ///   Attempts to get this number as a <see langword="ulong"/>.
  /// </summary>
  /// <returns>The ulong.</returns>
  /// <exception cref="FormatException">
  ///   The number cannot be parsed as a ulong.
  /// </exception>
  public override ulong AsULong() => ParseTo<ulong>(RawValue, true);

  /// <summary>
  ///   Attempts to get this number as a <see langword="BigInteger"/>.
  /// </summary>
  /// <returns>The BigInteger.</returns>
  /// <exception cref="FormatException">
  ///   The number cannot be parsed as a BigInteger.
  /// </exception>
  public override BigInteger AsBigInteger() => ParseTo<BigInteger>(RawValue, true);

  /// <summary>
  ///   Attempts to get this number as a <see langword="float"/>.
  /// </summary>
  /// <returns>The float.</returns>
  /// <exception cref="FormatException">
  ///   The number cannot be parsed as a float.
  /// </exception>
  public override float AsFloat() => ParseTo<float>(RawValue);

  /// <summary>
  ///   Attempts to get this number as a <see langword="double"/>.
  /// </summary>
  /// <returns>The double.</returns>
  /// <exception cref="FormatException">
  ///   The number cannot be parsed as a double.
  /// </exception>
  public override double AsDouble() => ParseTo<double>(RawValue);

  /// <summary>
  ///   Attempts to get this number as a <see langword="decimal"/>.
  /// </summary>
  /// <returns>The decimal.</returns>
  /// <exception cref="FormatException">
  ///   The number cannot be parsed as a decimal.
  /// </exception>
  public override decimal AsDecimal() => ParseTo<decimal>(RawValue);

  /// <summary>
  ///   Returns a string representation of this JNumber.
  /// </summary>
  /// <remarks>
  ///   If this JNumber was parsed from a string, it is returned as
  ///   entered. Otherwise, the ToString representation of the input
  ///   number, from its original data type, is returned.
  /// </remarks>
  /// <returns>The JNumber as a string.</returns>
  public override string ToJsonString() => RawValue;

  /// <summary>
  ///   Returns whether this JNumber represents the same value as another
  ///   JNumber.
  /// </summary>
  /// <param name="item">The other JNumber.</param>
  /// <returns>
  ///   <see langword="true"/> iff this JNumber and <paramref name="item"/>
  ///   represent the same value.
  /// </returns>
  public override bool Equals(JNumber? item)
    => item != null && FullyNormalize(this.RawValue).Equals(FullyNormalize(item.RawValue));

  /// <summary>
  ///   Returns whether an object is a JNumber representing the same value
  ///   as this JNumber.
  /// </summary>
  /// <param name="other">The other object.</param>
  /// <returns>
  ///   <see langword="true"/> iff <paramref name="other"/> is a JNumber
  ///   representing the same value as this JNumber.
  /// </returns>
  public override bool Equals(object? other)
    => other is JNumber jnum && FullyNormalize(this.RawValue).Equals(FullyNormalize(jnum.RawValue));

  /// <summary>
  ///   Returns whether an object is a number with the same value as
  ///   represented by this JNumber.
  /// </summary>
  /// <param name="other">The other object.</param>
  /// <returns>
  ///   <see langword="true"/> iff <paramref name="other"/> is a number
  ///   with the same value as this JNumber.
  /// </returns>
  public override bool ValueEquals(object? other)
    => other != null && (
      other is JNumber jnum && FullyNormalize(this.RawValue) == FullyNormalize(jnum.RawValue)
      || other is byte b && TryEqual(this.AsByte, b)
      || other is sbyte sb && TryEqual(this.AsSByte, sb)
      || other is short s && TryEqual(this.AsShort, s)
      || other is ushort us && TryEqual(this.AsUShort, us)
      || other is int i && TryEqual(this.AsInt, i)
      || other is uint ui && TryEqual(this.AsUInt, ui)
      || other is nint ni && TryEqual(this.AsNInt, ni)
      || other is nuint nui && TryEqual(this.AsNUInt, nui)
      || other is long l && TryEqual(this.AsLong, l)
      || other is ulong ul && TryEqual(this.AsULong, ul)
      || other is BigInteger bi && TryEqual(this.AsBigInteger, bi)
      || other is float f && TryEqual(this.AsFloat, f)
      || other is double d && TryEqual(this.AsDouble, d)
      || other is decimal m && TryEqual(this.AsDecimal, m)
    );

  /// <summary>
  ///   Returns the hash code of this JNumber.
  /// </summary>
  /// <returns>The hash code.</returns>
  public override int GetHashCode() => FullyNormalize(RawValue).GetHashCode();

  /// <summary>
  ///   Compares this JNumber to another JNumber.
  /// </summary>
  /// <param name="other">
  ///   The JNumber to which this should be compared.
  /// </param>
  /// <remarks>
  ///   <para>
  ///     Comparison is irrespective of the format or the type with which
  ///     the JNumber was constructed or parsed.
  ///   </para>
  ///   <para>
  ///     Values that may parse as equal in a certain type may compare as
  ///     unequal as JNumbers.
  ///   </para>
  ///   <para>
  ///     null &lt; NaN &lt; -∞ &lt; any negative number &lt; 0 &lt; any
  ///     positive number &lt; +∞.
  ///   </para>
  /// </remarks>
  /// <returns>
  ///   A negative number, if this JNumber is less than <paramref name="other"/>.
  ///   Zero, if this JNumber is equal to <paramref name="other"/>. A
  ///   positive number, if this JNumber is greater than <paramref name="other"/>.
  /// </returns>
  public override int CompareTo(JNumber? other)
  {
    if (other is null) return 1;
    var thisNumberType = GetNumberType(this.RawValue).Type;
    var otherNumberType = GetNumberType(other.RawValue).Type;
    var comparison = thisNumberType.CompareTo(otherNumberType);
    if (comparison != 0) return comparison;
    if (thisNumberType == NumberType.Zero
      || thisNumberType == NumberType.NegativeInfinity
      || thisNumberType == NumberType.PositiveInfinity
      || thisNumberType == NumberType.NotANumber) return 0;

    int sign = (thisNumberType == NumberType.NegativeFinite) ? -1 : 1;

    var thisNumberNorm = FullyNormalize(this.RawValue);
    var otherNumberNorm = FullyNormalize(other.RawValue);

    comparison = thisNumberNorm.Exponent.CompareTo(otherNumberNorm.Exponent);
    if (comparison != 0) return sign * comparison;

    return sign * (thisNumberNorm.Digits.CompareTo(otherNumberNorm.Digits));
  }

  public static (NumberType Type, bool IsNeg, bool IsHex) GetNumberType(string number)
  {
    bool isHex = false;
    bool isNeg = false;

    foreach (char c in number)
    {
      switch (c)
      {
        case '-': isNeg = true; break;
        case 'x' or 'X': isHex = true; break;
        case 'I': return isNeg ? (NumberType.NegativeInfinity, true, false) : (NumberType.PositiveInfinity, false, false);
        case 'N': return (NumberType.NotANumber, false, false);
        case ('e' or 'E') when !isHex: return (NumberType.Zero, false, false);
        case '0' or '+' or '.': break;
        default: return isNeg ? (NumberType.NegativeFinite, true, isHex) : (NumberType.PositiveFinite, false, isHex);
      }
    }

    return (NumberType.Zero, false, false);
  }

  private bool TryEqual<T>(Func<T> func, T value) where T : IEquatable<T>
  {
    try
    {
      return func().Equals(value);
    }
    catch (Exception)
    {
      return false;
    }
  }

  private static JNormalizedNumber FullyNormalize(string number)
  {
    switch (number)
    {
      case "Infinity" or "+Infinity": return new("Infinity", 0, false);
      case "-Infinity": return new("Infinity", 0, true);
      case "NaN" or "+NaN" or "-NaN": return new("NaN", 0, false);
    }

    Match mtc = NumberTest().Match(number);

    if (!mtc.Success) throw new FormatException($"The given string '{number}' is not a valid number.");

    bool isNeg = false;

    if (number.StartsWith('-')) { isNeg = true; number = number[1..]; }
    else if (number.StartsWith('+')) { number = number[1..]; }

    if (number.ToLowerInvariant().StartsWith("0x")) { number = BigInteger.Parse("0" + number[2..]).ToString(); }

    var normalized = Normalize(number);

    if (isNeg) normalized = ("-" + normalized.Digits, normalized.Exponent);

    return new(normalized.Digits, normalized.Exponent, isNeg);
  }

  private static (string Digits, int Exponent) Normalize(string number)
  {
    string[] numAndExp = number.ToLowerInvariant().Split('e');
    string part1 = numAndExp[0];
    int exponent = numAndExp.Length > 1 ? int.Parse(numAndExp[1]) : 0;

    string[] intAndFrac = part1.Split('.');
    string intPart = intAndFrac[0];
    string fracPart = intAndFrac.Length > 1 ? intAndFrac[1] : "";

    string output;

    intPart = new string([.. SkipL0(intPart)]);
    if (intPart == "")
    {
      output = new([.. SkipL0(fracPart)]);
      exponent -= fracPart.Length - output.Length + 1;
    }
    else
    {
      exponent += intPart.Length - 1;
      output = intPart + fracPart;
    }

    return (new string([.. SkipF0(output)]), exponent);
  }

  private static IEnumerable<char> SkipL0(string input)
  {
    bool nonzero = false;
    foreach (char c in input)
    {
      if (c != '0') nonzero = true;
      if (nonzero) yield return c;
    }
  }

  private static IEnumerable<char> SkipF0(string input)
  {
    int zero = 0;
    foreach (char c in input)
    {
      if (c == '0') zero++;
      else
      {
        for (; zero > 0; zero--)
        {
          yield return '0';
        }
        yield return c;
      }
    }
  }

  private static Func<string, T> GetParser<T>()
  {
    Type type = typeof(T);
    MethodInfo method = type.GetMethod("Parse", [typeof(string)])
      ?? throw new NotSupportedException($"Type {type} has no Parse(string) method.");
    return method.CreateDelegate<Func<string, T>>();
  }

  private static Func<string, T> GetHexParser<T>()
  {
    Type type = typeof(T);
    MethodInfo method = type.GetMethod("Parse", [typeof(string), typeof(NumberStyles)])
      ?? throw new NotSupportedException($"Type {type} has no Parse(string, NumberStyles) method.");
    return (s) => method.CreateDelegate<Func<string, NumberStyles, T>>()(s, NumberStyles.HexNumber);
  }

  /// <summary>
  ///   Parse the number to a numeric type using that type's parsing method.
  /// </summary>
  /// <typeparam name="T">The type to which a number should be parsed.</typeparam>
  /// <param name="input">The input.</param>
  /// <param name="hexParser">If the type has a hex parser.</param>
  /// <returns></returns>
  private static T ParseTo<T>(string input, bool hexParser = false)
    where T : IUnaryNegationOperators<T, T>
  {
    Match match = NumberTest().Match(input);
    T value = default(T)!;

    if (match.Groups["word"].Success) return GetParser<T>()(input);
    else if (match.Groups["hexpart"].Success)
    {
      if (hexParser)
        value = GetHexParser<T>()(match.Groups["hexpart"].Value);
      else value = GetParser<T>()(BigInteger.Parse("0" + match.Groups["hexpart"].Value).ToString());
    }
    else if (match.Groups["decpart"].Success)
    {
      string ipart = match.Groups["intpart"].Value;
      string fpart = match.Groups["fracpart"].Success ? match.Groups["fracpart"].Value[1..] :
        match.Groups["deconly"].Success ? match.Groups["deconly"].Value[1..] : "";
      int exponent = int.Parse(match.Groups["exponent"].Success ? match.Groups["exponent"].Value[1..] : "0");

      string reformat = ResolveExponent(ipart, fpart, exponent);

      value = GetParser<T>()(reformat);
    }

    if (match.Groups["sign"].Value == "-") return -value;
    else return value;
  }

  private static string ResolveExponent(string ipart, string fpart, int exponent) => new string(ResolveExponent2(ipart, fpart, exponent).ToArray());

  private static IEnumerable<char> ResolveExponent2(string ipart, string fpart, int exponent)
  {
    var chars = string.Join("", ResolveExponent3(ipart, fpart, exponent));
    int zeroes = 0;
    bool dpoint = false;
    bool dpointqueued = false;
    bool started = false;

    foreach (char c in chars)
    {
      if (c == '0')
      {
        if (dpoint) zeroes++;
        else if (started) yield return '0';
      }
      else if (c == '.')
      {
        dpoint = true;
        dpointqueued = true;
      }
      else
      {
        started = true;
        if (dpointqueued) yield return '.';
        dpointqueued = false;
        while (zeroes > 0)
        {
          yield return '0';
          zeroes -= 1;
        }
        yield return c;
      }
    }
  }

  private static IEnumerable<string> ResolveExponent3(string ipart, string fpart, int exponent)
  {
    if (exponent < 0)
    {
      exponent = -exponent;
      if (ipart.Length < exponent)
      {
        yield return "0.";
        yield return new string('0', exponent - ipart.Length);
        yield return ipart;
      }
      else if (ipart.Length == exponent)
      {
        yield return "0.";
        yield return ipart;
      }
      else if (ipart.Length > exponent)
      {
        yield return ipart[..^exponent];
        yield return ".";
        yield return ipart[^exponent..];
      }
      yield return fpart;
    }
    else if (exponent == 0)
    {
      yield return ipart;
      yield return ".";
      yield return fpart;
    }
    else if (exponent > 0)
    {
      yield return ipart;
      if (fpart.Length < exponent)
      {
        yield return fpart;
        yield return new string('0', exponent - fpart.Length);
      }
      else if (fpart.Length == exponent)
      {
        yield return fpart;
      }
      else if (fpart.Length > exponent)
      {
        yield return fpart[..exponent];
        yield return ".";
        yield return fpart[exponent..];
      }
    }
  }

  [GeneratedRegex(
    @"^(?<sign>[\+\-]?)" +
    @"(?<base>(?<word>Infinity|NaN)|" +
    @"0[Xx](?<hexpart>[0-9A-Fa-f]+)|" +
    @"(?<decpart>" +
      @"(?<intpart>0|[1-9][0-9]*)(?<fracpart>\.[0-9]*)?|" +
      @"(?<deconly>\.[0-9]+))" +
      @"(?<exponent>[Ee][\+\-]?[0-9]+)?)$")]
  private static partial Regex NumberTest();
}

public enum NumberType
{
  NotANumber = -3,
  NegativeInfinity = -2,
  NegativeFinite = 1,
  Zero = 0,
  PositiveFinite = 1,
  PositiveInfinity = 2
}

internal record JNormalizedNumber(string Digits, int Exponent, bool IsNegative);