int[] numbers = { 2, 4, 2, 3, 4, 2 };

List<int> visisted = new List<int>();

for(int i = 0; i < numbers.Length; i++){
    if(visisted.Contains(numbers[i])) continue;

    int counter = 0;

    for(int j = 0; j < numbers.Length; j++){
        if(numbers[i] == numbers[j]){
            counter++;
        }
    }
    visisted.Add(numbers[i]);

    Console.WriteLine($"{numbers[i]} appears {counter} times");
}