int[] numbers = { 12, 35, 1, 10, 34, 35};

int largest = int.MinValue;
int secondLargest = int.MinValue;

foreach(int num in numbers)
{
    if(num > largest)
    {
        secondLargest = largest;
        largest = num;
    }
    else if(num > secondLargest && num != largest)
    {
        secondLargest = num;
    }
}

if (secondLargest == int.MinValue)
{
    Console.WriteLine("Second largest distinct element does not exist.");
}
else
{
    Console.WriteLine(secondLargest);
}
