class Solution(object):
    def reverse(self, nums, i, j):
        print("revesing", i, j)
        while (i < j):
            temp = nums[i]
            nums[i] = nums[j]
            nums[j] = temp
            i+=1
            j-=1
    
    def rotate(self, nums, k):
        """
        :type nums: List[int]
        :type k: int
        :rtype: None Do not return anything, modify nums in-place instead.
        """
        l = len(nums)
        k = k % l
        self.reverse(nums, 0, l-1-k)
        self.reverse(nums, l-k, l-1)
        self.reverse(nums, 0, l-1)

