public class Solution {
    public void Merge(int[] nums1, int m, int[] nums2, int n) {
        int i2 = n-1;
        int i1 = m-1;
        int k = i1+i2+1;
        
        while (i2 >= 0) {
            if (i1 < 0 || nums2[i2] > nums1[i1]) {
                nums1[k--] = nums2[i2--];
            } else {
                nums1[k--] = nums1[i1--];
            }
        }
    }
}
