namespace _17;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        string digits = "23";
        var expected = new List<string> { "ad", "ae", "af", "bd", "be", "bf", "cd", "ce", "cf" };
        var res = new Solution().LetterCombinations(digits);
        Assert.Equal(expected, res);
    }

    [Fact]
    public void Test2()
    {
        string digits = "";
        var expected = new List<string> { };
        var res = new Solution().LetterCombinations(digits);
        Assert.Equal(expected, res);
    }

    [Fact]
    public void Test3()
    {
        string digits = "2";
        var expected = new List<string> { "a", "b", "c" };
        var res = new Solution().LetterCombinations(digits);
        Assert.Equal(expected, res);
    }
}

public class Solution
{
    public IList<string> LetterCombinations(string digits)
    {
        if (digits.Length == 0) return [];

        string[] dico = { "", "", "abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz" };
        // previous combinaisons
        List<string> prevComb = new List<string> { "" };
        foreach (char c in digits)
        {
            List<string> combinaisons = new List<string>(prevComb.Count * 4);
            foreach (string p in prevComb)
            {
                foreach (char l in dico[c - '0'])
                {

                    combinaisons.Add(p + l);
                }
            }
            prevComb = combinaisons;
        }

        return prevComb;
    }
}
