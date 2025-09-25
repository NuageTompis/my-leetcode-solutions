public class Solution {
    public IList<string> SummaryRanges(int[] nums) {
        List<string> res = new List<string>();
        int ndx = 0;
        while (ndx < nums.Length) {
            int curr = nums[ndx];
            int i = ndx + 1;
            while (i < nums.Length && nums[i] == nums[i-1]+1) {
                i++;
            }
            if (curr == nums[i-1]) {
                res.Add(curr.ToString());
            } else {
                res.Add(curr + "->" + nums[i-1]);
            }

            ndx = i;
        }

        return res;
    }
}
