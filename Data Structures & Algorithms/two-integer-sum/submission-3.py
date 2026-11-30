class Solution:
    def twoSum(self, nums: List[int], target: int) -> List[int]:
         for n in nums:
            if nums.count(target - n) > 0:
                if n == target - n:
                    try:
                        return [nums.index(n), nums.index(n,nums.index(n)+1)]
                    except ValueError:
                        continue
                return [nums.index(n), nums.index(target-n)]