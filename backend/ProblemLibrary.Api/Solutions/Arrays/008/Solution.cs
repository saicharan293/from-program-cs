
int[] numbers = { 0, 1, 0, 3, 12 };

int position = 0;

for(int i = 0; i < numbers.Length; i++)
{
    if(numbers[i] != 0)
    {
        numbers[position] = numbers[i];
        position++;
    }
}

while(position < numbers.Length)
{
    numbers[position] = 0;
    position++;
}

Console.WriteLine(string.Join(", ", numbers));
