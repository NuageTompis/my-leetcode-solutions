class Solution(object):
    def canJump(self, nums):
        """
        :type nums: List[int]
        :rtype: bool
        """
        l = len(nums)
        if l < 1:
            return 0
        target = l-1
        dist = 1
        ndx = l-2
        while ndx >= 0:
            if nums[ndx] < dist:
                dist += 1
            else:
                target = ndx
                dist = 1  
            ndx -= 1      
        return target == 0

