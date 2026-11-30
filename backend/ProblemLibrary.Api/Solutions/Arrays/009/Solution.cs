
int[] numbers = { 1, 1, 2, 2, 3, 3, 4 };

int position  = 0;

for(int i = 1; i < numbers.Length; i++ ){
    if(numbers[i] == numbers[position]){
        position++;
        numbers[position] = numbers[i];
    }
}

Console.WriteLine("Unique elements:");

for (int i = 0; i < position; i++)
{
    Console.Write(numbers[i] + " ");
}