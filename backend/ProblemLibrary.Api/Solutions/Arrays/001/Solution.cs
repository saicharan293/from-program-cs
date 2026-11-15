int[] numbers = { 2, 4, 2, 2, 3, 5, 3, 5 };

HashSet<int> seen = new HashSet<int>();
HashSet<int> printed = new HashSet<int>();

foreach(int num in numbers){
    if(!seen.Add(num)){
        if(printed.Add(num)){
            Console.WriteLine(num);
        }
    }
}