/*
    NUMBER: 198
    NAME: House Robber
    DESCRIPTION: 

    You are a professional robber planning to rob houses along a street. Each house has a certain amount of money stashed, the only constraint stopping you from robbing each of them is that adjacent houses have security systems connected and it will automatically contact the police if two adjacent houses were broken into on the same night.
    Given an integer array nums representing the amount of money of each house, return the maximum amount of money you can rob tonight without alerting the police.

    DATE: 10/25/2025
*/

int Rob(int[] nums)
{
    int[] dp = new int[nums.Length];

    for (int i = 0; i < nums.Length; i++)
    {
        if (i == 0)
            dp[i] = nums[i];
        else if (i == 1)
            dp[i] = Math.Max(nums[i], nums[i - 1]);
        else
            dp[i] = Math.Max(dp[i - 2] + nums[i], dp[i - 1]);
    }

    return dp[dp.Length - 1];
}