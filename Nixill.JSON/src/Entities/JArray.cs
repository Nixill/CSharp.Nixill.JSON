using System.Collections;
using System.Reflection;
using Nixill.JSON.Interfaces;

namespace Nixill.JSON.Structure;

/// <summary>
///   A JSON item representing an ordered collection of other JSON items.
/// </summary>
public class JArray : JItem, IList<JItem>
{
  List<JItem> Items;

  /// <summary>
  ///   Creates an empty JArray.
  /// </summary>
  public JArray()
  {
    Items = [];
  }

  /// <summary>
  ///   Creates a JArray from an existing collection of items, all passed
  ///   by reference.
  /// </summary>
  /// <param name="items">The items.</param>
  public JArray(params IEnumerable<JItem> items)
  {
    Items = [.. items];
  }

  /// <summary>
  ///   Creates a JArray from deep clones of items, all copied by value.
  /// </summary>
  /// <param name="items">The items.</param>
  /// <returns>The cloned JArray.</returns>
  public static JArray FromClones(params IEnumerable<JItem> items) => [.. items.Select(i => i.DeepClone())];

  /// <summary>
  ///   Returns this JArray, unmodified.
  /// </summary>
  /// <returns>This JArray.</returns>
  public override JArray AsArray() => this;

  /// <summary>
  ///   Returns a sequence of this JArray's deserialized values.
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
  ///   <typeparamref name="T"/> does not meet the constraints detailed in
  ///   the remarks.
  /// </exception>
  public override IEnumerable<T> AsSequence<T>() => this.Select(JItemDeserializerFunc<T>());

  /// <summary>
  ///   Returns a sequence of the values of this JArray transformed into
  ///   new values.
  /// </summary>
  /// <typeparam name="T">The type of items to return.</typeparam>
  /// <param name="selector">
  ///   The function that transforms the items.
  /// </param>
  /// <returns>The sequence of transformed items.</returns>
  public override IEnumerable<T> AsSequence<T>(Func<JItem, T> selector) => this.Select(selector);

  /// <summary>
  ///   Creates a deep clone of this JArray.
  /// </summary>
  /// <returns>The clone.</returns>
  /// <remarks>
  ///   <para>
  ///     A deep clone means that all child objects are also cloned.
  ///     Changing values within those objects does not change children of
  ///     this object.
  ///   </para>
  ///   <para>
  ///     Calling <c>array.DeepClone()</c> is the same as calling
  ///     <c>JArray.FromClones(array)</c>.
  ///   </para>
  /// </remarks>
  public override JItem DeepClone() => FromClones(this);

  /// <summary>
  ///   Creates a surface clone of this JArray.
  /// </summary>
  /// <returns>The clone.</returns>
  /// <remarks>
  ///   <para>
  ///     A surface clone means that all child objects are copied by
  ///     reference. Changing values within those objects is reflected on
  ///     children of this object (but replacing those objects is not).
  ///   </para>
  ///   <para>
  ///     Calling <c>array.SurfaceClone()</c> is the same as calling
  ///     <c>new JArray(array)</c>.
  ///   </para>
  /// </remarks>
  public override JItem SurfaceClone() => new JArray(Items);

  /// <summary>
  ///   Returns a JSON string representation of this JArray, with no
  ///   pretty printing.
  /// </summary>
  /// <returns>The string.</returns>
  public override string ToJsonString() => "[" + string.Join(",", Items.Select(i => i.ToJsonString())) + "]";

  /// <summary>
  ///   Gets or sets the value at that position within this JArray.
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
  /// <exception cref="ArgumentOutOfRangeException">
  ///   A negative index, or one greater than or equal to the length of
  ///   the array, was specified.
  /// </exception>
  public override JItem this[int index] { get => Items[index]; set => Items[index] = value; }

  /// <summary>
  ///   Gets or sets the value at the given index within this JArray.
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
  /// <exception cref="ArgumentOutOfRangeException">
  ///   An index with a value greater than the length of the array, a
  ///   from-end index with a value of 0, or a from-start index with a
  ///   value equal to the length of the array, was specified.
  /// </exception>
  public override JItem this[Index index] { get => Items[index]; set => Items[index] = value; }

  /// <summary>
  ///   Gets a copy of the specified slice of this JArray.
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
  /// <exception cref="ArgumentOutOfRangeException">
  ///   Either index has a value greater than the length of the array, or
  ///   the calculated start index is higher than the calculated end index.
  /// </exception>
  public override JArray this[Range range] { get => FromClones(Items[range]); }

  /// <summary>
  ///   Gets the number of elements contained within this JArray.
  /// </summary>
  public int Count => Items.Count;

  /// <summary>
  ///   Adds an item to this JArray.
  /// </summary>
  /// <param name="item">The item to add.</param>
  public void Add(JItem item) => Items.Add(item);

  /// <summary>
  ///   Adds an item to this JArray.
  /// </summary>
  /// <typeparam name="T">The type of item being added.</typeparam>
  /// <param name="item">The item being added.</param>
  public void Add<T>(T item) where T : IJSerializable => Items.Add(item.ToJSON());

  /// <summary>
  ///   Removes all items from this JArray.
  /// </summary>
  public void Clear() => Items.Clear();

  /// <summary>
  ///   Checks whether or not this JArray contains an item.
  /// </summary>
  /// <param name="item">The item to find.</param>
  /// <returns>Whether or not the item is present in the JArray.</returns>
  public bool Contains(JItem item) => Items.Contains(item);

  /// <summary>
  ///   Checks whether or not this JArray contains the JSON representation
  ///   of an item.
  /// </summary>
  /// <typeparam name="T">The type of item to find.</typeparam>
  /// <param name="item">The item to find.</param>
  /// <returns>
  ///   Whether or not the JSON representation of the item is present in the JArray.
  /// </returns>
  public bool Contains<T>(T item) where T : IJSerializable => Items.Contains(item.ToJSON());

  /// <summary>
  ///   Returns an enumerator over the items in this JArray.
  /// </summary>
  /// <returns>The enumerator.</returns>
  public IEnumerator<JItem> GetEnumerator() => Items.GetEnumerator();

  /// <summary>
  ///   Gets the index of an item in this JArray.
  /// </summary>
  /// <param name="item">The item to find.</param>
  /// <returns>
  ///   The zero-based index of the item, if found; otherwise -1.
  /// </returns>
  public int IndexOf(JItem item) => Items.IndexOf(item);

  /// <summary>
  ///   Gets the index of the JSON representation of an item in this JArray.
  /// </summary>
  /// <typeparam name="T">The type of item to find.</typeparam>
  /// <param name="item">The item to find.</param>
  /// <returns>
  ///   The zero-based index of the item, if found; otherwise -1.
  /// </returns>
  public int IndexOf<T>(T item) where T : IJSerializable => Items.IndexOf(item.ToJSON());

  /// <summary>
  ///   Inserts an item into this JArray at the specified index.
  /// </summary>
  /// <param name="index">
  ///   The zero-based index at which <paramref name="item"/> should be
  ///   inserted.
  /// </param>
  /// <param name="item">The item to insert into this JArray.</param>
  public void Insert(int index, JItem item) => Items.Insert(index, item);

  /// <summary>
  ///   Inserts the JSON representation of an item into this JArray at the
  ///   specified index.
  /// </summary>
  /// <typeparam name="T">The type of item being added.</typeparam>
  /// <param name="index">
  ///   The zero-based index at which <paramref name="item"/> should be
  ///   inserted.
  /// </param>
  /// <param name="item">
  ///   The item whose JSON representation should be inserted into this
  ///   JArray.
  /// </param>
  public void Insert<T>(int index, T item) where T : IJSerializable => Items.Insert(index, item.ToJSON());

  /// <summary>
  ///   Removes the first occurrence of the specified item from this
  ///   JArray.
  /// </summary>
  /// <param name="item">The item to remove.</param>
  /// <returns>
  ///   <see langword="true"/> iff the item was successfully removed from
  ///   this JArray. <see langword="false"/> otherwise, usually indicating
  ///   that this JArray did not contain the item.
  /// </returns>
  public bool Remove(JItem item) => Items.Remove(item);

  /// <summary>
  ///   Removes the first occurrence of the JSON representation of the
  ///   specified item from this JArray.
  /// </summary>
  /// <param name="item">
  ///   The item whose JSON representation should be removed.
  /// </param>
  /// <returns>
  ///   <see langword="true"/> iff the item was successfully removed from
  ///   this JArray. <see langword="false"/> otherwise, usually indicating
  ///   that this JArray did not contain the item.
  /// </returns>
  public bool Remove<T>(T item) where T : IJSerializable => Items.Remove(item.ToJSON());

  /// <summary>
  ///   Removes the item at the specified index of the JArray.
  /// </summary>
  /// <param name="index">The index at which to remove an item.</param>
  public void RemoveAt(int index) => Items.RemoveAt(index);

  /// <summary>
  ///   Returns whether or not this JArray equals another object.
  /// </summary>
  /// <remarks>
  ///   Another object is considered equal to this array if that other
  ///   object is also a JArray, with a sequence of <see cref="JItem"/>s
  ///   with equal values to the items of this JArray, in the same order.
  /// </remarks>
  /// <param name="obj">The object to check for equality.</param>
  /// <returns>
  ///   <see langword="true"/> iff <paramref name="obj"/> is a JArray with
  ///   items equal to this JArray's items in the same order.
  /// </returns>
  public override bool Equals(object? obj) => (obj is JArray ja) ? this.SequenceEqual(ja) : false;

  /// <summary>
  ///   Returns whether or not this JArray equals another object.
  /// </summary>
  /// <remarks>
  ///   Another object is considered value-equal to this JArray if that
  ///   other object is also a sequence of <see cref="JItem"/>s with equal
  ///   values to the items of this JArray, in the same order.
  /// </remarks>
  /// <param name="obj">The object to check for equality.</param>
  /// <returns>
  ///   <see langword="true"/> iff <paramref name="obj"/> is a sequence
  ///   with items equal to this JArray's items in the same order.
  /// </returns>
  public override bool ValueEquals(object? obj) => (obj is IEnumerable<JItem> ja) ? this.SequenceEqual(ja) : false;

  /// <summary>
  ///   Returns the hash code of this JArray.
  /// </summary>
  /// <remarks>
  ///   The hash code of a JArray is
  ///   <c>Items.Index().Aggregate(0, (a, i) => a ^ i.GetHashCode())</c>.
  /// </remarks>
  /// <returns>The hash code.</returns>
  public override int GetHashCode() => Items.Index().Aggregate(0, (a, i) => a ^ i.GetHashCode());

  bool ICollection<JItem>.IsReadOnly => false;
  void ICollection<JItem>.CopyTo(JItem[] array, int arrayIndex) => Items.CopyTo(array, arrayIndex);
  IEnumerator IEnumerable.GetEnumerator() => Items.GetEnumerator();
}

public static partial class JArrayObjectExtensions
{
  /// <summary>
  ///   Copies this sequence into a <see cref="JArray"/>.
  /// </summary>
  /// <typeparam name="T">The type of items in the sequence.</typeparam>
  /// <remarks>
  ///   <typeparamref name="T"/> must be one of <see cref="bool"/>,
  ///   <see cref="byte"/>, <see cref="sbyte"/>, <see cref="BigInteger"/>,
  ///   <see cref="float"/>, <see cref="double"/>, <see cref="decimal"/>;
  ///   <see cref="short"/>, <see cref="int"/>, <see cref="nint"/>, <see cref="long"/>,
  ///   or their unsigned equivalents; the nullable equivalent of any of
  ///   those; <see cref="JItem"/> or any of its derivatives; or <see cref="string"/>.
  ///   Otherwise, <typeparamref name="T"/> must implement <see cref="IJSerializable"/>.
  /// </remarks>
  /// <param name="items">The sequence.</param>
  /// <returns>The JArray constructed from this sequence.</returns>
  public static JArray AsJArray<T>(this IEnumerable<T> items) => [.. items.Select(JItem.JItemSerializerFunc<T>())];
}