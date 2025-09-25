public class Solution {
    public int MaxUniqueSplit(string s) {
        HashSet<string> seen = new HashSet<string>();
        return backtrack(s, 0, seen);
    }
    public int backtrack(string s, int from, HashSet<string> seen) {
        if (from == s.Length) {
            return 0;
        }

        int best = 0;

        for (int to = from + 1; to <= s.Length; to++) {
            string sub = s.Substring(from, to-from);
            if (!seen.Contains(sub)) {
                seen.Add(sub);
                best = Math.Max(best, 1 + backtrack(s, to, seen));
                seen.Remove(sub);
            }
        }
        
        return best;
    }
}
