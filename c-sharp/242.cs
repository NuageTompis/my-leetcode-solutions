public class Solution {
    public bool IsAnagram(string s, string t) {
        Dictionary<char, int> dicoS = new Dictionary<char, int>();
        Dictionary<char, int> dicoT = new Dictionary<char, int>();
        foreach (char c in s) {
            if (dicoS.ContainsKey(c)) {
                dicoS[c]++;
            } else {
                dicoS[c] = 1;
            }
        }
        foreach (char c in t) {
            if (dicoT.ContainsKey(c)) {
                dicoT[c]++;
            } else {
                dicoT[c] = 1;
            }
        }

        if (dicoS.Count != dicoT.Count) {
            return false;
        }
        foreach (var key in dicoS.Keys) {
            if (!dicoT.ContainsKey(key) || dicoT[key] != dicoS[key]) {
                return false;
            }
        }

        return true;
    }
}
