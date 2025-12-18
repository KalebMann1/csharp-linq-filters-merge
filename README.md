# C# LINQ Practice: Filters and Sequence Merging

This project contains three small C# exercises that use LINQ to filter,
transform, and merge sequences of integers. Each exercise implements a static
method that operates on `IEnumerable<int>` and returns a new filtered sequence.

---

## Problem 1: myFilter (cube + filter odds)

```csharp
public static IEnumerable<int> myFilter(IEnumerable<int> input)
{
    // 1. Remove all multiples of 5 greater than 50
    // 2. Cube each remaining number
    // 3. Remove any resulting integer that is even
}
