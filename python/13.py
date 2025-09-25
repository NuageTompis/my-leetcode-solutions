class Solution(object):
    def romanToInt(self, s):
        """
        :type s: str
        :rtype: int
        """
        x = 0
        i = 0
        while i < len(s):
            match s[i] :
                # 3 possib
                case 'I':
                    if i < len(s)-1:
                        if s[i+1] == 'V':
                            x += 4
                            i += 2
                            continue
                        elif s[i+1] == 'X':
                            x += 9
                            i += 2
                            continue
                    x += 1
                case 'X':
                    if i < len(s)-1:
                        if s[i+1] == 'L':
                            x += 40
                            i += 2
                            continue
                        elif s[i+1] == 'C':
                            x += 90
                            i += 2
                            continue
                    x += 10
                case 'C':
                    if i < len(s)-1:
                        if s[i+1] == 'D':
                            x += 400
                            i += 2
                            continue
                        elif s[i+1] == 'M':
                            x += 900
                            i += 2
                            continue
                    x += 100
                # 1 possib
                case 'L':
                    x += 50
                case 'V':
                    x += 5
                case 'D':
                    x += 500
                case 'M':
                    x += 1000
            i += 1
        return x
