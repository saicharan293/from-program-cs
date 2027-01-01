int[] nums = { 100, 4, 200, 1, 3, 2 };

HashSet<int> set = new HashSet<int>(nums);

int maxLength = 0;

foreach(int num in set)
{
    if (!set.Contains(num-1))
    {
        int current = num;
        int count = 1;

        while (set.Contains(current + 1))
        {
            current++;
            count++;
        }

        maxLength = Math.Max(maxLength, count);
    }
}

Console.WriteLine(maxLength);