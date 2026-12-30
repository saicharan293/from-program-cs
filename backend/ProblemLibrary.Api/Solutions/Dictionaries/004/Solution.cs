
string[] strs = { "eat", "tea", "tan", "ate", "nat", "bat" };

Dictionary<string, List<string>> map = new Dictionary<string, List<string>>();

for(int i = 0; i < strs.Length; i++)
{
    char[] str = strs[i].ToCharArray();

    Array.Sort(str);

    string strSorted = new string(str);

    if (!map.ContainsKey(strSorted))
    {
        map[strSorted] = [strs[i]];
    }
    else
    {
        map[strSorted].Add(strs[i]);
    }
}

foreach(var item in map)
{
    Console.WriteLine($"{item.Key} : {string.Join(", ", item.Value)}");
}

