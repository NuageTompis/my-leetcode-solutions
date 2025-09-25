class Solution(object):
    def wordPattern(self, pattern, s):
        """
        :type pattern: str
        :type s: str
        :rtype: bool
        """
        ndx = 0
        forward = {}
        backward = {}
        new_pattern = ""
        for c in pattern:
            i = ndx
            while i < len(s) and s[i] != ' ':
                i+=1

            if c in forward:
                new_pattern += forward[c] + ' '
            else:
                word = s[ndx:i]
                if word in backward:
                    return False
                forward[c] = word
                backward[word] = c
                new_pattern += word + ' '
            ndx = i+1
        return s == new_pattern[:-1]
