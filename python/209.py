def subArrayK(target: int, nums: List[int], k: int) -> bool:
    sum = 0
    for i in range(k):
        sum += nums[i]
    if sum >= target:
        return True
    for i in range(len(nums)-k):
        sum = sum - nums[i] + nums[i+k]
        if sum >= target:
            return True
    return False

class Solution:
    def minSubArrayLen(self, target: int, nums: List[int]) -> int:
        can_full = subArrayK(target, nums, len(nums))
        if not can_full:
            return 0
        b = len(nums)
        a = 0
        while a < b:
            c = (a+b)>>1
            if subArrayK(target, nums, c):
                b = c
            else:
                a = c + 1
        return a
        
