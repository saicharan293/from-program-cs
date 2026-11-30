string word = "madam";

int left = 0;
int right = word.Length - 1;

bool isPalindrome = true;

while(left < right){
    if(word[left] != word[right]){
        isPalindrome = false;
        break;
    }

    left++;
    right--;
}

Console.WriteLine(isPalindrome ? "Palindrome" : "Not Palindrome");