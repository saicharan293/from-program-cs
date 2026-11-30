int[] numbers = { 2, 4, 2, 2, 3, 5, 3, 5 };

for(int i = 0; i < numbers.Length; i++){
    bool alreadyPrinted = false;
    for(int k = 0; k < i; k++ ){
        if(numbers[k] == numbers[i]){
            alreadyPrinted = true;
            break;
        }
    }

    if(!alreadyPrinted){
        for(int j = i+1; j < numbers.Length; j++){
            if(numbers[i] == numbers[j]){
                Console.WriteLine(numbers[i]);
                break;
            }
        }
    }
}