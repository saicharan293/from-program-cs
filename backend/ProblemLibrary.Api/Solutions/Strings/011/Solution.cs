string word = "123456";

bool isDigit = true;

foreach (char ch in word)
{
    if (!char.IsDigit(ch))
    {
        isDigit = false;
        break;
    }
}

Console.WriteLine(isDigit ? "Only digits" : "Contains non-digit characters");