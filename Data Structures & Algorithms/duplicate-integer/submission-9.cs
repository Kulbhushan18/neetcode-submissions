public class Solution {
    public bool hasDuplicate(int[] nums) {
        
        HashSet<int> set = [.. nums];
        return set.Count != nums.Length;
    }
}