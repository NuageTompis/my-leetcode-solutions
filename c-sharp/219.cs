public class Solution {
    public bool ContainsNearbyDuplicate(int[] nums, int k) {
        Dictionary<int, int> seen = new Dictionary<int, int>(); // value, index
        for (int i = 0; i < nums.Length; i++) {
            if (seen.TryGetValue(nums[i], out int ndx)) {
                if (i - ndx <= k) {
                    return true;
                } else {
                    seen[nums[i]] = i;
                }
            } else {
                seen.Add(nums[i], i);
            }
        }
        return false;
    }
}
