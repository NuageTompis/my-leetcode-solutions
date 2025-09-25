public class Solution {
    public int Candy(int[] ratings) {
        int prev = ratings[0];
        int prev_c = 1; // amount we gave to the previous one
        int total = prev_c;
        int ndx = 1;
        int sequence = 1;
        (int, int) peak = (0, 1); // (index of the last peak, candies we have)

        while (ndx < ratings.Length) {
            int curr = ratings[ndx];
            if (curr > prev) {
                total += ++prev_c;
                sequence = 1;
                peak = (ndx, prev_c);
            } else if (curr < prev) {
                total += sequence;
                // if the peak was high enough, remove this addition
                if (peak.Item2 > ndx - peak.Item1) {
                    total--;
                }
                prev_c = 1;
                total += prev_c;
                sequence++;
            } else {
                prev_c = 1;
                total += prev_c;
                sequence = 1;
                peak = (ndx, prev_c);
            }
            prev = curr;
            ndx++;
        }

        return total;
    }
}
