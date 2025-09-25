public class Solution {
    public int LengthOfLongestSubstring(string s) {
        HashSet<char> chars = new HashSet<char>();

		int length = 0;
		int best = length;
        for (int i = 0; i < s.Length; i++) {
            char c = s[i];
			if (chars.Contains(c)) {
				for (int j = 1; j <= length; j++) {
					if (s[i-j] == c) {
						for (int k = j+1; k <= length; k++) {
							chars.Remove(s[i-k]);
						}
						length = j;
						break;
					}
				}
			}
			else {
				chars.Add(c);
				length++;
				if (length > best) {
					best = length;
				}
			}
        }
		
		return best;
    }
}
