public class Solution {
    public int Search(int[] nums, int target) {
        int left = 0,
            right = nums.Length - 1,
            middle = (right + left) / 2;
        while(left <= right){
            if(nums[middle] == target) return middle;
            if(nums[middle] < target) {
                left = middle + 1;
                }
            else {
                right = middle - 1;
            }
            middle = (right + left) / 2;
        }
        return -1;
    }
}
