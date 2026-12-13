public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length) return false;
        var dic1 = CreateDic(s);
        var dic2 = CreateDic(t);
        if (dic1.Keys.Count != dic2.Keys.Count) return false;
        foreach (var key in dic1.Keys){
            if (dic2.ContainsKey(key)){
                if (dic2[key] != dic1[key]) return false;
            }else{
                return false;
            }
        }
        return true;
    }
    public Dictionary<char,int> CreateDic(string s){
        var temp = new Dictionary<char,int>();
        foreach(char ch in s){
            if (temp.ContainsKey(ch)){
                temp[ch] +=1;
            }else{
                temp[ch] = 1;
            }
        }
        return temp;
    }
}
