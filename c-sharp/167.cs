public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        for (int i = 0; i < numbers.Length - 1; i++) {
            int res = BinSearch(numbers, target - numbers[i], i+1);
            if (res != -1) {
                int[] ret = new int[] {i+1, res+1};
                return ret;
            }
        }
        return null;
    }
    int BinSearch(int[] numbers, int targ, int from) {
            int a = from, b = numbers.Length - 1; // use "to" and update it !
            while (a <= b) {
                int c = (a+b) >> 1;
                if (numbers[c] == targ) {
                    return c;
                } else if (numbers[c] < targ) {
                    a = c + 1;
                } else {
                    b = c - 1;
                }
            }
            return -1;
        }
        

}
