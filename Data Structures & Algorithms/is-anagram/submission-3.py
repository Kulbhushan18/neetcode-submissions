class Solution:
    def isAnagram(self, s: str, t: str) -> bool:
        if len(s) == len(t):
            for c in t:
                if c not in s:
                    return False
                else:
                    s = s.replace(c, "", 1)
            return True
        return False