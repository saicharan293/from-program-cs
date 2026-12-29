# C# DSA -- Time and Space Complexity

A clear, stage-by-stage guide based on the concepts practiced so far.

## How to use these notes

For every code example, follow the same process:

1.  Identify the input size. Usually, it is represented by `n`.
2.  Count how many times each loop or operation runs.
3.  Simplify the total work using Big O rules.
4.  Identify any extra memory created by the code.
5.  If recursion is used, calculate both the total work and the maximum
    active call-stack depth.
6.  Write Time Complexity and Auxiliary Space Complexity separately.

------------------------------------------------------------------------

# Stage 1 -- Understand Big O

## 1.1 What is Time Complexity?

Time Complexity describes how the amount of work performed by an
algorithm grows as the input size grows.

It does not tell us the exact number of seconds. It describes the growth
pattern.

For example, if an algorithm visits every element in an array of size
`n`, its time complexity is `O(n)`.

## 1.2 What is Space Complexity?

Space Complexity describes how the memory requirement grows as the input
size grows.

In these notes, **Auxiliary Space** means the additional memory used by
the algorithm, excluding the input already provided to it.

Examples: - A few variables: `O(1)`. - A new array containing `n`
elements: `O(n)`. - A new `n × n` matrix: `O(n²)`.

> Important: Some references use "space complexity" to include input
> storage. Always check whether the question asks for total space or
> auxiliary space. These notes use auxiliary space unless stated
> otherwise.

## 1.3 Common Big O complexities

  -----------------------------------------------------------------------
  Big O                   Growth pattern          Typical example
  ----------------------- ----------------------- -----------------------
  `O(1)`                  Constant                Access one array
                                                  element

  `O(log n)`              Logarithmic             Repeatedly divide input
                                                  by 2

  `O(n)`                  Linear                  Visit every array
                                                  element

  `O(n log n)`            Linearithmic            Outer linear loop with
                                                  inner logarithmic loop

  `O(n²)`                 Quadratic               Two nested loops, each
                                                  running n times

  `O(2ⁿ)`                 Exponential             Two recursive calls
                                                  with input n - 1
  -----------------------------------------------------------------------

## 1.4 Rules for simplifying Big O

**Rule 1 -- Ignore constant multipliers**

`O(5n)` becomes `O(n)`.

**Rule 2 -- Keep the fastest-growing term**

`O(n² + n + 10)` becomes `O(n²)`.

**Rule 3 -- Add work for separate sections**

Two separate loops that each run `n` times do `n + n = 2n` work. The
result is `O(n)`.

**Rule 4 -- Multiply work for nested loops when their iteration counts
are independent**

An outer loop running `n` times and an inner loop running `n` times
gives `n × n = n²`, or `O(n²)`.

**Rule 5 -- Analyze time and space separately**

A program can have `O(n)` time and `O(1)` auxiliary space, or `O(n)`
time and `O(n)` auxiliary space.

------------------------------------------------------------------------

# Stage 2 -- Single Loops and Separate Loops

## Example 2.1 -- One loop over an array

``` csharp
int[] numbers = { 1, 2, 3, 4, 5 };

foreach (int number in numbers)
{
    Console.WriteLine(number);
}
```

### Time Complexity: `O(n)`

Step 1: Let `n` be the number of elements in the array.

Step 2: The `foreach` loop visits each element once.

Step 3: The loop runs `n` times.

Step 4: Therefore, the time complexity is **`O(n)`**.

### Auxiliary Space Complexity: `O(1)`

Step 1: The code does not create another array, list, or dictionary.

Step 2: It uses only a loop variable.

Step 3: The number of extra variables stays constant as `n` grows.

Step 4: Therefore, auxiliary space is **`O(1)`**.

## Example 2.2 -- Two separate loops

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

### Time Complexity: `O(n)`

Step 1: The first loop runs `n` times.

Step 2: The second loop also runs `n` times.

Step 3: Total work is `n + n = 2n`.

Step 4: Ignore the constant multiplier 2.

Result: **`O(n)`**.

### Auxiliary Space Complexity: `O(1)`

No extra data structure grows with `n`. Only a fixed number of loop
variables are used.

Result: **`O(1)`**.

> Two separate loops are not the same as nested loops. Separate loop
> work is added, not multiplied.

## Example 2.3 -- One input-dependent loop and one fixed loop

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

### Time Complexity: `O(n)`

Step 1: The first loop runs `n` times.

Step 2: The second loop always runs 10 times, regardless of `n`.

Step 3: Total work is `n + 10`.

Step 4: The constant 10 does not affect the growth rate.

Result: **`O(n)`**.

### Auxiliary Space Complexity: `O(1)`

Only a fixed number of variables are used.

Result: **`O(1)`**.

------------------------------------------------------------------------

# Stage 3 -- Nested Loops

## Example 3.1 -- Both loops run n times

``` csharp
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        Console.WriteLine($"{i}, {j}");
    }
}
```

### Time Complexity: `O(n²)`

Step 1: The outer loop runs `n` times.

Step 2: For every outer-loop iteration, the inner loop runs `n` times.

Step 3: Total executions are `n × n = n²`.

Result: **`O(n²)`**.

### Auxiliary Space Complexity: `O(1)`

Only the loop variables `i` and `j` are used. No memory structure grows
with `n`.

Result: **`O(1)`**.

## Example 3.2 -- Inner loop runs a fixed 5 times

``` csharp
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < 5; j++)
    {
        Console.WriteLine($"{i}, {j}");
    }
}
```

### Time Complexity: `O(n)`

Step 1: The outer loop runs `n` times.

Step 2: The inner loop always runs 5 times.

Step 3: Total executions are `n × 5 = 5n`.

Step 4: Ignore the constant multiplier 5.

Result: **`O(n)`**.

### Auxiliary Space Complexity: `O(1)`

Only two loop variables are used.

Result: **`O(1)`**.

> Nested loops do not automatically mean `O(n²)`. Check how many times
> each loop actually runs.

## Example 3.3 -- Inner loop runs n/2 times

If the outer loop runs `n` times and the inner loop runs `n/2` times:

Step 1: Outer-loop work is `n`.

Step 2: Inner-loop work per outer iteration is `n/2`.

Step 3: Total work is `n × (n/2) = n²/2`.

Step 4: Ignore the constant multiplier 1/2.

Result: **`O(n²)`**.

## Example 3.4 -- Inner loop runs from 0 to i - 1

``` csharp
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < i; j++)
    {
        Console.WriteLine($"{i}, {j}");
    }
}
```

### Time Complexity: `O(n²)`

Step 1: When `i = 0`, the inner loop runs 0 times.

Step 2: When `i = 1`, it runs 1 time.

Step 3: When `i = 2`, it runs 2 times.

Step 4: The total work is:

`0 + 1 + 2 + ... + (n - 1)`

Step 5: This sum is `n(n - 1) / 2`.

Step 6: The highest-growth term is `n²`.

Result: **`O(n²)`**.

### Auxiliary Space Complexity: `O(1)`

Only the two loop variables are used.

Result: **`O(1)`**.

------------------------------------------------------------------------

# Stage 4 -- Logarithmic Loops

## Example 4.1 -- The loop variable doubles

``` csharp
for (int i = 1; i < n; i *= 2)
{
    Console.WriteLine(i);
}
```

### Time Complexity: `O(log n)`

Step 1: The initial value of `i` is 1.

Step 2: After every iteration, `i` is multiplied by 2.

Step 3: The values are `1, 2, 4, 8, 16, 32, ...`.

Step 4: After `k` iterations, the value is approximately `2ᵏ`.

Step 5: The loop stops when `2ᵏ` reaches or exceeds `n`.

Step 6: Therefore, the number of iterations grows logarithmically.

Result: **`O(log n)`**.

### Auxiliary Space Complexity: `O(1)`

Only the loop variable `i` is used.

Result: **`O(1)`**.

## Example 4.2 -- Linear loop containing a logarithmic loop

``` csharp
for (int i = 0; i < n; i++)
{
    for (int j = 1; j < n; j *= 2)
    {
        Console.WriteLine(i + j);
    }
}
```

### Time Complexity: `O(n log n)`

Step 1: The outer loop increments by 1, so it runs `n` times: `O(n)`.

Step 2: The inner loop doubles `j`, so it runs `O(log n)` times.

Step 3: The inner loop runs for every outer-loop iteration.

Step 4: Multiply the iteration counts: `n × log n`.

Result: **`O(n log n)`**.

### Auxiliary Space Complexity: `O(1)`

Only `i` and `j` are used.

Result: **`O(1)`**.

The order of the loops does not change the product. An outer logarithmic
loop containing an inner linear loop is also `O(n log n)`.

------------------------------------------------------------------------

# Stage 5 -- Auxiliary Space

For each example, count only the additional memory created by the
algorithm. Do not count the input itself when calculating auxiliary
space.

## Example 5.1 -- Create an array of size n

``` csharp
int[] numbers = new int[n];

for (int i = 0; i < n; i++)
{
    numbers[i] = i;
}
```

### Time Complexity: `O(n)`

Step 1: Creating the array allocates space for `n` elements.

Step 2: The loop runs `n` times.

Step 3: Each iteration performs one assignment.

Result: **`O(n)`** time.

### Auxiliary Space Complexity: `O(n)`

Step 1: The code creates a new array with `n` elements.

Step 2: If `n` grows, the array requires proportionally more memory.

Result: **`O(n)`** auxiliary space.

## Example 5.2 -- Use only a few variables

``` csharp
int sum = 0;

for (int i = 0; i < n; i++)
{
    sum += i;
}

Console.WriteLine(sum);
```

### Time Complexity: `O(n)`

The loop runs `n` times, with constant work in each iteration.

Result: **`O(n)`**.

### Auxiliary Space Complexity: `O(1)`

The code uses `sum` and `i`. It does not create a data structure whose
size grows with `n`.

Result: **`O(1)`**.

## Example 5.3 -- Create an array, fill it, and print it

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

### Time Complexity: `O(n)`

Step 1: The first loop runs `n` times.

Step 2: The second loop runs `n` times.

Step 3: Total work is `n + n = 2n`.

Step 4: Ignore the constant multiplier.

Result: **`O(n)`**.

### Auxiliary Space Complexity: `O(n)`

The new array contains `n` elements.

Result: **`O(n)`**.

## Example 5.4 -- Store n entries in a Dictionary

``` csharp
Dictionary<int, int> frequency = new Dictionary<int, int>();

for (int i = 0; i < n; i++)
{
    frequency[i] = i;
}
```

### Average-case Time Complexity: `O(n)`

Step 1: The loop runs `n` times.

Step 2: A Dictionary insertion is `O(1)` on average.

Step 3: There are `n` insertions.

Result: **`O(n)` average-case time**.

### Auxiliary Space Complexity: `O(n)`

The Dictionary stores `n` key-value pairs.

Result: **`O(n)`**.

## Example 5.5 -- Create an n × n matrix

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

### Time Complexity: `O(n²)`

Step 1: The outer loop runs `n` times.

Step 2: The inner loop runs `n` times for each outer iteration.

Step 3: There are `n × n = n²` assignments.

Result: **`O(n²)`**.

### Auxiliary Space Complexity: `O(n²)`

Step 1: The matrix has `n` rows.

Step 2: Each row has `n` columns.

Step 3: Total elements are `n × n = n²`.

Result: **`O(n²)`**.

------------------------------------------------------------------------

# Stage 6 -- Recursion

## 6.1 What is recursion?

Recursion happens when a method calls itself.

A recursive method normally needs: - A **base case** to stop the
calls. - A **recursive call** that moves toward the base case.

When a method calls itself, each active call uses call-stack memory.

**Important:** Total number of recursive calls determines work. Maximum
number of simultaneously active calls determines stack space. These are
not necessarily the same.

## Example 6.1 -- One recursive call with n - 1

``` csharp
void PrintNumbers(int n)
{
    if (n <= 0)
        return;

    Console.WriteLine(n);
    PrintNumbers(n - 1);
}
```

### Time Complexity: `O(n)`

Step 1: Each call decreases `n` by 1.

Step 2: The calls are `n`, `n - 1`, `n - 2`, and so on, until the base
case.

Step 3: There are approximately `n` calls.

Result: **`O(n)`**.

### Auxiliary Space Complexity: `O(n)`

Step 1: Each call stays active while waiting for the next call to
finish.

Step 2: The maximum call-stack depth is approximately `n`.

Result: **`O(n)`** stack space.

## Example 6.2 -- Two recursive calls, each with n - 1

``` csharp
void Calculate(int n)
{
    if (n <= 1)
        return;

    Calculate(n - 1);
    Calculate(n - 1);
}
```

### Time Complexity: `O(2ⁿ)`

Step 1: Each non-base call makes two recursive calls.

Step 2: Both calls receive an input of `n - 1`.

Step 3: Each level creates roughly twice as many calls as the previous
level.

Step 4: The total number of calls grows exponentially.

Result: **`O(2ⁿ)`**.

### Auxiliary Space Complexity: `O(n)`

Step 1: Follow one branch of recursion: `n`, `n - 1`, `n - 2`, and so
on.

Step 2: The maximum active depth is approximately `n`.

Step 3: The two branches execute one after the other. The second
recursive call starts after the first one returns.

Result: **`O(n)`** stack space.

## Example 6.3 -- One recursive call with n / 2

``` csharp
void Calculate(int n)
{
    if (n <= 1)
        return;

    Calculate(n / 2);
}
```

### Time Complexity: `O(log n)`

Step 1: Each call divides the input by 2.

Step 2: The input values become approximately `n`, `n/2`, `n/4`, `n/8`,
and so on.

Step 3: The number of times we can halve `n` before reaching 1 is
logarithmic.

Result: **`O(log n)`**.

### Auxiliary Space Complexity: `O(log n)`

Each call remains active until its child call returns.

The maximum active call-stack depth is logarithmic.

Result: **`O(log n)`**.

## Example 6.4 -- Two recursive calls with n / 2

``` csharp
void Calculate(int n)
{
    if (n <= 1)
        return;

    Calculate(n / 2);
    Calculate(n / 2);
}
```

### Time Complexity: `O(n)`

Step 1: Each call creates two subcalls, each with input approximately
`n/2`.

Step 2: At the next level, there are 2 calls of size `n/2`.

Step 3: The following level has 4 calls of size `n/4`.

Step 4: The number of levels is approximately `log₂(n)`.

Step 5: The total number of calls is approximately:

`1 + 2 + 4 + ... + n`

Step 6: This geometric sum is proportional to `n`.

Result: **`O(n)`**.

### Auxiliary Space Complexity: `O(log n)`

Step 1: Each branch reduces the input by half.

Step 2: The maximum depth is approximately `log₂(n)`.

Step 3: The two recursive calls run sequentially. Both branches are not
held on the call stack at the same time.

Result: **`O(log n)`** stack space.

------------------------------------------------------------------------

# Stage 7 -- Recursion Summary

  Recursive pattern      Time Complexity   Stack Space
  -------------------- ----------------- -------------
  One call: `n - 1`               `O(n)`        `O(n)`
  Two calls: `n - 1`             `O(2ⁿ)`        `O(n)`
  One call: `n / 2`           `O(log n)`    `O(log n)`
  Two calls: `n / 2`              `O(n)`    `O(log n)`

## The most important recursion lesson

Do not assume that two recursive calls automatically mean `O(2ⁿ)` time.

Check how the input changes: - Two calls with `n - 1` → exponential
time, `O(2ⁿ)`. - Two calls with `n / 2` → linear time, `O(n)`.

Also, do not calculate stack space by counting every call in the
recursion tree. Calculate the maximum active depth.

------------------------------------------------------------------------

# Stage 8 -- Quick Revision Checklist

Before answering a complexity question, ask these questions in order:

1.  What is the input size? Identify `n`.
2.  How many times does each loop run?
3.  Are the loops separate or nested?
4.  Does a loop increment by 1, multiply by 2, or divide the input?
5.  Does the code create a new array, List, Dictionary, or matrix?
6.  Does recursion happen? How many recursive calls are made?
7.  What is the maximum active recursion depth?
8.  Have Time Complexity and Auxiliary Space been calculated separately?
9.  Have constant multipliers and lower-order terms been removed?

## Pattern cheat sheet

  Code pattern                       Time Complexity
  -------------------------------- -----------------
  One loop from 0 to n                        `O(n)`
  Two separate loops from 0 to n              `O(n)`
  Nested loops, both run n times             `O(n²)`
  Outer n, inner fixed 5                      `O(n)`
  Outer n, inner n/2                         `O(n²)`
  `i *= 2` until i reaches n              `O(log n)`
  Outer n, inner log n                  `O(n log n)`
  Two recursive calls with n - 1             `O(2ⁿ)`
  Two recursive calls with n / 2              `O(n)`

## Auxiliary Space cheat sheet

  Extra memory used                Auxiliary Space
  ----------------------------- ------------------
  A fixed number of variables               `O(1)`
  New array of n elements                   `O(n)`
  New List with n elements                  `O(n)`
  Dictionary with n entries                 `O(n)`
  New n × n matrix                         `O(n²)`
  Recursion depth n                   `O(n)` stack
  Recursion depth log n           `O(log n)` stack

------------------------------------------------------------------------

# Stage 9 -- Practice Checklist

Mark each topic when you can solve it without looking at the answer.

-   [ ] Explain Time Complexity in your own words.
-   [ ] Explain Auxiliary Space in your own words.
-   [ ] Identify `O(1)`, `O(n)`, and `O(log n)`.
-   [ ] Analyze two separate loops.
-   [ ] Analyze nested loops.
-   [ ] Analyze a fixed-count inner loop.
-   [ ] Analyze a loop where the variable doubles.
-   [ ] Calculate array, Dictionary, and matrix space.
-   [ ] Analyze one recursive call.
-   [ ] Analyze two recursive calls.
-   [ ] Distinguish total recursive work from maximum call-stack depth.

**Final study habit:** For every code snippet, write two separate lines:

`Time Complexity = ...`

`Auxiliary Space Complexity = ...`

Then write one or two sentences explaining how you counted the work and
memory.
