namespace leetcode_cs;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        int[] spells = [5, 1, 3]; int[] potions = [1, 2, 3, 4, 5]; int success = 7;
        int[] res = new Solution().SuccessfulPairs(spells, potions, success);
        int[] expected = [4, 0, 3];
        Assert.Equal(expected, res);
    }

    [Fact]
    public void Test2()
    {
        int[] spells = [3, 1, 2]; int[] potions = [8, 5, 8]; int success = 16;
        int[] res = new Solution().SuccessfulPairs(spells, potions, success);
        int[] expected = [2, 0, 2];
        Assert.Equal(expected, res);
    }

    [Fact]
    public void TestAggregate()
    {
        int[] sortedPotions = [1, 1, 2, 7, 7];
        List<(int, int)> res = new Solution().Aggregate(sortedPotions);
        List<(int, int)> expected = new List<(int, int)> { (1, 2), (2, 3), (7, 5) };
        Assert.Equal(expected, res);
    }

    [Fact]
    public void TestBinarySearch()
    {
        List<(int, int)> list = new List<(int, int)> { (7, -1), (5, -1), (4, -1), (2, -1), };
        var res = Solution.Search(list, 0);
        Assert.Equal((false, 4), res);
        res = Solution.Search(list, 2);
        Assert.Equal((true, 3), res);
        res = Solution.Search(list, 6);
        Assert.Equal((false, 1), res);
        res = Solution.Search(list, 8);
        Assert.Equal((false, 0), res);
        res = Solution.Search(list, 7);
        Assert.Equal((true, 0), res);
    }
}

public class Solution
{
    public static (bool, int) Search(List<(int, int)> list, int target)
    {
        int left = 0;
        int right = list.Count - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (list[mid].Item1 == target)
            {
                return (true, mid);
            }
            else if (list[mid].Item1 > target)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return (false, left);
    }

    public int[] SuccessfulPairs(int[] spells, int[] potions, long success)
    {
        Array.Sort(potions, (a, b) => b.CompareTo(a));

        int n = spells.Length;
        int[] res = new int[n];

        List<(int, int)> aggregated = Aggregate(potions);


        for (int i = 0; i < n; i++)
        {
            int p = spells[i];
            double minPower_d = (success + p - 1) / p;
            if (minPower_d > Int32.MaxValue) continue;

            int minPower = (int)(minPower_d);
            (bool found, int index) = Search(aggregated, minPower);
            if (found)
            {
                res[i] = aggregated[index].Item2;
            }
            else
            {
                if (index > 0) res[i] = aggregated[index - 1].Item2;
            }
        }
        return res;
    }

    public List<(int, int)> Aggregate(int[] sortedPotions)
    {
        int n = sortedPotions.Length;
        int prevPotion = sortedPotions[0];
        List<(int, int)> aggregate = new List<(int, int)>(n);
        for (int i = 1; i < n; i++)
        {
            int p = sortedPotions[i];
            if (p != prevPotion)
            {
                aggregate.Add((prevPotion, i));
                prevPotion = p;
            }
        }
        aggregate.Add((prevPotion, n));
        return aggregate;
    }
}
