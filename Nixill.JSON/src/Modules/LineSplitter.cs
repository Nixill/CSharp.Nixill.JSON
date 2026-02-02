using System.Collections;

namespace Nixill.JSON.Modules;

public record CharPosition(char Char, int Line, int Pos);

public static class LineSplitter
{
  public static IEnumerable<CharPosition> GetPositions(IEnumerable<char> input)
  {
    IEnumerable<IEnumerable<char>> lines = GetLines(input);

    foreach ((var chars, int lineIndex) in lines.Select((l, i) => (l, i)))
    {
      foreach ((char chr, int linePos) in chars.Select((c, i) => (c, i)))
      {
        yield return new(chr, lineIndex, linePos);
      }
    }
  }

  public static IEnumerable<IEnumerable<char>> GetLines(IEnumerable<char> input)
  {
    var enm = new FinishEnumerator<char>(input.GetEnumerator());
    enm.MoveNext();

    while (!enm.Done)
    {
      yield return [.. GetLine(enm)];
    }
  }

  private static IEnumerable<char> GetLine(FinishEnumerator<char> enm)
  {
    if (enm.Done) yield break;

    while (!enm.Done)
    {
      yield return enm.Current;
      if (enm.Current == '\n')
      {
        enm.MoveNext();
        yield break;
      }
      if (enm.Current == '\r')
      {
        if (!enm.MoveNext()) yield break;
        if (enm.Current == '\n')
        {
          yield return enm.Current;
          enm.MoveNext();
        }
        yield break;
      }
      enm.MoveNext();
    }
  }
}

internal class FinishEnumerator<T> : IEnumerator<T>
{
  readonly IEnumerator<T> InternalEnumerator;

  public FinishEnumerator(IEnumerator<T> enumerator) => InternalEnumerator = enumerator;

  public T Current => InternalEnumerator.Current;

  object IEnumerator.Current => ((IEnumerator)InternalEnumerator).Current;

  public bool Done { get; private set; } = false;

  public void Dispose()
  {
    InternalEnumerator.Dispose();
  }

  public bool MoveNext()
  {
    bool result = InternalEnumerator.MoveNext();
    if (!result) Done = true;
    return result;
  }

  public void Reset()
  {
    Done = false;
    InternalEnumerator.Reset();
  }
}