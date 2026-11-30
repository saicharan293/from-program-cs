
string sentence = "I love learning programming";

string[] words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);

string longestWord = "";

foreach (string word in words)
{
    if (word.Length > longestWord.Length)
    {
        longestWord = word;
    }
}

Console.WriteLine(longestWord);
