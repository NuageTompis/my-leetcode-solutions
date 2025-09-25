class Solution:
    def convert(self, s: str, numRows: int) -> str:
        if numRows == 1:
            return s
        l = len(s)
        interval = (numRows-1) << 1
        first_amt = 1 + (l-1) // (interval) # amount of elements in first line
        last_amt = 1 + (l-numRows) // (interval)
        ndc = [i * (numRows - 1) << 1 for i in range(first_amt)]
        res = ""
        for ndx in ndc:
            res += s[ndx]
        for k in range(1, numRows-1):
            if k >= l:
                break
            res += s[k]
            X = 0
            while True:
                X += interval
                ndx = X - k
                if ndx < l:
                    res += s[ndx]
                else:
                    break
                ndx = X + k
                if ndx < l:
                    res += s[ndx]
                else:
                    break
        ndx = numRows - 1
        while ndx < l:
            res += s[ndx]
            ndx += interval
        return res
