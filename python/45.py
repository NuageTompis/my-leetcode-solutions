class Solution(object):
    def jump(self, nums):
        """
        :type nums: List[int]
        :rtype: int
        """
        near = 0
        far = 0
        jumps = 0
        farthest = 0
        while far < len(nums)-1:
            for i in range(near, far+1):
                if nums[i] + i > farthest:
                    farthest = nums[i] + i
            near = far + 1
            far = farthest
            jumps += 1
        return jumps
