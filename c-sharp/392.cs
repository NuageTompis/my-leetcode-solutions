public class Solution {
    public bool IsSubsequence(string s, string t) {
        int ndxs = 0, ndxt = 0;
		while (ndxs < s.Length && ndxt < t.Length) {
			if (s[ndxs] == t[ndxt]) {
				ndxs++;ndxt++;
			} else {
				ndxt++;
			}
		}
		return ndxs == s.Length;
    }
}
