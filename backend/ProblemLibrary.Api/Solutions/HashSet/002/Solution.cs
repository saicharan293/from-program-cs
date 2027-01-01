int[] nums1 = {1, 2, 2, 3, 1};

int[] nums2 = {2, 2, 3};

HashSet<int> set1 = new HashSet<int>(nums1);

HashSet<int> result = new HashSet<int>();

foreach(int i in nums2)
{
    if(set1.Contains(i))
    {
        result.Add(i);
    }
}

Console.WriteLine($"{string.Join(", ", result)}");