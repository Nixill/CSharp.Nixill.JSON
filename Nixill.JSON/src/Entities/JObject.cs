
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using Nixill.JSON.Modules;

namespace Nixill.JSON.Structure;

public class JObject : JItem, ICollection<JNode>
{
  Dictionary<string, JItem> Nodes;

  public JObject()
  {
    Nodes = [];
  }

  public JObject(params IEnumerable<JNode> nodes)
  {
    Nodes = [];
    foreach (JNode node in nodes) Nodes[node.Key] = node.Value;
  }

  public static JObject FromClones(params IEnumerable<JNode> items) => [.. items.Select(jn => (jn.Key, jn.Value.DeepClone()))];
  public override JObject AsObject() => this;
  public override IEnumerable<KeyValuePair<string, T>> AsKVPSequence<T>(Func<JItem, T> selector) => this.Select(n => new KeyValuePair<string, T>(n.Key, selector(n.Value)));
  public override JItem DeepClone() => FromClones(this);
  public override JItem SurfaceClone() => new JObject(this);
  public override string ToJsonString() => "{" + string.Join(",", Nodes.Select(jn => ((JNode)jn).ToJsonString())) + "}";

  public override bool Equals(object? obj) => obj is JObject jobj &&
    jobj.OrderBy(kvp => kvp.Key).SequenceEqual(this.OrderBy(kvp => kvp.Key));
  public override int GetHashCode() => Nodes.Select((kvp, ind) => (kvp.Key, kvp.Value, ind)).Aggregate(0, (a, i) => a ^ i.GetHashCode());

  public override bool ValueEquals(object? obj) => obj is IEnumerable<JNode> ie &&
    ie.OrderBy(n => n.Key).SequenceEqual(this.OrderBy(n => n.Key));

  public void Add(JNode node) => Nodes[node.Key] = node.Value;
  public void Add(string key, JItem value) => Nodes[key] = value;
  public void AddClone(JNode node) => Nodes[node.Key] = node.Value.DeepClone();
  public void AddClone(string key, JItem value) => Nodes[key] = value.DeepClone();
  public void Clear() => Nodes.Clear();
  public bool Contains(JNode node) => Nodes.TryGetValue(node.Key, out JItem? item) && item == node.Value;
  public bool ContainsKey(string key) => Nodes.ContainsKey(key);
  public bool ContainsValue(JItem value) => Nodes.ContainsValue(value);
  public void CopyTo(JNode[] array, int index) => Nodes
    .Select(kvp => (JNode)kvp)
    .ToList()
    .CopyTo(array, index);
  public bool Remove(JNode node) => Contains(node) && Nodes.Remove(node.Key);
  public bool Remove(string key) => Nodes.Remove(key);
  public bool Remove(string key, [MaybeNullWhen(false)] out JItem value) => Nodes.Remove(key, out value);
  public bool TryGetValue(string key, [MaybeNullWhen(false)] out JItem value) => Nodes.TryGetValue(key, out value);
  public bool TryAdd(string key, JItem value) => Nodes.TryAdd(key, value);
  public int Count => Nodes.Count;
  bool ICollection<JNode>.IsReadOnly => false;
  public IEnumerator<JNode> GetEnumerator() => Nodes.Select(kvp => (JNode)kvp).GetEnumerator();
  IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

  public override JItem this[string key]
  {
    get => Nodes.TryGetValue(key, out JItem? val) ? val : JNull.Instance;
    set => Nodes[key] = value;
  }

  public ICollection<string> Keys => Nodes.Keys;
  public ICollection<JItem> Values => Nodes.Values;
}

public record class JNode(string key, JItem value)
{
  public readonly string Key = key;
  public readonly JItem Value = value;

  public override string ToString() => ToJsonString();

  public string ToJsonString() => StringParser.FormatValue(Key, QuoteMode.DoubleQuotes) + ":" + Value.ToJsonString();

  public static implicit operator (string Key, JItem Value)(JNode node) => (node.Key, node.Value);
  public static implicit operator KeyValuePair<string, JItem>(JNode node) => new(node.Key, node.Value);

  public static implicit operator JNode((string Key, JItem Value) tuple) => new(tuple.Key, tuple.Value);
  public static implicit operator JNode(KeyValuePair<string, JItem> kvp) => new(kvp.Key, kvp.Value);
}

public static partial class JArrayObjectExtensions
{
  public static JObject AsJObject(this IEnumerable<KeyValuePair<string, JItem>> nodes) => [.. nodes];
  public static JObject AsJObject(this IEnumerable<(string, JItem)> nodes) => [.. nodes];
}