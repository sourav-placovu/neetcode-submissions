
public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> hashTable = new(); 
        foreach(int num in nums){
            if(hashTable.Contains(num)) return true;
            else hashTable.Add(num);
        }
        return false;
    }
}
