public class Solution {
    public bool IsPalindrome(string s) {
        string lowerStr = s.ToLower().Replace(" ","");
        string pattern = "[^a-zA-Z0-9]";
        string input = Regex.Replace(lowerStr, pattern, "");
        var length = input.Length;
        for(int i = 0; i < length/2; i++){
            if(input[i] != input[length - 1 - i]) return false;
        }
        return true;
    }
}
