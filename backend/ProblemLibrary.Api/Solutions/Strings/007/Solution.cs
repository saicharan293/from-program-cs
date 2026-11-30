string s = "listen";
string t = "silent";

if (s.Length != t.Length)
{
    Console.WriteLine("Not Anagram");
    return;
}

Dictionary<char, int> frequency = new Dictionary<char, int>();

foreach (char ch in s)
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

foreach (char ch in t)
{
    if (!frequency.ContainsKey(ch))
    {
        Console.WriteLine("Not Anagram");
        return;
    }

    frequency[ch]--;

    if (frequency[ch] < 0)
    {
        Console.WriteLine("Not Anagram");
        return;
    }
}

Console.WriteLine("Anagram");