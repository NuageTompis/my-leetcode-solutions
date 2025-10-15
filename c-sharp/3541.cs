namespace _3541;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        string s = "successes";
        int expected = 6;
        int res = new Solution().MaxFreqSum(s);
        Assert.Equal(expected, res);
    }

    [Fact]
    public void Test2()
    {
        string s = "aeiaeia";
        int expected = 3;
        int res = new Solution().MaxFreqSum(s);
        Assert.Equal(expected, res);
    }
}

public class Solution
{
    public int MaxFreqSum(string s)
    {
        int a = (int)'a';
        int[] freq = new int[26];
        int maxFreqVow = 0;
        int maxFreqCon = 0;
        foreach (char c in s)
        {
            freq[(int)c - a]++;
        }

        int[] vowelNdc = [0, 4, 8, 14, 20, -1];
        int nextVowNdx = 0; // index in vowelNdc
        for (int i = 0; i < 26; i++)
        {
            if (i == vowelNdc[nextVowNdx])
            {
                nextVowNdx++;
                maxFreqVow = int.Max(maxFreqVow, freq[i]);
            }
            else
            {
                maxFreqCon = int.Max(maxFreqCon, freq[i]);
            }
        }

        return maxFreqVow + maxFreqCon;
    }
}
