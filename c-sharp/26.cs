public class Solution {
    public int RemoveDuplicates(int[] nums) {
		List<int> ndc = new List<int>();
		
		int curr = 0;
		while (curr < nums.Length-1) {
			if (nums[curr] == nums[curr+1]) {
				ndc.Add(curr+1);
			}
			curr++;
		}

		int slide = 0;
		int ndx = 0;
		for (int i = 0; i < nums.Length; i++) {
            if (ndx < ndc.Count) {
                if (i == ndc[ndx]) {
                    // there is a duplicate at this index, we will replace it
                    continue;
                } else if (i < ndc[ndx]) {
                    // this duplicate is further, we can slide and get to the next one
                } else {
                    // there is a duplicate beefore us, increment the slide
                    slide++;
                    ndx++;
                }
            }
			nums[i-slide] = nums[i];
		}
		
		return nums.Length - ndc.Count;
    }
}
