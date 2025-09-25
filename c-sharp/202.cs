public class Solution {
    public bool IsHappy(int n) {
		HashSet<int> seen = new HashSet<int>();
		
		while (!seen.Contains(n)) {
			seen.Add(n);
			string n_str = n.ToString();
			int new_n = 0;
			foreach (char c in n_str) {
				int digit = (int) c - '0';
				new_n += digit*digit;
			}
			n = new_n;
		}
		
		
        return n == 1;
    }
}
