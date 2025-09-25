public class Solution {
    public int HIndex(int[] citations) {
        // binary search between 0 and citations.Length
        int a = 0, b = citations.Length;
        while (a < b) {
            int c = (a+b) >> 1;
            if (Valid(citations, c)) {
                a = c + 1;
            } else {
                b = c - 1;
            }
        }
        if (Valid(citations, a)) {
            return a;
        } else {
            return a-1;
        }
    }

    public bool Valid(int[] citations, int amount) {
        int c = 0;
        foreach (int cit in citations) {
            if (cit >= amount) {
                c++;
                if (c >= amount) {
                    return true;
                }
            }
        }
        return false;
    }
}
