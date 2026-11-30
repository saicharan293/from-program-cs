
string word = "programming";

HashSet<char> seen = new HashSet<char>();
StringBuilder result = new StringBuilder();

foreach (char ch in word)
{
    if (seen.Add(ch))
    {
        result.Append(ch);
    }
}

Console.WriteLine(result);