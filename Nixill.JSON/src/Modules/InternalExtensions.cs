namespace Nixill.JSON;

internal static class InternalExtensions
{
  public static T AssignTo<T>(this T input, out T variable)
  {
    variable = input;
    return input;
  }

  public static int? NullZero(this int input) => input == 0 ? null : input;

  public static bool IsOneOf<T>(this T input, params IEnumerable<T> values)
    => values.Contains(input);

  public static IEnumerable<T> Until<T>(this IEnumerable<T> input, Predicate<T> antipredicate, int except = 0)
  {
    foreach (T item in input)
    {
      if (antipredicate(item) && except-- == 0) yield break;
      yield return item;
    }
  }

  public static T Pop<T>(this IList<T> input)
  {
    T ret = input[0];
    input.RemoveAt(0);
    return ret;
  }
}