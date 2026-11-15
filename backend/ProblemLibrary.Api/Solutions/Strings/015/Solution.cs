string word = "programming";
char target = 'm';

StringBuilder result = new StringBuilder();

foreach (char ch in word)
{
    if (ch != target)
    {
        result.Append(ch);
    }
}

Console.WriteLine(result);