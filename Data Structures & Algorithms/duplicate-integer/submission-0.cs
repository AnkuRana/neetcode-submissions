public class Solution {
    public bool hasDuplicate(int[] nums) {
        var numbers = new Dictionary<int, int>();
        foreach (var num in nums){
            if(numbers.ContainsKey(num)){
                return true;
            }else{
                numbers[num] = 0;
            }
        }
        return false;
    }
}