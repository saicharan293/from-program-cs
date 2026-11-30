using System.Text;

string word = "hello";

StringBuilder reversed = new StringBuilder(word);

int left = 0;
int right = word.Length - 1;

while(left < right){
    char temp = reversed[left];
    reversed[left] = reversed[right];
    reversed[right] = temp;
    left++;
    right--;
}

Console.WriteLine(reversed);