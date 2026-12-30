
int[] nums = { 1, 2, 3, 1, 1 };
int k = 2;

Dictionary<int, int> map = new Dictionary<int, int>();

for(int i = 0; i < nums.Length; i++)
{
    if (map.ContainsKey(nums[i]))
    {
        if (i - map[nums[i]] <= k)
        {
            Console.WriteLine($"{map[nums[i]]}, {i}");
            return;
        }
        else
        {
            map[nums[i]] = i;
        }
    }
    else
    {
        map[nums[i]] = i;
    }
}