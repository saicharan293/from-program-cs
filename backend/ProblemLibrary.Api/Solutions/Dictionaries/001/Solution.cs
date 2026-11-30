string word = "programming";

Dictionary<char, int> frequency = new Dictionary<char, int>();

foreach (char ch in word){
    if(!frequency.ContainsKey(ch)){
        frequency[ch]=1;
    }
    else{
        frequency[ch]++;
    }
}

foreach (var item in frequency){
    Console.WriteLine($"{item.Key} : {item.Value}")
}