def digitToRoman(d, k):
    match d:
        case 0:
            return ""
        case 1|2|3:
            return one(k) * d
        case 4:
            return one(k) + five(k)
        case 5:
            return five(k)
        case 6|7|8:
            return five(k) + (d-5) * one(k)
        case 9:
            return one(k) + ten(k)
    
def one(k):
    match k:
        case 3:
            return "I"
        case 2:
            return "X"
        case 1:
            return "C"
        case 0:
            return "M"

def five(k):
    match k:
        case 3:
            return "V"
        case 2:
            return "L"
        case 1:
            return "D"
        
def ten(k):
    match k:
        case 3:
            return "X"
        case 2:
            return "C"
        case 1:
            return "M"

class Solution:
    def intToRoman(self, num: int) -> str:
        k = 0 ## thousand then hundred etc
        digits = [0 for _ in range(4)]
        while num > 0:
            d = num % 10
            digits[k] = d
            k += 1
            num //= 10
        digits.reverse()
        
        res = ""
        for i in range(4):
            res += digitToRoman(digits[i], i)
        
        return res
