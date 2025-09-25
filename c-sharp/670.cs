public class Solution {
    public int MaximumSwap(int num) {
        if (num == 0) {
            return num;
        }
        int[] digits = num.ToString().Select(c => c - '0').ToArray();
        int l = digits.Length;

        // 1. gather the sequence on the left which in in decreasing order
        // 2. then look for the maximum mm on the right sequence (if it's a tie get the last one)
        // 3. look on the left the first which is lower than this and swap
        // 4. convert the digits array back into an integer
        
        // 1.
        int prev = digits[0];
        int ndx = 1;
        while (ndx < l) {
            int curr = digits[ndx];
            if (curr > prev) {
                break;
            }
            prev = curr; ndx++;
        }
        if (ndx == l) {
            return num;
        }
        int ndx_left = ndx-1;

        // 2.
        int max = 0;
        int ndx_max = -1;
        while (ndx < l) {
            if (digits[ndx] >= max) {
                max = digits[ndx];
                ndx_max = ndx;
            }
            ndx++;
        }

        // 3.
        for (int i = 0; i < l; i++) {
            if (digits[i] < max) {
                int temp = digits[i];
                digits[i] = max;
                digits[ndx_max] = temp;
                break;
            }
        }

        // convert back to int
        int res = 0;
        for (int i = 0; i < l; i++) {
            res = res * 10 + digits[i];
        }

        return res;
    }
}
