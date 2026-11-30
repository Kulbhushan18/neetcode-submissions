public class Solution {
    public bool hasDuplicate(int[] nums) {
        if(nums is null || nums.Length == 0)
        { return false; }

        HashSet<int> set = new(nums);

        return set.Count != nums.Length;
    }
}