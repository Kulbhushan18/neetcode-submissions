public class Solution {
    public bool hasDuplicate(int[] nums) {
        if(nums is null || nums.Length ==0)
        {return false;}

        HashSet<int> set = [];

        foreach (var num in nums)
        {
            if(!set.Add(num))
            { return true;}
        }
        return false;
    }
}