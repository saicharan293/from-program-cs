int[] numbers = { 1, 1, 2, 2, 3, 3, 4 };

List<int> uniqueNumbers = new List<int>();

foreach(int n in numbers){
    if(!uniqueNumbers.Contains(n)){
        uniqueNumbers.Add(n);
    }
}

Console.WriteLine(string.Join(", ", uniqueNumbers));