using System.Numerics;
using Nixill.JSON.Interfaces;
using Nixill.JSON.Modules;

namespace Nixill.JSON.Structure;

/// <summary>
///   A class that represents any single JSON item/value.
/// </summary>
public abstract class JItem
{
  internal JItem() { }

  #region "As"
  /// <summary>
  ///   If this JItem is a <see cref="JArray"/>, gets or sets the value at
  ///   that position within the array. Otherwise, throws an
  ///   <see cref="InvalidCastException"/>.
  /// </summary>
  /// <param name="index">
  ///   The index at which to retrieve or set the value.
  /// </param>
  /// <returns>The value at that index.</returns>
  /// <remarks>
  ///   If the gotten or set value is a <see cref="JObject"/> or <see cref="JArray"/>,
  ///   it is gotten or set by reference, and any modifications later will
  ///   be propogated back into this JArray.
  /// </remarks>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a <see cref="JArray"/>.
  /// </exception>
  /// <exception cref="ArgumentOutOfRangeException">
  ///   A negative index, or one greater than or equal to the length of
  ///   the array, was specified.
  /// </exception>
  public virtual JItem this[int index]
  {
    get => throw new InvalidCastException("The JSON item is not an array.");
    set => throw new InvalidCastException("The JSON item is not an array.");
  }

  /// <summary>
  ///   If this JItem is a <see cref="JArray"/>, gets or sets the value at
  ///   the given index within the array. Otherwise, throws an
  ///   <see cref="InvalidCastException"/>.
  /// </summary>
  /// <param name="index">
  ///   The index at which to retrieve or set the value.
  /// </param>
  /// <returns>The value at that index.</returns>
  /// <remarks>
  ///   If the gotten or set value is a <see cref="JObject"/> or <see cref="JArray"/>,
  ///   it is gotten or set by reference, and any modifications later will
  ///   be propogated back into this JArray.
  /// </remarks>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a <see cref="JArray"/>.
  /// </exception>
  /// <exception cref="ArgumentOutOfRangeException">
  ///   An index with a value greater than the length of the array, a
  ///   from-end index with a value of 0, or a from-start index with a
  ///   value equal to the length of the array, was specified.
  /// </exception>
  public virtual JItem this[Index index]
  {
    get => throw new InvalidCastException("The JSON item is not an array.");
    set => throw new InvalidCastException("The JSON item is not an array.");
  }

  /// <summary>
  ///   If this JItem is a <see cref="JArray"/>, gets a copy of the
  ///   specified slice of the array. Otherwise, throws an
  ///   <see cref="InvalidCastException"/>.
  /// </summary>
  /// <param name="range">
  ///   The range to slice.
  /// </param>
  /// <returns>
  ///   A copy of the given portion of the array.
  /// </returns>
  /// <remarks>
  ///   The created copy is a deep copy; that is to say, other objects and
  ///   arrays that are children of the given array are also copied
  ///   instead of referenced, and changes to the returned array or any
  ///   children are not reflected in the original.
  /// </remarks>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a <see cref="JArray"/>.
  /// </exception>
  /// <exception cref="ArgumentOutOfRangeException">
  ///   Either index has a value greater than the length of the array, or
  ///   the calculated start index is higher than the calculated end index.
  /// </exception>
  public virtual JArray this[Range range]
  {
    get => throw new InvalidCastException("The JSON item is not an array.");
  }

  /// <summary>
  ///   If this JItem is a <see cref="JObject"/>, gets or sets the value
  ///   associated with the given key. Otherwise, throws an
  ///   <see cref="InvalidCastException"/>.
  /// </summary>
  /// <param name="key">
  ///   The key with which the value is or should be associated.
  /// </param>
  /// <returns>
  ///   If the key is found in the object, the associated value.
  ///   Otherwise, <see cref="JNull.Instance"/>.
  /// </returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a <see cref="JObject"/>.
  /// </exception>
  public virtual JItem this[string key]
  {
    get => throw new InvalidCastException("The JSON item is not an object.");
    set => throw new InvalidCastException("The JSON item is not an object.");
  }

  /// <summary>
  ///   If this JItem is a <see cref="JString"/>, returns its string
  ///   value. Otherwise, throws an <see cref="InvalidCastException"/>.
  /// </summary>
  /// <returns>The string.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JString.
  /// </exception>
  public virtual string AsString() => throw new InvalidCastException("The JSON item is not a string.");

  /// <summary>
  ///   If this JItem is a <see cref="JNumber"/> representing a byte value,
  ///   returns that byte value. Otherwise, throws an <see cref="InvalidCastException"/>
  ///   or a <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The byte.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as a byte.
  /// </exception>
  public virtual byte AsByte() => throw new InvalidCastException("The JSON item is not a number.");

  /// <summary>
  ///   If this JItem is a <see cref="JNumber"/> representing a signed byte
  ///   value, returns that signed byte value. Otherwise, throws an
  ///   <see cref="InvalidCastException"/> or a <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The signed byte.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as a signed byte.
  /// </exception>
  public virtual sbyte AsSByte() => throw new InvalidCastException("The JSON item is not a number.");

  /// <summary>
  ///   If this JItem is a <see cref="JNumber"/> representing a short
  ///   value, returns that short value. Otherwise, throws an
  ///   <see cref="InvalidCastException"/> or a <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The short.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as a short.
  /// </exception>
  public virtual short AsShort() => throw new InvalidCastException("The JSON item is not a number.");

  /// <summary>
  ///   If this JItem is a <see cref="JNumber"/> representing an unsigned
  ///   short value, returns that unsigned short value. Otherwise, throws
  ///   an <see cref="InvalidCastException"/> or a <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The unsigned short.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as an unsigned
  ///   short.
  /// </exception>
  public virtual ushort AsUShort() => throw new InvalidCastException("The JSON item is not a number.");

  /// <summary>
  ///   If this JItem is a <see cref="JNumber"/> representing an int
  ///   value, returns that int value. Otherwise, throws an
  ///   <see cref="InvalidCastException"/> or a <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The int.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as an int.
  /// </exception>
  public virtual int AsInt() => throw new InvalidCastException("The JSON item is not a number.");

  /// <summary>
  ///   If this JItem is a <see cref="JNumber"/> representing an unsigned
  ///   int value, returns that unsigned int value. Otherwise, throws an
  ///   <see cref="InvalidCastException"/> or a <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The unsigned int.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as an unsigned
  ///   int.
  /// </exception>
  public virtual uint AsUInt() => throw new InvalidCastException("The JSON item is not a number.");

  /// <summary>
  ///   If this JItem is a <see cref="JNumber"/> representing a
  ///   native-sized int value, returns that int value. Otherwise, throws
  ///   an <see cref="InvalidCastException"/> or a <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The int.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as a
  ///   native-sized int.
  /// </exception>
  public virtual nint AsNInt() => throw new InvalidCastException("The JSON item is not a number.");

  /// <summary>
  ///   If this JItem is a <see cref="JNumber"/> representing a
  ///   native-sized unsigned int value, returns that int value.
  ///   Otherwise, throws an <see cref="InvalidCastException"/> or a
  ///   <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The unsigned int.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as a
  ///   native-sized unsigned int.
  /// </exception>
  public virtual nuint AsNUInt() => throw new InvalidCastException("The JSON item is not a number.");

  /// <summary>
  ///   If this JItem is a <see cref="JNumber"/> representing a long value,
  ///   returns that long value. Otherwise, throws an <see cref="InvalidCastException"/>
  ///   or a <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The long.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as an long.
  /// </exception>
  public virtual long AsLong() => throw new InvalidCastException("The JSON item is not a number.");

  /// <summary>
  ///   If this JItem is a <see cref="JNumber"/> representing an unsigned
  ///   long value, returns that unsigned long value. Otherwise, throws an
  ///   <see cref="InvalidCastException"/> or a <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The unsigned long.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as an unsigned
  ///   long.
  /// </exception>
  public virtual ulong AsULong() => throw new InvalidCastException("The JSON item is not a number.");

  /// <summary>
  ///   If this JItem is a <see cref="JNumber"/> representing any integer
  ///   value, returns that integer value as a <see cref="BigInteger"/>.
  ///   Otherwise, throws an <see cref="InvalidCastException"/> or a
  ///   <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The BigInteger.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as an integer.
  /// </exception>
  public virtual BigInteger AsBigInteger() => throw new InvalidCastException("The JSON item is not a number.");

  /// <summary>
  ///   If this JItem is a <see cref="JNumber"/>, returns that value as a
  ///   <see cref="float"/>. Otherwise, throws an <see cref="InvalidCastException"/>.
  /// </summary>
  /// <returns>The float.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JNumber.
  /// </exception>
  public virtual float AsFloat() => throw new InvalidCastException("The JSON item is not a number.");

  /// <summary>
  ///   If this JItem is a <see cref="JNumber"/>, returns that value as a
  ///   <see cref="double"/>. Otherwise, throws an <see cref="InvalidCastException"/>.
  /// </summary>
  /// <returns>The double.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JNumber.
  /// </exception>
  public virtual double AsDouble() => throw new InvalidCastException("The JSON item is not a number.");

  /// <summary>
  ///   If this JItem is a <see cref="JNumber"/> representing a valid
  ///   <see cref="decimal"/> value, returns that value. Otherwise, throws
  ///   an <see cref="InvalidCastException"/> or an <see cref="OverflowException"/>.
  /// </summary>
  /// <returns>The decimal.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JNumber.
  /// </exception>
  /// <exception cref="OverflowException">
  ///   This JItem is a JNumber, but outside the range of a decimal.
  /// </exception>
  public virtual decimal AsDecimal() => throw new InvalidCastException("The JSON item is not a number.");

  /// <summary>
  ///   If this JItem is a <see cref="JBool"/>, returns the boolean value.
  ///   Otherwise, throws an <see cref="InvalidCastException"/>.
  /// </summary>
  /// <returns>The bool.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JBool.
  /// </exception>
  public virtual bool AsBool() => throw new InvalidCastException("The JSON item is not a boolean.");

  /// <summary>
  ///   If this JItem is a <see cref="JArray"/>, returns it. Otherwise,
  ///   throws an <see cref="InvalidCastException"/>.
  /// </summary>
  /// <returns>The array.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JArray.
  /// </exception>
  public virtual JArray AsArray() => throw new InvalidCastException("The JSON item is not an array.");

  /// <summary>
  ///   If this JItem is a <see cref="JArray"/>, returns a sequence of its
  ///   deserialized values.
  /// </summary>
  /// <typeparam name="T">
  ///   The type of items to return.
  /// </typeparam>
  /// <remarks>
  ///   <typeparamref name="T"/> must be one of <see cref="bool"/>,
  ///   <see cref="byte"/>, <see cref="sbyte"/>, <see cref="BigInteger"/>,
  ///   <see cref="float"/>, <see cref="double"/>, <see cref="decimal"/>;
  ///   <see cref="short"/>, <see cref="int"/>, <see cref="nint"/>, <see cref="long"/>,
  ///   or their unsigned equivalents; the nullable equivalent of any of
  ///   those; <see cref="JItem"/> or any of its derivatives; or <see cref="string"/>.
  ///   Otherwise, <typeparamref name="T"/> must implement
  ///   <see cref="IJDeserializable{T}"/>.
  /// </remarks>
  /// <returns>The sequence of deserialized values.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JArray.<br/>
  ///   <i>- or -</i><br/>
  ///   <typeparamref name="T"/> does not meet the constraints detailed in
  ///   the remarks.
  /// </exception>
  public virtual IEnumerable<T> AsSequence<T>()
    => throw new InvalidCastException("The JSON item is not an array.");

  /// <summary>
  ///   If this JItem is a <see cref="JArray"/>, returns a sequence of its
  ///   values transformed into new values.
  /// </summary>
  /// <typeparam name="T">The type of items to return.</typeparam>
  /// <param name="selector">
  ///   The function that transforms the items.
  /// </param>
  /// <returns>The sequence of transformed items.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JArray.
  /// </exception>
  public virtual IEnumerable<T> AsSequence<T>(Func<JItem, T> selector) =>
    throw new InvalidCastException("The JSON item is not an array.");

  /// <summary>
  ///   If this JItem is a <see cref="JObject"/>, returns it. Otherwise,
  ///   throws an <see cref="InvalidCastException"/>.
  /// </summary>
  /// <returns>The object.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JObject.
  /// </exception>
  public virtual JObject AsObject() => throw new InvalidCastException("The JSON item is not an object.");

  /// <summary>
  ///   If this JItem is a <see cref="JObject"/>, returns a sequence of its
  ///   key-value pairs with the values transformed into new values.
  /// </summary>
  /// <typeparam name="T">The type of values to return.</typeparam>
  /// <param name="selector">
  ///   The function that transforms the values.
  /// </param>
  /// <returns>The sequence of transformed values.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JObject.
  /// </exception>
  public virtual IEnumerable<KeyValuePair<string, T>> AsKVPSequence<T>(Func<JItem, T> selector) =>
    throw new InvalidCastException("The JSON item is not an object.");
  #endregion

  #region "AsOptional"
  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JString"/>, returns its
  ///   string value. Otherwise, throws an <see cref="InvalidCastException"/>.
  /// </summary>
  /// <returns>The null or string.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JString.
  /// </exception>
  public string? AsOptionalString() => (this is JNull) ? null : AsString();

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JNumber"/> representing a
  ///   byte value, returns that byte value. Otherwise, throws an
  ///   <see cref="InvalidCastException"/> or a <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The null or byte.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as a byte.
  /// </exception>
  public byte? AsOptionalByte() => (this is JNull) ? null : AsByte();

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JNumber"/> representing a
  ///   signed byte value, returns that signed byte value. Otherwise,
  ///   throws an <see cref="InvalidCastException"/> or a <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The null or signed byte.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as a signed byte.
  /// </exception>
  public sbyte? AsOptionalSByte() => (this is JNull) ? null : AsSByte();

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JNumber"/> representing a
  ///   short value, returns that short value. Otherwise, throws an
  ///   <see cref="InvalidCastException"/> or a <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The null or short.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as a short.
  /// </exception>
  public short? AsOptionalShort() => (this is JNull) ? null : AsShort();

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JNumber"/> representing
  ///   an unsigned short value, returns that unsigned short value.
  ///   Otherwise, throws an <see cref="InvalidCastException"/> or a
  ///   <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The null or unsigned short.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as an unsigned
  ///   short.
  /// </exception>
  public ushort? AsOptionalUShort() => (this is JNull) ? null : AsUShort();

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JNumber"/> representing
  ///   an int value, returns that int value. Otherwise, throws an
  ///   <see cref="InvalidCastException"/> or a <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The null or int.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as an int.
  /// </exception>
  public int? AsOptionalInt() => (this is JNull) ? null : AsInt();

  /// <summary>
  ///   If this JItem is a <see cref="JNumber"/> representing an unsigned
  ///   int value, returns that unsigned int value. Otherwise, throws an
  ///   <see cref="InvalidCastException"/> or a <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The null or unsigned int.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as an unsigned
  ///   int.
  /// </exception>
  public uint? AsOptionalUInt() => (this is JNull) ? null : AsUInt();

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JNumber"/> representing a
  ///   native-sized int value, returns that int value. Otherwise, throws
  ///   an <see cref="InvalidCastException"/> or a <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The null or native int.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as a
  ///   native-sized int.
  /// </exception>
  public nint? AsOptionalNInt() => (this is JNull) ? null : AsNInt();

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JNumber"/> representing a
  ///   native-sized unsigned int value, returns that int value.
  ///   Otherwise, throws an <see cref="InvalidCastException"/> or a
  ///   <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The null or native unsigned int.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as a
  ///   native-sized unsigned int.
  /// </exception>
  public nuint? AsOptionalNUInt() => (this is JNull) ? null : AsNUInt();

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JNumber"/> representing a
  ///   long value, returns that long value. Otherwise, throws an
  ///   <see cref="InvalidCastException"/> or a <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The null or long.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as an long.
  /// </exception>
  public long? AsOptionalLong() => (this is JNull) ? null : AsLong();

  /// <summary>
  ///   If this item is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JNumber"/> representing
  ///   an unsigned long value, returns that unsigned long value.
  ///   Otherwise, throws an <see cref="InvalidCastException"/> or a
  ///   <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The null or unsigned long.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as an unsigned
  ///   long.
  /// </exception>
  public ulong? AsOptionalULong() => (this is JNull) ? null : AsULong();

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JNumber"/> representing
  ///   any integer value, returns that integer value as a <see cref="BigInteger"/>.
  ///   Otherwise, throws an <see cref="InvalidCastException"/> or a
  ///   <see cref="FormatException"/>.
  /// </summary>
  /// <returns>The null or BigInteger.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JNumber.
  /// </exception>
  /// <exception cref="FormatException">
  ///   This JItem is a JNumber, but cannot be represented as an integer.
  /// </exception>
  public BigInteger? AsOptionalBigInteger() => (this is JNull) ? null : AsBigInteger();

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JNumber"/>, returns that
  ///   value as a float. Otherwise, throws an <see cref="InvalidCastException"/>.
  /// </summary>
  /// <returns>The null or float.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JNumber.
  /// </exception>
  public float? AsOptionalFloat() => (this is JNull) ? null : AsFloat();

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JNumber"/>, returns that
  ///   value as a double. Otherwise, throws an <see cref="InvalidCastException"/>.
  /// </summary>
  /// <returns>The null or double.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JNumber.
  /// </exception>
  public double? AsOptionalDouble() => (this is JNull) ? null : AsDouble();

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JNumber"/> representing a
  ///   valid decimal value, returns that value. Otherwise, throws an
  ///   <see cref="InvalidCastException"/> or an <see cref="OverflowException"/>.
  /// </summary>
  /// <returns>The null or decimal.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JNumber.
  /// </exception>
  /// <exception cref="OverflowException">
  ///   This JItem is a JNumber, but outside the range of a decimal.
  /// </exception>
  public decimal? AsOptionalDecimal() => (this is JNull) ? null : AsDecimal();

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JBool"/>, returns the
  ///   boolean value. Otherwise, throws an <see cref="InvalidCastException"/>.
  /// </summary>
  /// <returns>The null or bool.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JBool.
  /// </exception>
  public bool? AsOptionalBool() => (this is JNull) ? null : AsBool();

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JArray"/>, returns it.
  ///   Otherwise, throws an <see cref="InvalidCastException"/>.
  /// </summary>
  /// <returns>The array.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JArray.
  /// </exception>
  public JArray? AsOptionalArray() => (this is JNull) ? null : AsArray();

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JArray"/>, returns a
  ///   sequence of its values transformed into new values.
  /// </summary>
  /// <typeparam name="T">The type of items to return.</typeparam>
  /// <param name="selector">
  ///   The function that transforms the items.
  /// </param>
  /// <returns>The sequence of transformed items.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JArray.
  /// </exception>
  public IEnumerable<T>? AsOptionalSequence<T>(Func<JItem, T> selector) =>
    (this is JNull) ? null : AsSequence(selector);

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JObject"/>, returns it.
  ///   Otherwise, throws an <see cref="InvalidCastException"/>.
  /// </summary>
  /// <returns>The object.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JObject.
  /// </exception>
  public JObject? AsOptionalObject() => (this is JNull) ? null : AsObject();

  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns null.
  ///   Otherwise, if this JItem is a <see cref="JObject"/>, returns a
  ///   sequence of its key-value pairs with the values transformed into
  ///   new values.
  /// </summary>
  /// <typeparam name="T">The type of values to return.</typeparam>
  /// <param name="selector">
  ///   The function that transforms the values.
  /// </param>
  /// <returns>The sequence of transformed values.</returns>
  /// <exception cref="InvalidCastException">
  ///   This JItem is not JNull.Instance or a JObject.
  /// </exception>
  public IEnumerable<KeyValuePair<string, T>>? AsOptionalKVPSequence<T>(Func<JItem, T> selector) =>
    (this is JNull) ? null : AsKVPSequence(selector);
  #endregion

  #region "Is"
  /// <summary>
  ///   If this JItem is <see cref="JNull.Instance"/>, returns true.
  ///   Otherwise, returns false.
  /// </summary>
  public virtual bool IsNull => false;

  /// <summary>
  ///   If this JItem is a <see cref="JString"/>, returns true. Otherwise,
  ///   returns false.
  /// </summary>
  public virtual bool IsString => false;

  /// <summary>
  ///   If this JItem is a <see cref="JNumber"/>, returns true. Otherwise,
  ///   returns false.
  /// </summary>
  public virtual bool IsNumber => false;

  /// <summary>
  ///   If this JItem is a <see cref="JBool"/>, returns true. Otherwise,
  ///   returns false.
  /// </summary>
  public virtual bool IsBool => false;

  /// <summary>
  ///   If this JItem is a <see cref="JArray"/>, returns true. Otherwise,
  ///   returns false.
  /// </summary>
  public virtual bool IsArray => false;

  /// <summary>
  ///   If this JItem is a <see cref="JObject"/>, returns true. Otherwise,
  ///   returns false.
  /// </summary>
  public virtual bool IsObject => false;

  /// <summary>
  ///   If this JItem is a <see cref="JBool"/> representing <see langword="true"/>,
  ///   returns true. Otherwise (whether it's not a JBool or it's a JBool
  ///   representing false), returns false.
  /// </summary>
  public virtual bool IsTrue => false;

  /// <summary>
  ///   If this item is a <see cref="JBool"/> representing <see langword="false"/>,
  ///   returns true. Otherwise (whether it's not a JBool or it's a JBool
  ///   representing true), returns false.
  /// </summary>
  public virtual bool IsFalse => false;

  /// <summary>
  ///   If this item is <see cref="JNull.Instance"/>, or is a <see cref="JBool"/>
  ///   representing <see langword="false"/>, returns true. Otherwise
  ///   (whether it's not JNull.Instance and not a JBool, or it's a JBool
  ///   representing true), returns false.
  /// </summary>
  public virtual bool IsUntrue => false;
  #endregion

  #region JItem → Conv.
  /// <summary>
  ///   Converts the JItem to a byte. See <see cref="AsByte()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator byte(JItem item) => item.AsByte();

  /// <summary>
  ///   Converts the JItem to a signed byte. See <see cref="AsSByte()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator sbyte(JItem item) => item.AsSByte();

  /// <summary>
  ///   Converts the JItem to a short. See <see cref="AsShort()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator short(JItem item) => item.AsShort();

  /// <summary>
  ///   Converts the JItem to an unsigned short. See <see cref="AsUShort()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator ushort(JItem item) => item.AsUShort();

  /// <summary>
  ///   Converts the JItem to an int. See <see cref="AsInt()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator int(JItem item) => item.AsInt();

  /// <summary>
  ///   Converts the JItem to an unsigned int. See <see cref="AsUInt()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator uint(JItem item) => item.AsUInt();

  /// <summary>
  ///   Converts the JItem to a native-sized int. See <see cref="AsNInt()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator nint(JItem item) => item.AsNInt();

  /// <summary>
  ///   Converts the JItem to an unsigned native-sized int. See <see cref="AsNUInt()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator nuint(JItem item) => item.AsNUInt();

  /// <summary>
  ///   Converts the JItem to a long. See <see cref="AsLong()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator long(JItem item) => item.AsLong();

  /// <summary>
  ///   Converts the JItem to an unsigned long. See <see cref="AsULong()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator ulong(JItem item) => item.AsULong();

  /// <summary>
  ///   Converts the JItem to an arbitrarily sized int. See <see cref="AsBigInteger()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator BigInteger(JItem item) => item.AsBigInteger();

  /// <summary>
  ///   Converts the JItem to a float. See <see cref="AsFloat()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator float(JItem item) => item.AsFloat();

  /// <summary>
  ///   Converts the JItem to a double. See <see cref="AsDouble()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator double(JItem item) => item.AsDouble();

  /// <summary>
  ///   Converts the JItem to a decimal. See <see cref="AsDecimal()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator decimal(JItem item) => item.AsDecimal();

  /// <summary>
  ///   Converts the JItem to a bool. See <see cref="AsBool()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator bool(JItem item) => item.AsBool();

  /// <summary>
  ///   Converts the JItem to a nullable string. See <see cref="AsOptionalString()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator string?(JItem? item) => item?.AsOptionalString();

  /// <summary>
  ///   Converts the JItem to a nullable byte. See <see cref="AsOptionalByte()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator byte?(JItem? item) => item?.AsOptionalByte();

  /// <summary>
  ///   Converts the JItem to a nullable signed byte. See
  ///   <see cref="AsOptionalSByte()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator sbyte?(JItem? item) => item?.AsOptionalSByte();

  /// <summary>
  ///   Converts the JItem to a nullable short. See <see cref="AsOptionalShort()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator short?(JItem? item) => item?.AsOptionalShort();

  /// <summary>
  ///   Converts the JItem to a nullable unsigned short. See
  ///   <see cref="AsOptionalUShort()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator ushort?(JItem? item) => item?.AsOptionalUShort();

  /// <summary>
  ///   Converts the JItem to a nullable int. See <see cref="AsOptionalInt()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator int?(JItem? item) => item?.AsOptionalInt();

  /// <summary>
  ///   Converts the JItem to a nullable unsigned int. See
  ///   <see cref="AsOptionalUInt()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator uint?(JItem? item) => item?.AsOptionalUInt();

  /// <summary>
  ///   Converts the JItem to a nullable native-sized int. See
  ///   <see cref="AsOptionalNInt()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator nint?(JItem? item) => item?.AsOptionalNInt();

  /// <summary>
  ///   Converts the JItem to a nullable unsigned native-sized int. See
  ///   <see cref="AsOptionalNUInt()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator nuint?(JItem? item) => item?.AsOptionalNUInt();

  /// <summary>
  ///   Converts the JItem to a nullable long. See <see cref="AsOptionalLong()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator long?(JItem? item) => item?.AsOptionalLong();

  /// <summary>
  ///   Converts the JItem to a nullable unsigned long. See
  ///   <see cref="AsOptionalULong()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator ulong?(JItem? item) => item?.AsOptionalULong();

  /// <summary>
  ///   Converts the JItem to a nullable arbitrarily sized int. See
  ///   <see cref="AsOptionalBigInteger()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator BigInteger?(JItem? item) => item?.AsOptionalBigInteger();

  /// <summary>
  ///   Converts the JItem to a nullable float. See <see cref="AsOptionalFloat()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator float?(JItem? item) => item?.AsOptionalFloat();

  /// <summary>
  ///   Converts the JItem to a nullable double. See <see cref="AsOptionalDouble()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator double?(JItem? item) => item?.AsOptionalDouble();

  /// <summary>
  ///   Converts the JItem to a nullable decimal. See <see cref="AsOptionalDecimal()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator decimal?(JItem? item) => item?.AsOptionalDecimal();

  /// <summary>
  ///   Converts the JItem to a nullable bool. See <see cref="AsOptionalBool()"/>.
  /// </summary>
  /// <param name="item">The JItem.</param>
  public static explicit operator bool?(JItem? item) => item?.AsOptionalBool();
  #endregion

  #region Conv. → JItem
  /// <summary>
  ///   Converts a bool to a <see cref="JBool"/>.
  /// </summary>
  /// <param name="value">The bool.</param>
  public static implicit operator JItem(bool value) => JBool.From(value);

  /// <summary>
  ///   Converts a byte to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The byte.</param>
  public static implicit operator JItem(byte value) => new JNumber(value);

  /// <summary>
  ///   Converts a signed byte to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The signed byte.</param>
  public static implicit operator JItem(sbyte value) => new JNumber(value);

  /// <summary>
  ///   Converts a short to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The short.</param>
  public static implicit operator JItem(short value) => new JNumber(value);

  /// <summary>
  ///   Converts an unsigned short to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The unsigned short.</param>
  public static implicit operator JItem(ushort value) => new JNumber(value);

  /// <summary>
  ///   Converts an int to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The int.</param>
  public static implicit operator JItem(int value) => new JNumber(value);

  /// <summary>
  ///   Converts an unsigned int to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The unsigned int.</param>
  public static implicit operator JItem(uint value) => new JNumber(value);

  /// <summary>
  ///   Converts a native-sized int to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The native-sized int.</param>
  public static implicit operator JItem(nint value) => new JNumber(value);

  /// <summary>
  ///   Converts a native-sized unsigned int to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The native-sized unsigned int.</param>
  public static implicit operator JItem(nuint value) => new JNumber(value);

  /// <summary>
  ///   Converts a long to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The long.</param>
  public static implicit operator JItem(long value) => new JNumber(value);

  /// <summary>
  ///   Converts an unsigned long to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The unsigned long.</param>
  public static implicit operator JItem(ulong value) => new JNumber(value);

  /// <summary>
  ///   Converts an arbitrarily-sized integer to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The arbitrarily-sized integer.</param>
  public static implicit operator JItem(BigInteger value) => new JNumber(value);

  /// <summary>
  ///   Converts a float to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The float.</param>
  public static implicit operator JItem(float value) => new JNumber(value);

  /// <summary>
  ///   Converts a double to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The double.</param>
  public static implicit operator JItem(double value) => new JNumber(value);

  /// <summary>
  ///   Converts a decimal to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The decimal.</param>
  public static implicit operator JItem(decimal value) => new JNumber(value);

  /// <summary>
  ///   Converts a null value to <see cref="JNull.Instance"/>, or a string
  ///   to a <see cref="JString"/>.
  /// </summary>
  /// <param name="value">The nullable string.</param>
  public static implicit operator JItem(string? value) => value != null ? new JString(value) : JNull.Instance;

  /// <summary>
  ///   Converts a null value to <see cref="JNull.Instance"/>, or a bool
  ///   to a <see cref="JBool"/>.
  /// </summary>
  /// <param name="value">The nullable bool.</param>
  public static implicit operator JItem(bool? value) => value.HasValue ? JBool.From(value.Value) : JNull.Instance;

  /// <summary>
  ///   Converts a null value to <see cref="JNull.Instance"/>, or a byte
  ///   to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The nullable byte.</param>
  public static implicit operator JItem(byte? value) => value.HasValue ? new JNumber(value.Value) : JNull.Instance;

  /// <summary>
  ///   Converts a null value to <see cref="JNull.Instance"/>, or a signed
  ///   byte to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The nullable signed byte.</param>
  public static implicit operator JItem(sbyte? value) => value.HasValue ? new JNumber(value.Value) : JNull.Instance;

  /// <summary>
  ///   Converts a null value to <see cref="JNull.Instance"/>, or a short
  ///   to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The nullable short.</param>
  public static implicit operator JItem(short? value) => value.HasValue ? new JNumber(value.Value) : JNull.Instance;

  /// <summary>
  ///   Converts a null value to <see cref="JNull.Instance"/>, or an
  ///   unsigned short to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The nullable unsigned short.</param>
  public static implicit operator JItem(ushort? value) => value.HasValue ? new JNumber(value.Value) : JNull.Instance;

  /// <summary>
  ///   Converts a null value to <see cref="JNull.Instance"/>, or an int
  ///   to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The nullable int.</param>
  public static implicit operator JItem(int? value) => value.HasValue ? new JNumber(value.Value) : JNull.Instance;

  /// <summary>
  ///   Converts a null value to <see cref="JNull.Instance"/>, or an
  ///   unsigned int to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The nullable unsigned int.</param>
  public static implicit operator JItem(uint? value) => value.HasValue ? new JNumber(value.Value) : JNull.Instance;

  /// <summary>
  ///   Converts a null value to <see cref="JNull.Instance"/>, or a
  ///   native-sized int to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The nullable native-sized int.</param>
  public static implicit operator JItem(nint? value) => value.HasValue ? new JNumber(value.Value) : JNull.Instance;

  /// <summary>
  ///   Converts a null value to <see cref="JNull.Instance"/>, or a
  ///   native-sized unsigned int to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The nullable native-sized unsigned int.</param>
  public static implicit operator JItem(nuint? value) => value.HasValue ? new JNumber(value.Value) : JNull.Instance;

  /// <summary>
  ///   Converts a null value to <see cref="JNull.Instance"/>, or a long
  ///   to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The nullable long.</param>
  public static implicit operator JItem(long? value) => value.HasValue ? new JNumber(value.Value) : JNull.Instance;

  /// <summary>
  ///   Converts a null value to <see cref="JNull.Instance"/>, or an
  ///   unsigned long to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The nullable unsigned long.</param>
  public static implicit operator JItem(ulong? value) => value.HasValue ? new JNumber(value.Value) : JNull.Instance;

  /// <summary>
  ///   Converts a null value to <see cref="JNull.Instance"/>, or an
  ///   arbitrarily-sized integer to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The nullable arbitrarily-sized integer.</param>
  public static implicit operator JItem(BigInteger? value) => value.HasValue ? new JNumber(value.Value) : JNull.Instance;

  /// <summary>
  ///   Converts a null value to <see cref="JNull.Instance"/>, or a float
  ///   to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The nullable float.</param>
  public static implicit operator JItem(float? value) => value.HasValue ? new JNumber(value.Value) : JNull.Instance;

  /// <summary>
  ///   Converts a null value to <see cref="JNull.Instance"/>, or a double
  ///   to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The nullable double.</param>
  public static implicit operator JItem(double? value) => value.HasValue ? new JNumber(value.Value) : JNull.Instance;

  /// <summary>
  ///   Converts a null value to <see cref="JNull.Instance"/>, or a
  ///   decimal to a <see cref="JNumber"/>.
  /// </summary>
  /// <param name="value">The nullable decimal.</param>
  public static implicit operator JItem(decimal? value) => value.HasValue ? new JNumber(value.Value) : JNull.Instance;
  #endregion

  #region Others
  /// <summary>
  ///   Creates a deep clone of this JItem.
  /// </summary>
  /// <returns>The clone.</returns>
  /// <remarks>
  ///   <para>
  ///     If this item is <see cref="JNull.Instance"/> or a <see cref="JValue{T}"/>,
  ///     it is directly returned. Only for a <see cref="JObject"/> or
  ///     <see cref="JArray"/> is a new object created.
  ///   </para>
  ///   <para>
  ///     A deep clone means that all child objects are also cloned.
  ///     Changing values within those objects does not change children of
  ///     this object.
  ///   </para>
  /// </remarks>
  public virtual JItem DeepClone() => this;

  /// <summary>
  ///   Creates a surface clone of this JItem.
  /// </summary>
  /// <returns>The clone.</returns>
  /// <remarks>
  ///   <para>
  ///     If this item is <see cref="JNull.Instance"/> or a <see cref="JValue{T}"/>,
  ///     it is directly returned. Only for a <see cref="JObject"/> or
  ///     <see cref="JArray"/> is a new object created.
  ///   </para>
  ///   <para>
  ///     A surface clone means that all child objects are copied by
  ///     reference. Changing values within those objects is reflected on
  ///     children of this object (but replacing those objects is not).
  ///   </para>
  /// </remarks>
  public virtual JItem SurfaceClone() => this;

  /// <summary>
  ///   Returns whether or not this JItem equals another object.
  /// </summary>
  /// <param name="obj">The object to be compared to.</param>
  /// <returns>
  ///   <see langword="true"/> iff this object and <paramref name="obj"/>
  ///   are both JItems representing the same value.
  /// </returns>
  public abstract override bool Equals(object? obj);

  /// <summary>
  ///   Returns whether or not this JItem has the same value as another
  ///   object.
  /// </summary>
  /// <param name="obj">The object to be compared to.</param>
  /// <returns>
  ///   <see langword="true"/> iff this object and <paramref name="obj"/>
  ///   represent the same value.
  /// </returns>
  public abstract bool ValueEquals(object? obj);

  /// <summary>
  ///   Returns the hash code of this JItem.
  /// </summary>
  /// <returns>The hash code.</returns>
  public abstract override int GetHashCode();

  /// <summary>
  ///   Returns a JSON string representation of this JItem, with no pretty
  ///   printing.
  /// </summary>
  /// <returns>The string.</returns>
  public abstract string ToJsonString();

  /// <summary>
  ///   Returns whether or not two JItems are equal.
  /// </summary>
  /// <param name="left">The first JItem to compare.</param>
  /// <param name="right">The second JItem to compare.</param>
  /// <returns>
  ///   true iff <paramref name="left"/> and <paramref name="right"/> are
  ///   both JItems representing the same value, or if they are both null.
  /// </returns>
  public static bool operator ==(JItem? left, JItem? right) => (left is null && right is null) ? true :
    (left is null || right is null) ? false : left.ValueEquals(right);

  /// <summary>
  ///   Returns whether or not two JItems are unequal.
  /// </summary>
  /// <param name="left">The first JItem to compare.</param>
  /// <param name="right">The second JItem to compare.</param>
  /// <returns>
  ///   false iff <paramref name="left"/> and <paramref name="right"/> are
  ///   both JItems representing the same value, or if they are both null.
  /// </returns>
  public static bool operator !=(JItem? left, JItem? right) => !(left == right);

  /// <summary>
  ///   Returns whether or not a JItem has the same value as another object.
  /// </summary>
  /// <param name="left">The JItem to compare.</param>
  /// <param name="right">The object to compare.</param>
  /// <returns>
  ///   true iff <paramref name="left"/> is a JItem representing the same
  ///   value as <paramref name="right"/>.
  /// </returns>
  public static bool operator ==(JItem? left, object? right) => (left is null && right is null) ? true :
    (left is null || right is null) ? false : left.ValueEquals(right);

  /// <summary>
  ///   Returns whether or not a JItem does not have the same value as
  ///   another object.
  /// </summary>
  /// <param name="left">The JItem to compare.</param>
  /// <param name="right">The object to compare.</param>
  /// <returns>
  ///   false iff <paramref name="left"/> is a JItem representing the same
  ///   value as <paramref name="right"/>.
  /// </returns>
  public static bool operator !=(JItem? left, object? right) => !(left == right);

  /// <summary>
  ///   Returns whether or not an object is the value of a JItem.
  /// </summary>
  /// <param name="left">The object to compare.</param>
  /// <param name="right">The JItem to compare.</param>
  /// <returns>
  ///   true iff <paramref name="left"/> represents the value of the JItem
  ///   <paramref name="right"/>.
  /// </returns>
  public static bool operator ==(object? left, JItem? right) => (left is null && right is null) ? true :
    (left is null || right is null) ? false : right.ValueEquals(left);

  /// <summary>
  ///   Returns whether or not an object is not the value of a JItem.
  /// </summary>
  /// <param name="left">The object to compare.</param>
  /// <param name="right">The JItem to compare.</param>
  /// <returns>
  ///   false iff <paramref name="left"/> represents the value of the
  ///   JItem <paramref name="right"/>.
  /// </returns>
  public static bool operator !=(object? left, JItem? right) => !(left == right);
  #endregion

  #region Non-public members
  internal static Func<JItem, T> JItemDeserializerFunc<T>()
  {
    Type type = typeof(T);

    // T : JItem?
    if (typeof(T).IsAssignableTo(typeof(JItem)))
    {
      return (JItem i) => (T)(object)i;
    }

    // Is T one of the 31 types for which a conversion operator was
    // programmed in JItem?
    Func<JItem, T>? cast = typeof(JItem).GetMethods()
      .Where(mi => mi.Name == "op_Explicit" && mi.ReturnType == type)
      .FirstOrDefault()?.CreateDelegate<Func<JItem, T>>();

    if (cast != null) return cast;

    // T : IJDeserializable<T>?
    Type deserializable;

    try
    {
      deserializable = typeof(IJDeserializable<>).MakeGenericType([type]);
    }
    catch (ArgumentException)
    {
      throw new InvalidCastException($"Cannot create {type} from JItem.");
    }

    cast = type.GetMethod("FromJSON", [typeof(JItem)])?.CreateDelegate<Func<JItem, T>>();

    if (cast != null) return cast;

    throw new InvalidCastException($"Cannot create {type} from JItem.");
  }

  internal static Func<T, JItem> JItemSerializerFunc<T>()
  {
    Type type = typeof(T);

    // T : JItem?
    if (type.IsAssignableTo(typeof(JItem)))
    {
      return (T i) => (JItem)(object)i!;
    }

    // Is T one of the 31 types for which a conversion operator was
    // programmed in JItem?
    Func<T, JItem>? cast = typeof(JItem).GetMethod("op_Implicit", [type])?.CreateDelegate<Func<T, JItem>>();

    if (cast != null) return cast;

    // T : IJSerializable<T>?
    if (type.IsAssignableTo(typeof(IJSerializable)))
    {
      cast = type.GetMethod("ToJSON", Type.EmptyTypes)?.CreateDelegate<Func<T, JItem>>();
    }

    if (cast != null) return cast;

    throw new InvalidCastException($"Cannot create JItem from {type}.");
  }
  #endregion
}
