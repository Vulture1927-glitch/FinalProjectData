namespace Classlib;

//Owner: Massimo
//Quick sort and binary search on drivers. Do not call Array.Sort, List.Sort, or LINQ OrderBy.
//Sort by Rating ascending, then by Name using string.CompareOrdinal.
//Binary search looks up a rating with == and returns the leftmost index, or -1.

public static class DriverSort
{
    public static void QuickSort(Driver[] drivers) =>
        throw new NotImplementedException("Tests/Massimo/QuickSortTests.cs");

    public static int BinarySearch(Driver[] sortedByRatingThenName, double rating) =>
        throw new NotImplementedException("Tests/Massimo/BinarySearchTests.cs");
}
