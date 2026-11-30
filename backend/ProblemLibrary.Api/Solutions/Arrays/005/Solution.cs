int[] numbers = { 2, 4, 2, 3, 4, 2};

Dictionary<int, int> frequency = new Dictionary<int, int>();

for(int i = 0; i < numbers.Length; i++){
    if(!frequency.ContainsKey(numbers[i])){
        frequency[numbers[i]] = 1;
    }
    else{
        frequency[numbers[i]]++;
    }
}

foreach(var item in frequency){
    Console.WriteLine($"{item.Key} appears {item.Value} times");
}