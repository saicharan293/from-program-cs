|id|title|category|serialNumber|pattern|difficulty|language|statement|code|explanation|timeComplexity|spaceComplexity|leetcodeUrl|practicedDate|solutionFilePath|
---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---
|6b008f37a90d49fad8494413|Print Duplicate Elements|Arrays|1|Hash counting (HashSet)|Easy|csharp|Given an integer array, print each distinct value that occurs more than once. Print each duplicated value only once, regardless of how many times it appears.|"int[] nums = { 2, 4, 2, 2, 3, 5, 3, 5 };

HashSet<int> seen = new HashSet<int>();
HashSet<int> duplicates = new HashSet<int>();

foreach (int num in nums)
{
    if (!seen.Add(num))
    {
        duplicates.Add(num);
    }
}

foreach (int num in duplicates)
{
    Console.WriteLine(num);
}"|The first HashSet stores values encountered so far. HashSet.Add returns false when a value is already present, identifying a repeated value. That value is added to a second HashSet, which ensures each duplicate is stored and printed only once. The final loop prints the duplicate values.|O(n) on average, where n is the number of array elements; HashSet operations are O(1) on average.|O(k), where k is the number of distinct values; the two sets together store at most O(k) values.||2026-11-21|Solutions\Arrays\001\Solution.cs|
|6b008f37a90d49fad8494414|Find Maximum Value in an Array|Arrays|2|Single-pass max tracking|Easy|csharp|Given a non-empty integer array, find and print its maximum value.|"int[] nums = { 1, 2, 3 };

int maxNo = nums[0];

for (int i = 1; i < nums.Length; i++)
{
    if (nums[i] > maxNo)
    {
        maxNo = nums[i];
    }
}

Console.WriteLine(maxNo);"|Initialize maxNo with the first element. Scan the remaining elements once; whenever the current value is greater than maxNo, update maxNo. After the loop, maxNo contains the largest array value.|O(n), because each array element is examined once.|O(1), because the algorithm uses only a fixed number of variables.||2026-11-21|Solutions\Arrays\002\Solution.cs|
|6b008f37a90d49fad8494415|Print Duplicate Elements in an Array|Arrays|3|Nested loops (O(n^2) duplicate search)|Easy|csharp|Given an integer array, print every distinct value that occurs more than once. Each duplicated value must be printed once.|int[] numbers = { 2, 4, 2, 2, 3, 5, 3, 5 };<br><br>for(int i = 0; i < numbers.Length; i++){<br>    bool alreadyPrinted = false;<br>    for(int k = 0; k < i; k++ ){<br>        if(numbers[k] == numbers[i]){<br>            alreadyPrinted = true;<br>            break;<br>        }<br>    }<br><br>    if(!alreadyPrinted){<br>        for(int j = i+1; j < numbers.Length; j++){<br>            if(numbers[i] == numbers[j]){<br>                Console.WriteLine(numbers[i]);<br>                break;<br>            }<br>        }<br>    }<br>}|For each index, the code first checks whether the same value appeared at an earlier index. If it did not, a second loop searches the remaining array. A later match causes the value to be printed once. The earlier-index check prevents printing the same duplicate again.|O(n^2), because nested scans may examine a quadratic number of element pairs.|O(1), because only loop variables and a Boolean flag are used.||2026-11-21|Solutions\Arrays\003\Solution.cs|
|6b008f37a90d49fad8494416|Count Occurrences of Elements in an Integer Array|Arrays|4|Nested loops (O(n^2) frequency)|Easy|csharp|Given an integer array, print the frequency of each distinct value.|"int[] numbers = { 2, 4, 2, 3, 4, 2 };<br><br>List<int> visited = new List<int>();<br><br>for(int i = 0; i < numbers.Length; i++){<br>    if(visited.Contains(numbers[i])) continue;<br><br>    int counter = 0;<br><br>    for(int j = 0; j < numbers.Length; j++){<br>        if(numbers[i] == numbers[j]){<br>            counter++;<br>        }<br>    }<br>    visited.Add(numbers[i]);<br><br>    Console.WriteLine($""{numbers[i]} appears {counter} times"");<br>}"|The visited list prevents a value from being counted more than once. For each value not already visited, an inner loop scans the full array and counts its occurrences. The value is then marked as visited and its count is printed.|O(n^2) in the worst case: the outer loop may call List.Contains and perform a full inner scan for each distinct value.|O(k), where k is the number of distinct values stored in the visited list; this is O(n) in the worst case.||2026-11-21|Solutions\Arrays\004\Solution.cs|
|6b008f37a90d49fad8494417|Calculate Frequency of Elements in an Array|Arrays|5|Hash counting (Dictionary)|Easy|csharp|Given an integer array, count and print the frequency of every distinct value.|"int[] numbers = { 2, 4, 2, 3, 4, 2};<br><br>Dictionary<int, int> frequency = new Dictionary<int, int>();<br><br>for(int i = 0; i < numbers.Length; i++){<br>    if(!frequency.ContainsKey(numbers[i])){<br>        frequency[numbers[i]] = 1;<br>    }<br>    else{<br>        frequency[numbers[i]]++;<br>    }<br>}<br><br>foreach(var item in frequency){<br>    Console.WriteLine($""{item.Key} appears {item.Value} times"");<br>}"|The dictionary stores each distinct integer as a key and its occurrence count as the value. Each array element either creates a new entry with count one or increments an existing count. The final loop prints all key-value pairs.|O(n) on average, where n is the array length.|O(k), where k is the number of distinct values stored in the dictionary.||2026-11-21|Solutions\Arrays\005\Solution.cs|
|6b008f37a90d49fad8494418|Find First Unique Integer|Arrays|6|Hash counting + second pass|Easy|csharp|Given an integer array, print the first element, in original array order, whose frequency is exactly one. If no such element exists, report that no unique element was found.|"int[] numbers = { 2, 4, 2, 3, 4, 2 };

Dictionary<int, int> frequency = new Dictionary<int, int>();

foreach (int num in numbers)
{
    if (!frequency.ContainsKey(num))
    {
        frequency[num] = 1;
    }
    else
    {
        frequency[num]++;
    }
}

foreach (int num in numbers)
{
    if (frequency[num] == 1)
    {
        Console.WriteLine(num);
        break;
    }
}"|The first pass builds a frequency dictionary for all values. The second pass follows the original array order and checks each value's frequency. The first value with a frequency of one is printed, and the loop stops. If no value has frequency one, nothing is printed by this snippet.|O(n) on average: one pass builds the frequency map and a second pass searches the array.|O(k), where k is the number of distinct integers stored in the dictionary.||2026-11-30|Solutions\Arrays\006\Solution.cs|
|6b008f37a90d49fad8494419|Find the Second Largest Distinct Element in an Array|Arrays|7|Single-pass top-two tracking|Medium|csharp|Given an integer array, find and print the second-largest distinct value. If fewer than two distinct values exist, report that no second-largest value exists.|"int[] numbers = { 12, 35, 1, 10, 34, 35 };

int largest = int.MinValue;
int secondLargest = int.MinValue;
bool hasSecondLargest = false;

foreach (int num in numbers)
{
    if (num > largest)
    {
        if (largest != int.MinValue || hasSecondLargest)
        {
            secondLargest = largest;
            hasSecondLargest = true;
        }

        largest = num;
    }
    else if (num < largest && (!hasSecondLargest || num > secondLargest))
    {
        secondLargest = num;
        hasSecondLargest = true;
    }
}

Console.WriteLine(hasSecondLargest
    ? secondLargest.ToString()
    : ""Second largest distinct element does not exist."");"|The algorithm tracks the largest and second-largest distinct values in one pass. A new maximum moves the previous maximum into second place. Otherwise, a value strictly below the maximum can update the second-largest value. A separate Boolean flag indicates whether a second distinct value was found.|O(n), because the array is traversed once.|O(1), because only a fixed number of variables are used.||2026-11-21|Solutions\Arrays\007\Solution.cs|
|6b008f38a90d49fad849441a|Move Zeroes|Arrays|8|Write pointer (in-place compaction)|Easy|csharp|Given an integer array, move all zero values to the end while preserving the relative order of non-zero values. Modify the array in-place.|"<br>int[] numbers = { 0, 1, 0, 3, 12 };<br><br>int position = 0;<br><br>for(int i = 0; i < numbers.Length; i++)<br>{<br>    if(numbers[i] != 0)<br>    {<br>        numbers[position] = numbers[i];<br>        position++;<br>    }<br>}<br><br>while(position < numbers.Length)<br>{<br>    numbers[position] = 0;<br>    position++;<br>}<br><br>Console.WriteLine(string.Join("", "", numbers));<br>"|The first pass copies each non-zero value to the next available position at the front of the same array. The second loop fills every remaining position with zero. The relative order of non-zero values is preserved.|O(n), because the array is traversed in two linear passes.|O(1), because the operation modifies the input array and uses only a position variable.||2026-11-21|Solutions\Arrays\008\Solution.cs|
|6b008f38a90d49fad849441b|In-place Array Compression|Arrays|9|Write pointer on sorted input|Easy|csharp|Given a sorted integer array, remove duplicates in-place so that each distinct value appears once in the beginning of the array. Print the number of unique values and the compacted portion of the array.|"int[] numbers = { 1, 1, 2, 2, 3, 3, 4 };

int position = 0;

for (int i = 1; i < numbers.Length; i++)
{
    if (numbers[i] != numbers[position])
    {
        position++;
        numbers[position] = numbers[i];
    }
}

int uniqueCount = position + 1;

Console.WriteLine($""Unique count: {uniqueCount}"");
Console.WriteLine(""Unique elements:"");

for (int i = 0; i < uniqueCount; i++)
{
    Console.Write(numbers[i] + "" "");
}"|The position pointer marks the last index containing a unique value. Since the input is sorted, a value different from numbers[position] is a new unique value. The algorithm advances position and copies that value into the next available slot. The unique portion is numbers[0..position], and its length is position + 1. The remaining array elements are unspecified.|O(n), because the array is scanned once.|O(1), because the compaction is performed in the original array using a fixed number of variables.||2026-11-21|Solutions\Arrays\009\Solution.cs|
|6b008f38a90d49fad849441c|Remove Duplicates from an Integer Array|Arrays|10|HashSet + List (duplicate removal)|Easy|csharp|Given an integer array, create a new list containing each distinct value once, preserving the order of its first appearance.|"int[] numbers = { 1, 1, 2, 2, 3, 3, 4 };<br><br>List<int> uniqueNumbers = new List<int>();<br><br>foreach(int n in numbers){<br>    if(!uniqueNumbers.Contains(n)){<br>        uniqueNumbers.Add(n);<br>    }<br>}<br><br>Console.WriteLine(string.Join("", "", uniqueNumbers));"|The code scans the input array and checks whether each value is already in the result list. A value is appended only when it is not present. The resulting list therefore preserves first-occurrence order.|O(nk) in the worst case, where n is the input length and k is the number of unique values; List.Contains is linear. This is O(n^2) when k can be n.|O(k), where k is the number of unique values stored in the result list.||2026-11-21|Solutions\Arrays\010\Solution.cs|
|6b008f38a90d49fad849441d|Find the Missing Number in a Sequence|Arrays|11|Running sum (missing number)|Easy|csharp|Given an array containing n distinct values from the range 0 through n, find the one missing value.|"int[] numbers = { 3, 0, 1 };

int n = numbers.Length;
int actualSum = numbers.Sum();
int expectedSum = n * (n + 1) / 2;
int missingNumber = expectedSum - actualSum;

Console.WriteLine(missingNumber);"|For a complete range from 0 through n, the expected sum is n * (n + 1) / 2. The code subtracts the sum of the supplied array from that expected sum. The difference is the missing value. This assumes the input satisfies the stated constraints.|O(n), because Sum() visits every array element once.|O(1) auxiliary space, because only scalar variables are used.||2026-11-21|Solutions\Arrays\011\Solution.cs|
|6b008f38a90d49fad849441e|Reverse Array In-Place|Arrays|12|Two pointers (swap from ends)|Easy|csharp|Given an integer array, reverse its elements in-place.|"int[] numbers = { 1, 2, 3, 4, 5 };<br><br>int left = 0; <br>int right = numbers.Length-1;<br><br>while(left < right){<br>    int temp = numbers[left];<br>    numbers[left] = numbers[right];<br>    numbers[right] = temp;<br>    left++;<br>    right--;<br>}<br><br>Console.WriteLine(string.Join("", "", numbers));"|Two pointers start at opposite ends of the array. While they have not met, the values at their positions are swapped using a temporary variable. The pointers then move inward until the array is reversed.|O(n), because approximately half of the array's elements are visited in swaps.|O(1), because the reversal uses a fixed number of variables and modifies the array directly.||2026-11-21|Solutions\Arrays\012\Solution.cs|
|6b008f38a90d49fad849441f|Character Frequency Count|Dictionaries|1|Hash counting (Dictionary)|Easy|csharp|Given a string, count how many times each distinct character occurs and print each character with its frequency.|"string word = ""programming"";

Dictionary<char, int> frequency = new Dictionary<char, int>();

foreach (char ch in word)
{
    if (!frequency.ContainsKey(ch))
    {
        frequency[ch] = 1;
    }
    else
    {
        frequency[ch]++;
    }
}

foreach (var item in frequency)
{
    Console.WriteLine($""{item.Key} : {item.Value}"");
}"|A dictionary maps each character to its count. While scanning the string, a character is added with count one the first time it appears; later occurrences increment its count. A final loop prints the dictionary entries.|O(n) on average, where n is the string length; dictionary lookups and updates are O(1) on average.|O(k), where k is the number of distinct characters stored in the dictionary.||2026-11-21|Solutions\Dictionaries\001\Solution.cs|
|6b008f38a90d49fad8494420|Reverse a String in Place|Strings|1|Two pointers on char array|Easy|csharp|Given a string, reverse its characters and print the reversed result.|"string word = ""hello"";<br><br>char[] characters = word.ToCharArray();<br><br>int left = 0;<br>int right = characters.Length - 1;<br><br>while(left < right){<br>    char temp = characters[left];<br>    characters[left] = characters[right];<br>    characters[right] = temp;<br>    left++;<br>    right--;<br>}<br><br>string reversed = new string(characters);<br><br>Console.WriteLine(reversed);"|The string is converted to a character array because strings are immutable in C#. Two pointers swap characters from opposite ends and move toward the center. The resulting character array is converted back into a string.|O(n), where n is the string length.|O(n), for the character array and the resulting string.||2026-11-21|Solutions\Strings\001\Solution.cs|
|6b008f38a90d49fad8494421|String In-Place Reversal|Strings|2|Two pointers on StringBuilder|Easy|csharp|Given a string, reverse its characters using a mutable StringBuilder and print the result.|"using System.Text;<br><br>string word = ""hello"";<br><br>StringBuilder reversed = new StringBuilder(word);<br><br>int left = 0;<br>int right = word.Length - 1;<br><br>while(left < right){<br>    char temp = reversed[left];<br>    reversed[left] = reversed[right];<br>    reversed[right] = temp;<br>    left++;<br>    right--;<br>}<br><br>Console.WriteLine(reversed);"|A StringBuilder is initialized with the input text. Two pointers swap characters from the beginning and end, moving inward until they meet. The StringBuilder then contains the reversed sequence.|O(n), because each character participates in at most one swap.|O(n), for the StringBuilder's character storage.||2026-11-21|Solutions\Strings\002\Solution.cs|
|6b008f38a90d49fad8494422|Palindrome Checker|Strings|3|Two pointers (palindrome check)|Easy|csharp|Given a string, determine whether it reads the same forward and backward.|"string word = ""madam"";<br><br>int left = 0;<br>int right = word.Length - 1;<br><br>bool isPalindrome = true;<br><br>while(left < right){<br>    if(word[left] != word[right]){<br>        isPalindrome = false;<br>        break;<br>    }<br><br>    left++;<br>    right--;<br>}<br><br>Console.WriteLine(isPalindrome ? ""Palindrome"" : ""Not Palindrome"");"|Two pointers compare characters from opposite ends. If a pair differs, the flag is set to false and the loop stops. If all compared pairs match, the string is a palindrome.|O(n) in the worst case, where n is the string length.|O(1), because only two indices, a flag, and a temporary loop-independent state are used.||2026-11-21|Solutions\Strings\003\Solution.cs|
|6b008f38a90d49fad8494423|Find First Non-Repeating Character|Strings|4|Hash counting + second pass|Easy|csharp|Given a string, find the first character in its original order that occurs exactly once. If none exists, print a message.|"string word = ""swiss"";<br><br>Dictionary<char, int> frequency = new Dictionary<char, int>();<br><br>foreach (char ch in word)<br>{<br>    if (frequency.ContainsKey(ch))<br>    {<br>        frequency[ch]++;<br>    }<br>    else<br>    {<br>        frequency[ch] = 1;<br>    }<br>}<br><br>char result = '\0';<br><br>foreach (char ch in word)<br>{<br>    if (frequency[ch] == 1)<br>    {<br>        result = ch;<br>        break;<br>    }<br>}<br><br>Console.WriteLine(result == '\0' ? ""No non-repeating character"" : result);"|The first pass builds a dictionary of character frequencies. The second pass checks characters in their original order and selects the first whose count is one. If no such character exists, the result remains the null character indicator.|O(n) on average, because the string is traversed twice and dictionary operations are O(1) on average.|O(k), where k is the number of distinct characters stored in the dictionary.||2026-11-21|Solutions\Strings\004\Solution.cs|
|6b008f38a90d49fad8494424|Vowel and Consonant Counter|Strings|5|Character classification|Easy|csharp|Given a string, count its vowels and consonants without considering letter case. Ignore digits, spaces, punctuation, and other non-letter characters.|"int vowels = 0;
int consonants = 0;

string word = ""programming"";

foreach (char ch in word)
{
    char lower = char.ToLowerInvariant(ch);

    if (char.IsLetter(lower))
    {
        if (""aeiou"".Contains(lower))
        {
            vowels++;
        }
        else
        {
            consonants++;
        }
    }
}

Console.WriteLine(""Vowels: "" + vowels);
Console.WriteLine(""Consonants: "" + consonants);"|The loop examines each character and converts it to lowercase for a case-insensitive check. Non-letter characters are ignored. Letters found in the vowel set are counted as vowels; all other letters are counted as consonants.|O(n), where n is the number of characters in the string.|O(1) auxiliary space; the algorithm uses two counters and a character variable.||2026-11-21|Solutions\Strings\005\Solution.cs|
|6b008f38a90d49fad8494425|Reverse Words in a String|Strings|6|Split / reverse / join (library APIs)|Easy|csharp|Given a sentence, reverse the order of its words while keeping the characters within each word unchanged.|"string sentence = ""I love programming"";<br><br>string[] words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);<br><br>Array.Reverse(words);<br><br>string reverse = string.Join("" "", words);<br><br>Console.WriteLine(reverse);"|Split creates an array of words and ignores empty entries. Array.Reverse reverses the word order in-place, and string.Join combines the words with single spaces.|O(n), where n is the sentence length, including splitting, reversing, and joining.|O(n), for the array of words and the resulting string.||2026-11-21|Solutions\Strings\006\Solution.cs|
|6b008f39a90d49fad8494426|Anagram Check|Strings|7|Hash counting (anagram frequency map)|Easy|csharp|Given two strings, determine whether they contain the same characters with the same frequencies.|"string s = ""listen"";<br>string t = ""silent"";<br><br>if (s.Length != t.Length)<br>{<br>    Console.WriteLine(""Not Anagram"");<br>    return;<br>}<br><br>Dictionary<char, int> frequency = new Dictionary<char, int>();<br><br>foreach (char ch in s)<br>{<br>    if (frequency.ContainsKey(ch))<br>    {<br>        frequency[ch]++;<br>    }<br>    else<br>    {<br>        frequency[ch] = 1;<br>    }<br>}<br><br>foreach (char ch in t)<br>{<br>    if (!frequency.ContainsKey(ch))<br>    {<br>        Console.WriteLine(""Not Anagram"");<br>        return;<br>    }<br><br>    frequency[ch]--;<br><br>    if (frequency[ch] < 0)<br>    {<br>        Console.WriteLine(""Not Anagram"");<br>        return;<br>    }<br>}<br><br>Console.WriteLine(""Anagram"");"|The code first rejects strings of different lengths. It counts characters in the first string, then scans the second string, decrementing the corresponding counts. A missing character or a negative count means the strings are not anagrams. If the scan completes, they are anagrams.|O(n + m) on average, where n and m are the two string lengths.|O(k), where k is the number of distinct characters stored in the frequency dictionary.||2026-11-21|Solutions\Strings\007\Solution.cs|
|6b008f39a90d49fad8494427|Remove Duplicate Characters|Strings|8|HashSet + StringBuilder (order preserved)|Easy|csharp|Given a string, remove repeated characters while preserving the first occurrence and original order of every character.|"<br>string word = ""programming"";<br><br>HashSet<char> seen = new HashSet<char>();<br>StringBuilder result = new StringBuilder();<br><br>foreach (char ch in word)<br>{<br>    if (seen.Add(ch))<br>    {<br>        result.Append(ch);<br>    }<br>}<br><br>Console.WriteLine(result);"|A HashSet tracks characters already encountered. When a character is newly added to the set, it is appended to the StringBuilder. Repeated characters are skipped.|O(n) on average, where n is the string length.|O(k), where k is the number of distinct characters stored in the set and result.||2026-11-21|Solutions\Strings\008\Solution.cs|
|6b008f39a90d49fad8494428|Find First Recurring Character|Strings|9|HashSet first repeat|Easy|csharp|Given a string, find the first character that repeats while scanning from left to right. If no character repeats, print a no-repeat message.|"string word = ""programming"";<br><br>HashSet<char> seen = new HashSet<char>();<br><br>char result = '\0';<br><br>foreach (char ch in word)<br>{<br>    if (!seen.Add(ch))<br>    {<br>        result = ch;<br>        break;<br>    }<br>}<br><br>Console.WriteLine(result == '\0' ? ""No repeating character"" : result);"|The HashSet stores characters already visited. If Add returns false, the current character has appeared before; it is stored as the result and the loop stops. If no repeat is found, the result remains '\0'.|O(n) on average, where n is the string length.|O(k), where k is the number of distinct characters encountered before the scan ends.||2026-11-21|Solutions\Strings\009\Solution.cs|
|6b008f39a90d49fad8494429|Find Longest Word in a Sentence|Strings|10|Split + linear scan|Easy|csharp|Given a sentence, find and print the longest word, using spaces to separate words.|"<br>string sentence = ""I love learning programming"";<br><br>string[] words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);<br><br>string longestWord = """";<br><br>foreach (string word in words)<br>{<br>    if (word.Length > longestWord.Length)<br>    {<br>        longestWord = word;<br>    }<br>}<br><br>Console.WriteLine(longestWord);<br>"|The sentence is split into words while empty entries are removed. The loop compares each word's length with the current longest word and updates the result when a longer word is found.|O(n), where n is the sentence length.|O(n), because Split creates an array of words.||2026-11-21|Solutions\Strings\010\Solution.cs|
|6b008f39a90d49fad849442a|Validate String Contains Only Digits|Strings|11|Early-exit flag scan|Easy|csharp|Given a string, determine whether every character is a digit. Return or print true only when all characters are digits.|"string input = ""12345"";

bool containsOnlyDigits = true;

foreach (char ch in input)
{
    if (!char.IsDigit(ch))
    {
        containsOnlyDigits = false;
        break;
    }
}

Console.WriteLine(containsOnlyDigits);"|The flag starts as true. The loop checks each character with char.IsDigit. If a non-digit is found, the flag becomes false and the loop stops early. Otherwise, the flag remains true. With this implementation, an empty string also produces true because no non-digit character is encountered.|O(n) in the worst case, where n is the string length; the loop may stop earlier when a non-digit is found.|O(1), because only a Boolean flag and the loop variable are used.||2026-11-30|Solutions\Strings\011\Solution.cs|
|6b008f39a90d49fad849442b|Count Occurrences of a Character in a String|Strings|12|Linear scan (target count)|Easy|csharp|Given a string and a target character, count and print the number of times that character occurs in the string.|"string word = ""programming"";
char target = 'm';

int count = 0;

foreach (char ch in word)
{
    if (ch == target)
    {
        count++;
    }
}

Console.WriteLine(count);"|The counter starts at zero. The foreach loop checks every character and increments the counter whenever the current character matches the target. After the loop, the counter contains the total number of matches.|O(n), because every character in the string is examined once.|O(1), because the algorithm uses a fixed amount of additional space.||2026-11-22|Solutions\Strings\012\Solution.cs|
|6b008f39a90d49fad849442c|Character Replacement in a String|Strings|13|String.Replace (library API)|Easy|csharp|Given a string, replace every occurrence of one specified character with another character and print the new string.|"<br>string word = ""programming"";<br><br>char oldChar = 'm';<br>char newChar = 'x';<br><br>string result = word.Replace(oldChar, newChar);<br><br>Console.WriteLine(result);"|String.Replace(char, char) creates a new string in which every occurrence of oldChar is replaced by newChar. The original string remains unchanged because C# strings are immutable.|O(n), where n is the input string length.|O(n), for the newly created result string.||2026-11-22|Solutions\Strings\013\Solution.cs|
|6b008f39a90d49fad849442d|Find First Index of a Character|Strings|14|Linear search with early exit|Easy|csharp|Given a string and a target character, find the zero-based index of its first occurrence. Print -1 if the character is absent.|"string word = ""programming"";<br>char target = 'g';<br><br>int index = -1;<br><br>for (int i = 0; i < word.Length; i++)<br>{<br>    if (word[i] == target)<br>    {<br>        index = i;<br>        break;<br>    }<br>}<br><br>Console.WriteLine(index);"|The index starts at -1. The loop scans from left to right; when the target is found, its index is stored and the loop stops. If no match occurs, the initial -1 is printed.|O(n) in the worst case, where n is the string length.|O(1), because only an index variable is added.||2026-11-22|Solutions\Strings\014\Solution.cs|
|6b008f39a90d49fad849442e|Remove Occurrences of a Character|Strings|15|StringBuilder filter (linear)|Easy|csharp|Given a string and a target character, remove every occurrence of that character and print the remaining string.|"string word = ""programming"";<br>char target = 'm';<br><br>StringBuilder result = new StringBuilder();<br><br>foreach (char ch in word)<br>{<br>    if (ch != target)<br>    {<br>        result.Append(ch);<br>    }<br>}<br><br>Console.WriteLine(result);"|The StringBuilder collects only characters that do not match the target. After the scan, printing the builder outputs the filtered string.|O(n), because every character is examined once.|O(n), for the StringBuilder holding the resulting characters.||2026-11-30|Solutions\Strings\015\Solution.cs|
|6b008f39a90d49fad849442f|Word Frequency Counter|Strings|16|Split + exact match count|Easy|csharp|Given a sentence and a target word, count exact, case-sensitive matches among the space-separated words.|"<br>string sentence = ""cat dog cat bird cat"";<br>string target = ""cat"";<br><br>string[] words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);<br><br>int count = 0;<br><br>foreach (string word in words)<br>{<br>    if (word == target)<br>    {<br>        count++;<br>    }<br>}<br><br>Console.WriteLine(count);"|The sentence is split on spaces with empty entries removed. The code compares each resulting word with the target using case-sensitive string equality and increments the count for each match.|O(n), where n is the sentence length; splitting and scanning are both linear overall.|O(n), because Split creates an array containing the words.||2026-11-30|Solutions\Strings\016\Solution.cs|
|6b008f39a90d49fad8494430|Longest Common Prefix|Strings|17|Vertical scan + prefix shrinking|Easy|csharp|Given an array of strings, find the longest prefix shared by every string. If the array is empty or no non-empty prefix is shared, output an empty string.|"string[] words = { ""flower"", ""flow"", ""flight"" };

if (words.Length == 0)
{
    Console.WriteLine("""");
}
else
{
    string prefix = words[0];

    for (int i = 1; i < words.Length && prefix.Length > 0; i++)
    {
        while (!words[i].StartsWith(prefix, StringComparison.Ordinal))
        {
            prefix = prefix.Substring(0, prefix.Length - 1);
        }
    }

    Console.WriteLine(prefix);
}"|The first string is used as the initial candidate prefix. Each subsequent string is checked against that candidate. If it does not start with the candidate, the candidate is shortened by one character until it matches or becomes empty. The remaining candidate is the longest common prefix. This version assumes array elements are non-null.|O(S) for this input strategy in typical analysis, where S is the total number of characters across all strings; repeated prefix comparisons and substring creation can add overhead, so a strict worst-case bound can be higher.|O(L) for the current prefix string allocations in the worst case, where L is the length of the initial string.||2026-11-30|Solutions\Strings\017\Solution.cs|
