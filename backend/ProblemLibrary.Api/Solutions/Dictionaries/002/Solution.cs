int[] nums = { 3, 2, 4 };
int target = 6;

Dictionary<int, int> map = new Dictionary<int, int>();

for(int i = 0; i < nums.Length; i++)
{
    map[nums[i]] = i;
}

for(int i = 0; i < nums.Length; i++)
{
    int missing = target - nums[i];
    if(map.ContainsKey(missing) && map[missing] != i)
    {
        Console.WriteLine($"{i}, {map[missing]}");
        return;
    }
}