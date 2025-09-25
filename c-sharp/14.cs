public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        int l = strs[0].Length;
        foreach (string s in strs) {
            l = Math.Min(l,s.Length);
        }
        string res = "";
        for (int i = 0; i < l; i++) {
            char c = strs[0][i];
            foreach (string s in strs) {
                if (s[i] != c) {
                    return res;
                }
            }
            res += c;
        }
        return res;
    }
}
