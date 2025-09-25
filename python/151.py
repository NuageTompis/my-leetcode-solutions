class Solution:
    def reverseWords(self, s: str) -> str:
        words = []
        curr = ""
        for c in s:
            if c == ' ' :
                if curr != "":
                    words.append(curr)
                    curr = ""
            else:
                curr += c
        if curr != "":
            words.append(curr)
        words.reverse()
        res = ""
        for w in words:
            res += w + " "
        res = res[:-1]
        return res
