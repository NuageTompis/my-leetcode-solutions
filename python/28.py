class Solution:
    def strStr(self, haystack: str, needle: str) -> int:
        ndx = haystack.find(needle[0])
        if ndx == -1:
            return -1
        while True:
            ndx2 = ndx + len(needle)
            if ndx2 > len(haystack):
                return -1
            if haystack[ndx:ndx2] == needle:
                return ndx
            new_ndx = haystack[ndx+1::].find(needle[0])
            if new_ndx == -1:
                return -1
            ndx = ndx+1 + new_ndx
