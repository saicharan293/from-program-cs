string[] words = { "flower", "flow", "flight" };

string prefix = words[0];

for (int i = 1; i < words.Length; i++)
{
    while (!words[i].StartsWith(prefix))
    {
        prefix = prefix.Substring(0, prefix.Length - 1);

        if (prefix.Length == 0)
            break;
    }
}

Console.WriteLine(prefix);