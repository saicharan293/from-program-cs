string word = "hello";

char[] characters = word.ToCharArray();

int left = 0;
int right = characters.Length - 1;

while(left < right){
    char temp = characters[left];
    characters[left] = characters[right];
    characters[right] = temp;
    left++;
    right--;
}

string reversed = new string(characters);

Console.WriteLine(reversed);