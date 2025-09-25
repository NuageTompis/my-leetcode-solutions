class Solution:
    def evalRPN(self, tokens) -> int:
        nums = []
        for t in tokens:
            match t:
                case '+':
                    nums[-2] += nums[-1]
                    nums.pop()
                case '-':
                    nums[-2] -= nums[-1]
                    nums.pop()
                case '*':
                    nums[-2] *= nums[-1]
                    nums.pop()
                case '/':
                    if nums[-2] ^ nums[-1] < 0:
                        nums[-2] = math.ceil(nums[-2] / nums[-1])
                    else:
                        nums[-2] //= nums[-1]
                    nums.pop()
                case _:
                    nums.append(int(t))
        return nums[0]
