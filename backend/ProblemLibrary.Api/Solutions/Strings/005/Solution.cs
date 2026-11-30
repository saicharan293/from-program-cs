int vowels = 0;
int consonants = 0;

string word = "programming";

foreach(char ch in word.ToLower()){
    if(char.IsLetter(ch)){
        if("aeiou".contains(ch)){
            vowels++;
        }
        else
        {
            consonants++;
        }
    }
}

Console.WriteLine("Vowels: " + vowels);
Console.WriteLine("Consonants: " + consonants);