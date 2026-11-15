string word = "programming";
char target = 'g';

int index = -1;

for (int i = 0; i < word.Length; i++)
{
    if (word[i] == target)
    {
        index = i;
        break;
    }
}

Console.WriteLine(index);