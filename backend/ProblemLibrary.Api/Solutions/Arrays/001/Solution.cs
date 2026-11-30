int[] nums = {2, 4, 2, 2, 3, 5, 3, 5};

Hashset<int> seen = new Hashset<int>();
Hashset<int> duplicates = new Hashset<int>();

foreach(int num in nums){
    if(!seen.Add(num)){
        dup.Add(num);
    }
}

foreach(int num in duplicates){
    Console.WriteLine(num);
}