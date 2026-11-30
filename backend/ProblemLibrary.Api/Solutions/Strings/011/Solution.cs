string word = "hello@world@programming";
char target = '@';

int count = 0;

foreach (char ch in word)
{
    if (ch == target)
    {
        count++;
    }
}

Console.WriteLine("Occurrences: " + count);