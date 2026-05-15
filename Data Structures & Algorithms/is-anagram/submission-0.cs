public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length) return false;
        List<char> list = new();
        foreach(char ch in s){
            list.Add(ch); 
        }
        foreach(char ch in t){
            if(!list.Remove(ch)) return false ;
        }
        return true;
    }
}
