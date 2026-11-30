string word = "programming";

HashSet<char> seen = new HashSet<char>();

char result = '\0';

foreach (char ch in word)
{
    if (!seen.Add(ch))
    {
        result = ch;
        break;
    }
}

Console.WriteLine(result == '\0' ? "No repeating character" : result);