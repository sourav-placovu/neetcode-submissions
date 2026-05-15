public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        HashSet<int> hashSet = new();
        int[] result= new int[2];
        foreach(int num in nums){
            int diff = target-num;
            if(hashSet.Contains(diff)){
                int i = Array.IndexOf(nums, num);
                int j = Array.LastIndexOf(nums, diff);
                if(i>j){
                    result[0] = j;
                    result[1] = i;
                }else{
                    result[0] = i;
                    result[1] = j;
                }
            }
            else hashSet.Add(num);
        }
        return result;
    }
}
