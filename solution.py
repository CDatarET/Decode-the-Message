class Solution:
    def decodeMessage(self, key, message):
        d = {}
        alp = "a"
        for c in key:
            if c == " " or c in d:
                continue
            
            d[c] = alp
            alp = chr(ord(alp) + 1)

        s = []
        for i in range(len(message)):
            if message[i] == " ":
                s.append(" ")
                continue
            
            s.append(d[message[i]])
        
        return("".join(s))
