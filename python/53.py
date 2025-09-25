class Solution(object):
    def maxSubArray(self, nums):
        """
        :type nums: List[int]
        :rtype: int
        """
        block = 0
        best = nums[0]
        for i in nums:
            block += i
            if block > best:
                best = block
            if block < 0:
                block = 0
        return best
