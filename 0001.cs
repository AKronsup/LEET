/*
    NUMBER: 1
    NAME: Two Sum
    DESCRIPTION: 
    
    Given an array of integers nums and an integer target, return indices of the two numbers such that they add up to target.
    You may assume that each input would have exactly one solution, and you may not use the same element twice.
    You can return the answer in any order.
    
    DATE: 10/25/2025 
*/

int[] TwoSum(int[] nums, int target)
{
    Dictionary<int, int> diffDict = new Dictionary<int, int>();

    for (int i = 0; i < nums.Length; i++)
    {
        if(!diffDict.ContainsKey(target - nums[i]))
        {
            diffDict.Add(target - nums[i], i);
        }
    }

    for (int i = 0; i < nums.Length; i++)
    {
        int val;
        bool found = diffDict.TryGetValue(nums[i], out val);

        if (val == i)
            continue;

        if (found)
            return new int[] { i, val };
    }

    return new int[] { };
}
