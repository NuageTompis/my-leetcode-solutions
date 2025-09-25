class Solution:
    def merge(self, intervals):
        intervals = sorted(intervals)
        res = [intervals[0]]
        for i in range(1, len(intervals)):
            last = res.pop()
            if intervals[i][0] > last[1]:
                res.append(last)
                res.append(intervals[i])
            else:
                last[1] = max(last[1], intervals[i][1])
                res.append(last)
        return res
