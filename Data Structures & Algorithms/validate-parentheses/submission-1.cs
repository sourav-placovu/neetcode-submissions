public class Solution {
    public bool IsValid(string s) {
        Stack<char> stack = new();
        foreach(char ch in s){

            if(ch is '(' || ch is '{' || ch is '['){
                stack.Push(ch);
            }else {
                if(stack.Count == 0) return false;
                char pop = stack.Peek();
                if(ch is ')' && pop is not '(') return false;
                if(ch is '}' && pop is not '{') return false;
                if(ch is ']' && pop is not '[') return false;
                stack.Pop();
            }
        }
        if(stack.Count != 0) return false;
        
        return true;
    }
}
