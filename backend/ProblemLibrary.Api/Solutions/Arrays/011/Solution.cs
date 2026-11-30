int[] numbers = {3, 0, 1};

int n = nums.Length;
int actualSum = nums.Sum();
int expectedSum = n*(n+1)/2;
int missingNumber = expectedSum - actualSum;

Console.WriteLine(missingNumber);