class Solution:
    def makeFancyString(self, s: str) -> str:
        ret = ""
        last = ' '
        cpt = 1
        for c in s:
            if c == last:
                cpt += 1
                if cpt < 3:
                    ret += c
            else:
                cpt = 1
                last = c
                ret += c
        return ret
