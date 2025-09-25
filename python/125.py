class Solution(object):
    def isPalindrome(self, s):
        """
        :type s: str
        :rtype: bool
        """
        s = ''.join(e for e in s if e.isalnum()).lower()
        l = len(s)
        for i in range(l>>1):
            if s[i] != s[l-1-i]:
                return False
        return True
