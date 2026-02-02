using System.Collections;
using Nixill.JSON.Enum;
using Nixill.JSON.Exceptions;
using Nixill.JSON.Structure;
using Nixill.JSON.Tokens;

namespace Nixill.JSON.Modules;

public static class JParser
{
  public static JItem Parse(IEnumerable<char> input)
    => Parse(JTokenizer.Tokenize(input));

  public static JItem Parse(IEnumerable<JToken> tokens)
  {
    var tokenList = tokens.Where(t => JTokenType.ParsedToken.HasFlag(t.TokenType)).ToList();
    JArray root = new JArray(); // Used to let the top-level JItem use the same adding logic as the rest of the doc
    Stack<JItem> stack = new([root]);

    while (tokenList.Count > 0)
    {
      JItem stackTop = stack.Peek();
      string? propertyName = null;
      JToken token = tokenList.Pop();

      if (token.TokenType == JTokenType.ObjectKey)
      {
        propertyName = StringParser.ParseValue(token.Contents);
        token = tokenList.Pop();
      }

      JItem? item = null;

      switch (token.TokenType)
      {
        case JTokenType.ObjectStart:
          item = new JObject();
          stack.Push(item);
          break;
        case JTokenType.ArrayStart:
          item = new JArray();
          stack.Push(item);
          break;
        case JTokenType.ObjectEnd or JTokenType.ArrayEnd:
          stack.Pop();
          break;
        case JTokenType.NullValue: item = JNull.Instance; break;
        case JTokenType.TrueValue: item = JBool.TrueInstance; break;
        case JTokenType.FalseValue: item = JBool.FalseInstance; break;
        case JTokenType.NumericValue: item = new JNumber(token.Contents); break;
        case JTokenType.StringValue: item = new JString(token.Contents, true); break;
      }

      if (item != null)
      {
        if (stackTop is JArray array) array.Add(item);
        else if (stackTop is JObject obj) obj.Add(propertyName!, item);
      }
    }

    return root[0];
  }
}
