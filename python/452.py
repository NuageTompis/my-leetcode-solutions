class Solution:
    def findMinArrowShots(self, points):
        points = sorted(points)
        count = 1
        end = points[0][1] # end of the current interval
        for i in range(1, len(points)):
            if points[i][0] > end:
                end = points[i][1]
                count += 1
            else:
                end = min(end, points[i][1])
        return count
