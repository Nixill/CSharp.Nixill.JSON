using Nixill.JSON.Modules;
using Nixill.JSON.Structure;

namespace Nixill.JSON.Formatting;

public static class JFormatters
{
  public static string Minimal(JItem item) => item.ToJsonString();

  public static string PrettyPrint(JItem item, string indentation = "    ", string newlines = "\n")
    => string.Join(newlines, PrettyPrintR(item, indentation));

  static IEnumerable<string> PrettyPrintR(JItem item, string indentation = "    ")
  {
    if (item is JObject obj)
    {
      if (obj.Count > 0)
      {
        yield return "{";
        JNode[] nodes = [.. obj];
        foreach ((int n, JNode node) in nodes.Index())
        {
          string[] lines = [.. PrettyPrintR(node.Value)];
          foreach ((int l, string line) in lines.Index())
          {
            string ret = line;
            if (l == 0) ret = $"{StringParser.FormatValue(node.Key, QuoteMode.DoubleQuotes)}: {ret}";
            if (l == lines.Length - 1 && n < nodes.Length - 1) ret = $"{ret},";
            yield return $"{indentation}{ret}";
          }
        }
        yield return "}";
      }
      else yield return "{}";
    }

    else if (item is JArray arr)
    {
      if (arr.Count > 0)
      {
        yield return "[";
        JItem[] values = [.. arr];
        foreach ((int v, JItem value) in values.Index())
        {
          string[] lines = [.. PrettyPrintR(value)];
          foreach ((int l, string line) in lines.Index())
          {
            string ret = line;
            if (l == lines.Length - 1 && v < values.Length - 1) ret = $"{ret},";
            yield return $"{indentation}{ret}";
          }
        }
        yield return "]";
      }
    }

    else yield return item.ToJsonString();
  }
}