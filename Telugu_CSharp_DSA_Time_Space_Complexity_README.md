# C# DSA -- Time & Space Complexity Notes

> Stage-wise revision notes based on the concepts practiced so far.\
> Language: Telugu-English (Roman Telugu) + C# examples.

------------------------------------------------------------------------

## Stage 1 -- Big O Basics

### Time Complexity ante enti?

Input size `n` perigina koddi, code execute cheyyadaniki enni operations
avuthayo growth ni Time Complexity antaru.

### Space Complexity ante enti?

Program input kakunda extra ga entha memory use chesthundo Auxiliary
Space antaru.

### Big O lo gurthupettukovalsina rules

-   Constants ni ignore chestham: `O(5n)` → `O(n)`.
-   Lower-order terms ni ignore chestham: `O(n² + n)` → `O(n²)`.
-   Separate loops: complexities add avuthayi.
-   Nested loops: iterations multiply avuthayi (simple independent loops
    ayithe).
-   Time and Space Complexity separate ga calculate cheyyali.

### Common Big O order

  Complexity     Meaning / Example
  -------------- -------------------------------------------------
  `O(1)`         Constant work
  `O(log n)`     Input prathi step lo divide avuthundi
  `O(n)`         Input size ki proportional
  `O(n log n)`   Linear work × logarithmic work
  `O(n²)`        Two linear nested loops
  `O(2ⁿ)`        Recursive calls prathi level lo double avuthayi

------------------------------------------------------------------------

## Stage 2 -- Single and Separate Loops

### Example 1: One loop

``` csharp
foreach (int number in numbers)
{
    Console.WriteLine(number);
}
```

-   Time: `O(n)` -- loop `n` times run avuthundi.
-   Auxiliary Space: `O(1)` -- extra data structure create cheyyaledu.

### Example 2: Two separate loops

``` csharp
foreach (int number in numbers)
{
    Console.WriteLine(number);
}

foreach (int number in numbers)
{
    Console.WriteLine(number);
}
```

-   Total work: `n + n = 2n`.
-   Time: `O(n)` -- constant 2 ignore chestham.
-   Auxiliary Space: `O(1)`.

### Example 3: One loop plus fixed-count loop

``` csharp
foreach (int number in numbers)
{
    Console.WriteLine(number);
}

for (int i = 0; i < 10; i++)
{
    Console.WriteLine(i);
}
```

-   Total work: `n + 10`.
-   Time: `O(n)`.
-   Auxiliary Space: `O(1)`.

**Remember:** Fixed 10 iterations = `O(1)`, because 10 input size `n`
meeda depend avvadu.

------------------------------------------------------------------------

## Stage 3 -- Nested Loops

### Example 1: Both loops run n times

``` csharp
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        Console.WriteLine(i + j);
    }
}
```

-   Work: `n × n`.
-   Time: `O(n²)`.
-   Auxiliary Space: `O(1)`.

### Example 2: Inner loop fixed 5 times

``` csharp
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < 5; j++)
    {
        Console.WriteLine(i + j);
    }
}
```

-   Work: `n × 5 = 5n`.
-   Time: `O(n)`.
-   Auxiliary Space: `O(1)`.

Nested loops unnayi ani automatic ga `O(n²)` kaadu. Inner loop kuda `n`
meeda depend avuthundha ani choodali.

### Example 3: Inner loop n/2 times

-   Work: `n × (n/2) = n²/2`.
-   Time: `O(n²)`.

### Example 4: Inner loop runs from 0 to i-1

``` csharp
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < i; j++)
    {
        Console.WriteLine(i + j);
    }
}
```

Total iterations:

`0 + 1 + 2 + ... + (n - 1) = n(n - 1)/2`

-   Time: `O(n²)`.
-   Auxiliary Space: `O(1)`.

------------------------------------------------------------------------

## Stage 4 -- Logarithmic Loops

### Example 1: i doubles every iteration

``` csharp
for (int i = 1; i < n; i *= 2)
{
    Console.WriteLine(i);
}
```

Values: `1, 2, 4, 8, 16, ...`

-   Time: `O(log n)`.
-   Auxiliary Space: `O(1)`.

Reason: `i` prathi iteration lo double avuthundi. `n` reach avvadaniki
approximately `log₂(n)` iterations padathayi.

### Example 2: Linear loop nested with logarithmic loop

``` csharp
for (int i = 0; i < n; i++)
{
    for (int j = 1; j < n; j *= 2)
    {
        Console.WriteLine(i + j);
    }
}
```

-   Outer loop: `O(n)`.
-   Inner loop: `O(log n)`.
-   Time: `O(n log n)`.
-   Auxiliary Space: `O(1)`.

Loops order reverse ayina product same: `O(log n) × O(n) = O(n log n)`.

------------------------------------------------------------------------

## Stage 5 -- Auxiliary Space

### Example 1: Create an array of size n

``` csharp
int[] numbers = new int[n];

for (int i = 0; i < n; i++)
{
    numbers[i] = i;
}
```

-   Time: `O(n)`.
-   Auxiliary Space: `O(n)` -- new array lo `n` elements store
    chesthunnam.

### Example 2: Only a few variables

``` csharp
int sum = 0;

for (int i = 0; i < n; i++)
{
    sum += i;
}
```

-   Time: `O(n)`.
-   Auxiliary Space: `O(1)` -- `sum`, `i` laanti fixed number of
    variables.

### Example 3: Array fill and then print

``` csharp
int[] numbers = new int[n];

for (int i = 0; i < n; i++)
{
    numbers[i] = i;
}

for (int i = 0; i < n; i++)
{
    Console.WriteLine(numbers[i]);
}
```

-   Time: `n + n = 2n` → `O(n)`.
-   Auxiliary Space: `O(n)` -- array size `n`.

### Example 4: Dictionary with n entries

``` csharp
Dictionary<int, int> frequency = new Dictionary<int, int>();

for (int i = 0; i < n; i++)
{
    frequency[i] = i;
}
```

-   Average-case Time: `O(n)` -- each insertion average `O(1)`.
-   Auxiliary Space: `O(n)` -- `n` key-value pairs.

### Example 5: n × n matrix

``` csharp
int[,] matrix = new int[n, n];

for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        matrix[i, j] = i + j;
    }
}
```

-   Time: `O(n²)` -- `n × n` assignments.
-   Auxiliary Space: `O(n²)` -- matrix has `n²` elements.

**Important distinction:** Existing input array ni traverse chesthe,
extra/auxiliary space `O(1)` avvachu. Kotha array create chesthe, aa
array extra memory kabatti `O(n)`.

------------------------------------------------------------------------

## Stage 6 -- Recursion

Recursion lo function thanani thane call chesthundi.

Space complexity calculate chesetappudu maximum ga okesari call stack lo
enni calls active ga unnayo choodali. Total calls count ni direct ga
stack space anukokudadhu.

### Example 1: One call with n - 1

``` csharp
void PrintNumbers(int n)
{
    if (n <= 0)
        return;

    Console.WriteLine(n);
    PrintNumbers(n - 1);
}
```

-   Calls: `n, n-1, n-2, ... 1`.
-   Time: `O(n)`.
-   Stack Space: `O(n)` -- maximum recursion depth `n`.

### Example 2: Two calls with n - 1

``` csharp
void Calculate(int n)
{
    if (n <= 1)
        return;

    Calculate(n - 1);
    Calculate(n - 1);
}
```

-   Each non-base call creates two subcalls with size `n-1`.
-   Time: `O(2ⁿ)` (exponential).
-   Stack Space: `O(n)` -- depth is `n`; the two branches execute one
    after another, not all at once.

### Example 3: One call with n / 2

``` csharp
void Calculate(int n)
{
    if (n <= 1)
        return;

    Calculate(n / 2);
}
```

-   Input prathi call lo half avuthundi.
-   Time: `O(log n)`.
-   Stack Space: `O(log n)` -- recursion depth logarithmic.

### Example 4: Two calls with n / 2

``` csharp
void Calculate(int n)
{
    if (n <= 1)
        return;

    Calculate(n / 2);
    Calculate(n / 2);
}
```

-   Each call creates two subproblems of half size.
-   Recurrence: `T(n) = 2T(n/2) + O(1)`.
-   Time: `O(n)` -- each level total work roughly doubles in node count,
    but depth halves; total across levels is linear.
-   Stack Space: `O(log n)` -- only one branch's active calls are on the
    stack at a time; the second call starts after the first returns.

### Recursion patterns -- quick comparison

  Recursive pattern            Time   Stack Space
  -------------------- ------------ -------------
  One call: `n - 1`          `O(n)`        `O(n)`
  Two calls: `n - 1`        `O(2ⁿ)`        `O(n)`
  One call: `n / 2`      `O(log n)`    `O(log n)`
  Two calls: `n / 2`         `O(n)`    `O(log n)`

------------------------------------------------------------------------

## Stage 7 -- Quick Revision Rules

1.  `i++` in a loop from 0 to n → usually `O(n)`.
2.  `i *= 2` while `i < n` → `O(log n)`.
3.  Two separate `O(n)` loops → `O(n)`, not `O(n²)`.
4.  Nested `O(n)` and `O(n)` loops → `O(n²)`.
5.  Nested `O(n)` and `O(log n)` loops → `O(n log n)`.
6.  Fixed-size extra variables → `O(1)` auxiliary space.
7.  New array/List/Dictionary with n entries → usually `O(n)` auxiliary
    space.
8.  `n × n` matrix → `O(n²)` space.
9.  Recursion stack space depends on maximum active depth, not total
    number of calls.
10. Time and Space Complexity ni separate ga calculate cheyyali.

------------------------------------------------------------------------

## Practice Checklist

Use this checklist to revise:

-   [ ] O(1), O(n), O(log n), O(n log n), O(n²), O(2ⁿ) identify
    cheyyadam.
-   [ ] Separate loops vs nested loops distinguish cheyyadam.
-   [ ] Fixed-count inner loop and n-dependent inner loop difference.
-   [ ] Array, Dictionary, Matrix extra space calculate cheyyadam.
-   [ ] Recursion time complexity identify cheyyadam.
-   [ ] Recursion stack space identify cheyyadam.

**Study tip:** Prathi code snippet ki first loop iterations count
cheyyi. Tarvatha extra memory structures and recursion depth check
cheyyi. Appudu Time and Space ni independently decide cheyyi.
