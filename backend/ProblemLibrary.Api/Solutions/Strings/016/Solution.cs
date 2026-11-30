
string sentence = "cat dog cat bird cat";
string target = "cat";

string[] words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);

int count = 0;

foreach (string word in words)
{
    if (word == target)
    {
        count++;
    }
}

Console.WriteLine(count);