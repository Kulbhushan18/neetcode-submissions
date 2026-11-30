public class Solution {
    public bool hasDuplicate(int[] nums) {
        
        HashSet<int> set = new(nums.Length);

        foreach (var num in nums)
        {
            if(!set.Add(num))
            { return true;}
        }
        return false;
    }
}