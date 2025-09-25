class Solution:
    def rotateString(self, s: str, goal: str) -> bool:
        l = len(s)
        if l != len(goal):
            return False
        ndx = 0
        for i in range(l):
            if s[i] == goal[0]:
                ndx = i
                j = 1
                while j < l:
                    if s[(ndx+j)%l] != goal[j]:
                        break
                    j += 1
                if j == l:
                    return True
        return False

                    
                
