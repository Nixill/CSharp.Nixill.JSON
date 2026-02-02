# Passing by reference vs. passing by value
When working with nested `JObject`s and `JArray`s, you need to be mindful whether you're passing these collections around by reference or by value. Most operations that don't explicitly specify pass by reference. For example:

```cs
JArray array1 = new JArray { new JArray { 1, 2, 3 }, new JArray { 2, 4, 6 }, new JArray { 3, 6, 8 } };
JArray array2 = array1;
Console.WriteLine(array1[2][2]); // outputs 8
Console.WriteLine(array1.Count); // outputs 3
JArray thirdArray = (JArray)array2[2];
thirdArray[2] = 9;
JArray fourthArray = new JArray { 4, 8, 12 };
array2.Add(fourthArray);
Console.WriteLine(array1[2][2]); // outputs 9
Console.WriteLine(array1.Count); // outputs 4
```

You can create a "surface-level clone" using either the `SurfaceClone()` method or a constructor. This creates a new collection with all of its members copied by reference; modifying any child collections will still change the original, but modifying direct members of the collection does not. For example:

```cs
JArray array1 = new JArray { new JArray { 1, 2, 3 }, new JArray { 2, 4, 6 }, new JArray { 3, 6, 8 } };
JArray array2 = new JArray(array1); // "array1.SurfaceClone()" would do the same.
Console.WriteLine(array1[2][2]); // outputs 8
Console.WriteLine(array1.Count); // outputs 3
JArray thirdArray = (JArray)array2[2];
thirdArray[2] = 9;
JArray fourthArray = new JArray { 4, 8, 12 };
array2.Add(fourthArray);
Console.WriteLine(array1[2][2]); // outputs 9
Console.WriteLine(array1.Count); // outputs 3
```

If you want a fully unlinked clone, use the `DeepClone()` method or static `FromClones()` methods. This creates a fully unlinked clone with all sub-collections also unlinked and copied by value. Modifying anything in the new clone won't change the original. For example:

```cs
JArray array1 = new JArray { new JArray { 1, 2, 3 }, new JArray { 2, 4, 6 }, new JArray { 3, 6, 8 } };
JArray array2 = JArray.FromClones(array1); // "array1.DeepClone()" would do the same.
Console.WriteLine(array1[2][2]); // outputs 8
Console.WriteLine(array1.Count); // outputs 3
JArray thirdArray = (JArray)array2[2];
thirdArray[2] = 9;
JArray fourthArray = new JArray { 4, 8, 12 };
array2.Add(fourthArray);
Console.WriteLine(array1[2][2]); // outputs 8
Console.WriteLine(array1.Count); // outputs 3
```
