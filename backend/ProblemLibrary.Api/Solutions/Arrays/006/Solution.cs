int[] numbers ={ 2, 4, 2, 3, 4, 2}

Dictionary<int, int> frequency = new Dictionary<int, int>();

foreach(int num in numbers){
    if(!frequency.ContainsKey(num)){
        frequency[num] = 1;
    }
    else{
        frequency[num]++;
    }
}

foreach(in num in numbers){
    if(frequency[num]== 1){
        Console.WriteLine(num);
        break;
    }
}