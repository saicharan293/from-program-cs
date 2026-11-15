string word = "swiss";

Dictionary<char, int> frequency = new Dictionary<char, int>();

foreach (char ch in word)
{
    if (frequency.ContainsKey(ch))
    {
        frequency[ch]++;
    }
    else
    {
        frequency[ch] = 1;
    }
}

char result = '\0';

foreach (char ch in word)
{
    if (frequency[ch] == 1)
    {
        result = ch;
        break;
    }
}

Console.WriteLine(result == '\0' ? "No non-repeating character" : result);