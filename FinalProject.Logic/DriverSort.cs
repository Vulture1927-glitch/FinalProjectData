using System.Data;
using System.Linq.Expressions;
using Classlib;
namespace Classlib;

//Owner: Massimo
//Quick sort and binary search on drivers. Do not call Array.Sort, List.Sort, or LINQ OrderBy.
//Sort by Rating ascending, then by Name using string.CompareOrdinal.
//Binary search looks up a rating with == and returns the leftmost index, or -1.

public static class DriverSort
{
    public static Driver[] QuickSort(Driver[] drivers) {
        if (drivers is null) {
            throw new ArgumentNullException("Cannot operate Quicksort with a null argument.");
        } else if (drivers.Contains(null)) {
            throw new ArgumentException("Cannot operate Quicksort with a null entry in the array.");
        } else if (drivers.Length == 0) {
            return new Driver[0]{};
        } else {
            int pivot = 0;
            Driver[] semiSortedDrivers = new Driver[drivers.Length];
            int position = 0;
            int positionFromBack = 1;
            if (drivers.Length != 1) {
                foreach (Driver driver in drivers[(pivot+1)..(drivers.Length)]) {
                    bool lessAlphabetically = false;
                    for (int i = 0; i < Math.Min(drivers[pivot].Name.Length, driver.Name.Length); i++) {
                        if (drivers[pivot].Name[i] > driver.Name[i]) {
                            lessAlphabetically = true;
                            break;
                        } else if (drivers[pivot].Name[i] < driver.Name[i]) {
                            lessAlphabetically = false;
                            break;
                        }
                    }
                    if (driver.Rating < drivers[pivot].Rating) {
                        semiSortedDrivers[position] = driver;
                        position += 1;
                    } else if ((driver.Rating == drivers[pivot].Rating) && lessAlphabetically) {
                        semiSortedDrivers[position] = driver;
                        position += 1;
                    } else if (driver.Rating == drivers[pivot].Rating) {
                        semiSortedDrivers[^positionFromBack] = driver;
                        positionFromBack += 1;
                    } else if (driver.Rating > drivers[pivot].Rating) {
                        semiSortedDrivers[^positionFromBack] = driver;
                        positionFromBack += 1;
                    }
                }
            }

            semiSortedDrivers[position] = drivers[pivot];
            pivot = position;

            

            Driver[] SortedDrivers = new Driver[semiSortedDrivers.Length];
            if ((pivot-1) >= 0) {
                Array.Copy(QuickSort(semiSortedDrivers[0..pivot]) , 0, SortedDrivers, 0, 0 + pivot);
            }
            SortedDrivers[pivot] = semiSortedDrivers[pivot];
            if ((pivot+1) < semiSortedDrivers.Length){
                Array.Copy(QuickSort(semiSortedDrivers[(pivot+1)..drivers.Length]), 0 , SortedDrivers, 0 + pivot+1, drivers.Length-(pivot+1));
            }
            return SortedDrivers;
        }
    }

    public static int BinarySearch(Driver[] sortedByRatingThenName, double rating) {
        if (sortedByRatingThenName is null) {
            throw new ArgumentNullException();
        } else if (sortedByRatingThenName.Count() == 0) {
            return -1;
        } else {
            int position = sortedByRatingThenName.Count() / 2;
            int last = sortedByRatingThenName.Count();
            while (sortedByRatingThenName[position].Rating != rating) {
                if (sortedByRatingThenName[position].Rating > rating) {
                    if (position == 0 || last == position) {
                        return -1;
                    }
                    if (last < position) {
                        int k = last;
                        last = position;
                        position = (position + k)/2;
                    } else {
                        last = position;
                        position = (position + 0)/2;
                    }
                } else if (sortedByRatingThenName[position].Rating < rating) {
                    if (position == sortedByRatingThenName.Count() - 1 || last == position) {
                        return -1;
                    }
                    if (last > position) {
                        int k = last;
                        last = position;
                        position = (position + k)/2;
                    } else {
                        last = position;
                        position = (position + sortedByRatingThenName.Count())/2;
                    }
                }
            }
            try {
                while (sortedByRatingThenName[position].Rating == sortedByRatingThenName[position-1].Rating) {
                    position -= 1;
                }
            } catch (IndexOutOfRangeException) {}
            return position;
        }
    }
}
