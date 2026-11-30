string sentence = "I love programming";

string[] words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);

Array.Reverse(words);

string reverse = string.Join(" ", words);

Console.WriteLine(reverse);