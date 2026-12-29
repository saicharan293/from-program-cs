import * as React from "react";
import "./style/TimeSpaceComplexity.css";

export default function TimeSpaceComplexity() {
  function jumpToStage(event) {
    const menu = event.currentTarget;
    if (!menu.value) return;
    const section = menu.closest(".cg-study").querySelectorAll("details")[Number(menu.value) - 1];
    menu.value = "";
    section.open = true;
    section.querySelector("summary").focus({ preventScroll: true });
    section.scrollIntoView({
      block: "start",
      behavior: window.matchMedia("(prefers-reduced-motion: reduce)").matches ? "instant" : "smooth",
    });
  }

  return (
    <article className="cg-study">
      <header>
        <small>C# / DATA STRUCTURES &amp; ALGORITHMS</small>
        <h1>Time and Space Complexity</h1>
        <p>Learn to count operations and track memory across 17 C# examples.</p>
        <select aria-label="Jump to a stage" onChange={jumpToStage}>
          <option value="">Jump to a stage…</option>
          <option value="1">1. Understand Big O</option>
          <option value="2">2. Single Loops and Separate Loops</option>
          <option value="3">3. Nested Loops</option>
          <option value="4">4. Logarithmic Loops</option>
          <option value="5">5. Auxiliary Space</option>
          <option value="6">6. Recursion</option>
          <option value="7">7. Recursion Summary</option>
          <option value="8">8. Quick Revision Checklist</option>
          <option value="9">9. Practice Checklist</option>
        </select>
      </header>
      <h2>How to use these notes</h2>
      <p>For every code example, follow the same process:</p>
      <ol type="1">
        <li>Identify the input size. Usually, it is represented by <code>n</code>.</li>
        <li>Count how many times each loop or operation runs.</li>
        <li>Simplify the total work using Big O rules.</li>
        <li>Identify any extra memory created by the code.</li>
        <li>If recursion is used, calculate both the total work and the maximum active call-stack depth.</li>
        <li>Write Time Complexity and Auxiliary Space Complexity separately.</li>
      </ol>
      <details open>
        <summary><span>01</span>Understand Big O</summary>
        <div className="cg-content">
        <h2>1.1 What is Time Complexity?</h2>
        <p>Time Complexity describes how the amount of work performed by an algorithm grows as the input size grows.</p>
        <p>It does not tell us the exact number of seconds. It describes the growth pattern.</p>
        <p>For example, if an algorithm visits every element in an array of size <code>n</code>, its time complexity is <code>O(n)</code>.</p>
        <h2>1.2 What is Space Complexity?</h2>
        <p>Space Complexity describes how the memory requirement grows as the input size grows.</p>
        <p>In these notes, <strong>Auxiliary Space</strong> means the additional memory used by the algorithm, excluding the input already provided to it.</p>
        <p>Examples</p><ul><li>A few variables: <code>O(1)</code>.</li><li>A new array containing <code>n</code> elements: <code>O(n)</code>.</li><li>A new <code>n × n</code> matrix: <code>O(n²)</code>.</li></ul>
        <blockquote>
          <p>Important: Some references use “space complexity” to include input storage. Always check whether the question asks for total space or auxiliary space. These notes use auxiliary space unless stated otherwise.</p>
        </blockquote>
        <h2>1.3 Common Big O complexities</h2>
        <div className="complexity-table" tabIndex={0}><table>
          <thead>
            <tr>
              <th>Big O</th>
              <th>Growth pattern</th>
              <th>Typical example</th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td><code>O(1)</code></td>
              <td>Constant</td>
              <td>Access one array element</td>
            </tr>
            <tr>
              <td><code>O(log n)</code></td>
              <td>Logarithmic</td>
              <td>Repeatedly divide input by 2</td>
            </tr>
            <tr>
              <td><code>O(n)</code></td>
              <td>Linear</td>
              <td>Visit every array element</td>
            </tr>
            <tr>
              <td><code>O(n log n)</code></td>
              <td>Linearithmic</td>
              <td>Outer linear loop with inner logarithmic loop</td>
            </tr>
            <tr>
              <td><code>O(n²)</code></td>
              <td>Quadratic</td>
              <td>Two nested loops, each running n times</td>
            </tr>
            <tr>
              <td><code>O(2ⁿ)</code></td>
              <td>Exponential</td>
              <td>Two recursive calls with input n - 1</td>
            </tr>
          </tbody>
        </table></div>
        <h2>1.4 Rules for simplifying Big O</h2>
        <p><strong>Rule 1 – Ignore constant multipliers</strong></p>
        <p><code>O(5n)</code> becomes <code>O(n)</code>.</p>
        <p><strong>Rule 2 – Keep the fastest-growing term</strong></p>
        <p><code>O(n² + n + 10)</code> becomes <code>O(n²)</code>.</p>
        <p><strong>Rule 3 – Add work for separate sections</strong></p>
        <p>Two separate loops that each run <code>n</code> times do <code>n + n = 2n</code> work. The result is <code>O(n)</code>.</p>
        <p><strong>Rule 4 – Multiply work for nested loops when their iteration counts are independent</strong></p>
        <p>An outer loop running <code>n</code> times and an inner loop running <code>n</code> times gives <code>n × n = n²</code>, or <code>O(n²)</code>.</p>
        <p><strong>Rule 5 – Analyze time and space separately</strong></p>
        <p>A program can have <code>O(n)</code> time and <code>O(1)</code> auxiliary space, or <code>O(n)</code> time and <code>O(n)</code> auxiliary space.</p>
        </div>
      </details>
      <details>
        <summary><span>02</span>Single Loops and Separate Loops</summary>
        <div className="cg-content">
        <h2>Example 2.1 – One loop over an array</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"int[] numbers = { 1, 2, 3, 4, 5 };\n\nforeach (int number in numbers)\n{\n    Console.WriteLine(number);\n}"}</code></pre>
        <h3>Time Complexity: <code>O(n)</code></h3>
        <p>Step 1: Let <code>n</code> be the number of elements in the array.</p>
        <p>Step 2: The <code>foreach</code> loop visits each element once.</p>
        <p>Step 3: The loop runs <code>n</code> times.</p>
        <p>Step 4: Therefore, the time complexity is <strong><code>O(n)</code></strong>.</p>
        <h3>Auxiliary Space Complexity: <code>O(1)</code></h3>
        <p>Step 1: The code does not create another array, list, or dictionary.</p>
        <p>Step 2: It uses only a loop variable.</p>
        <p>Step 3: The number of extra variables stays constant as <code>n</code> grows.</p>
        <p>Step 4: Therefore, auxiliary space is <strong><code>O(1)</code></strong>.</p>
        <h2>Example 2.2 – Two separate loops</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"foreach (int number in numbers)\n{\n    Console.WriteLine(number);\n}\n\nforeach (int number in numbers)\n{\n    Console.WriteLine(number);\n}"}</code></pre>
        <h3>Time Complexity: <code>O(n)</code></h3>
        <p>Step 1: The first loop runs <code>n</code> times.</p>
        <p>Step 2: The second loop also runs <code>n</code> times.</p>
        <p>Step 3: Total work is <code>n + n = 2n</code>.</p>
        <p>Step 4: Ignore the constant multiplier 2.</p>
        <p>Result: <strong><code>O(n)</code></strong>.</p>
        <h3>Auxiliary Space Complexity: <code>O(1)</code></h3>
        <p>No extra data structure grows with <code>n</code>. Only a fixed number of loop variables are used.</p>
        <p>Result: <strong><code>O(1)</code></strong>.</p>
        <blockquote>
          <p>Two separate loops are not the same as nested loops. Separate loop work is added, not multiplied.</p>
        </blockquote>
        <h2>Example 2.3 – One input-dependent loop and one fixed loop</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"foreach (int number in numbers)\n{\n    Console.WriteLine(number);\n}\n\nfor (int i = 0; i < 10; i++)\n{\n    Console.WriteLine(i);\n}"}</code></pre>
        <h3>Time Complexity: <code>O(n)</code></h3>
        <p>Step 1: The first loop runs <code>n</code> times.</p>
        <p>Step 2: The second loop always runs 10 times, regardless of <code>n</code>.</p>
        <p>Step 3: Total work is <code>n + 10</code>.</p>
        <p>Step 4: The constant 10 does not affect the growth rate.</p>
        <p>Result: <strong><code>O(n)</code></strong>.</p>
        <h3>Auxiliary Space Complexity: <code>O(1)</code></h3>
        <p>Only a fixed number of variables are used.</p>
        <p>Result: <strong><code>O(1)</code></strong>.</p>
        </div>
      </details>
      <details>
        <summary><span>03</span>Nested Loops</summary>
        <div className="cg-content">
        <h2>Example 3.1 – Both loops run n times</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"for (int i = 0; i < n; i++)\n{\n    for (int j = 0; j < n; j++)\n    {\n        Console.WriteLine($\"{i}, {j}\");\n    }\n}"}</code></pre>
        <h3>Time Complexity: <code>O(n²)</code></h3>
        <p>Step 1: The outer loop runs <code>n</code> times.</p>
        <p>Step 2: For every outer-loop iteration, the inner loop runs <code>n</code> times.</p>
        <p>Step 3: Total executions are <code>n × n = n²</code>.</p>
        <p>Result: <strong><code>O(n²)</code></strong>.</p>
        <h3>Auxiliary Space Complexity: <code>O(1)</code></h3>
        <p>Only the loop variables <code>i</code> and <code>j</code> are used. No memory structure grows with <code>n</code>.</p>
        <p>Result: <strong><code>O(1)</code></strong>.</p>
        <h2>Example 3.2 – Inner loop runs a fixed 5 times</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"for (int i = 0; i < n; i++)\n{\n    for (int j = 0; j < 5; j++)\n    {\n        Console.WriteLine($\"{i}, {j}\");\n    }\n}"}</code></pre>
        <h3>Time Complexity: <code>O(n)</code></h3>
        <p>Step 1: The outer loop runs <code>n</code> times.</p>
        <p>Step 2: The inner loop always runs 5 times.</p>
        <p>Step 3: Total executions are <code>n × 5 = 5n</code>.</p>
        <p>Step 4: Ignore the constant multiplier 5.</p>
        <p>Result: <strong><code>O(n)</code></strong>.</p>
        <h3>Auxiliary Space Complexity: <code>O(1)</code></h3>
        <p>Only two loop variables are used.</p>
        <p>Result: <strong><code>O(1)</code></strong>.</p>
        <blockquote>
          <p>Nested loops do not automatically mean <code>O(n²)</code>. Check how many times each loop actually runs.</p>
        </blockquote>
        <h2>Example 3.3 – Inner loop runs n/2 times</h2>
        <p>If the outer loop runs <code>n</code> times and the inner loop runs <code>n/2</code> times:</p>
        <p>Step 1: Outer-loop work is <code>n</code>.</p>
        <p>Step 2: Inner-loop work per outer iteration is <code>n/2</code>.</p>
        <p>Step 3: Total work is <code>n × (n/2) = n²/2</code>.</p>
        <p>Step 4: Ignore the constant multiplier 1/2.</p>
        <p>Result: <strong><code>O(n²)</code></strong>.</p>
        <h2>Example 3.4 – Inner loop runs from 0 to i - 1</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"for (int i = 0; i < n; i++)\n{\n    for (int j = 0; j < i; j++)\n    {\n        Console.WriteLine($\"{i}, {j}\");\n    }\n}"}</code></pre>
        <h3>Time Complexity: <code>O(n²)</code></h3>
        <p>Step 1: When <code>i = 0</code>, the inner loop runs 0 times.</p>
        <p>Step 2: When <code>i = 1</code>, it runs 1 time.</p>
        <p>Step 3: When <code>i = 2</code>, it runs 2 times.</p>
        <p>Step 4: The total work is:</p>
        <p><code>0 + 1 + 2 + ... + (n - 1)</code></p>
        <p>Step 5: This sum is <code>n(n - 1) / 2</code>.</p>
        <p>Step 6: The highest-growth term is <code>n²</code>.</p>
        <p>Result: <strong><code>O(n²)</code></strong>.</p>
        <h3>Auxiliary Space Complexity: <code>O(1)</code></h3>
        <p>Only the two loop variables are used.</p>
        <p>Result: <strong><code>O(1)</code></strong>.</p>
        </div>
      </details>
      <details>
        <summary><span>04</span>Logarithmic Loops</summary>
        <div className="cg-content">
        <h2>Example 4.1 – The loop variable doubles</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"for (int i = 1; i < n; i *= 2)\n{\n    Console.WriteLine(i);\n}"}</code></pre>
        <h3>Time Complexity: <code>O(log n)</code></h3>
        <p>Step 1: The initial value of <code>i</code> is 1.</p>
        <p>Step 2: After every iteration, <code>i</code> is multiplied by 2.</p>
        <p>Step 3: The values are <code>1, 2, 4, 8, 16, 32, ...</code>.</p>
        <p>Step 4: After <code>k</code> iterations, the value is approximately <code>2ᵏ</code>.</p>
        <p>Step 5: The loop stops when <code>2ᵏ</code> reaches or exceeds <code>n</code>.</p>
        <p>Step 6: Therefore, the number of iterations grows logarithmically.</p>
        <p>Result: <strong><code>O(log n)</code></strong>.</p>
        <h3>Auxiliary Space Complexity: <code>O(1)</code></h3>
        <p>Only the loop variable <code>i</code> is used.</p>
        <p>Result: <strong><code>O(1)</code></strong>.</p>
        <h2>Example 4.2 – Linear loop containing a logarithmic loop</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"for (int i = 0; i < n; i++)\n{\n    for (int j = 1; j < n; j *= 2)\n    {\n        Console.WriteLine(i + j);\n    }\n}"}</code></pre>
        <h3>Time Complexity: <code>O(n log n)</code></h3>
        <p>Step 1: The outer loop increments by 1, so it runs <code>n</code> times: <code>O(n)</code>.</p>
        <p>Step 2: The inner loop doubles <code>j</code>, so it runs <code>O(log n)</code> times.</p>
        <p>Step 3: The inner loop runs for every outer-loop iteration.</p>
        <p>Step 4: Multiply the iteration counts: <code>n × log n</code>.</p>
        <p>Result: <strong><code>O(n log n)</code></strong>.</p>
        <h3>Auxiliary Space Complexity: <code>O(1)</code></h3>
        <p>Only <code>i</code> and <code>j</code> are used.</p>
        <p>Result: <strong><code>O(1)</code></strong>.</p>
        <p>The order of the loops does not change the product. An outer logarithmic loop containing an inner linear loop is also <code>O(n log n)</code>.</p>
        </div>
      </details>
      <details>
        <summary><span>05</span>Auxiliary Space</summary>
        <div className="cg-content">
        <p>For each example, count only the additional memory created by the algorithm. Do not count the input itself when calculating auxiliary space.</p>
        <h2>Example 5.1 – Create an array of size n</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"int[] numbers = new int[n];\n\nfor (int i = 0; i < n; i++)\n{\n    numbers[i] = i;\n}"}</code></pre>
        <h3>Time Complexity: <code>O(n)</code></h3>
        <p>Step 1: Creating the array allocates space for <code>n</code> elements.</p>
        <p>Step 2: The loop runs <code>n</code> times.</p>
        <p>Step 3: Each iteration performs one assignment.</p>
        <p>Result: <strong><code>O(n)</code></strong> time.</p>
        <h3>Auxiliary Space Complexity: <code>O(n)</code></h3>
        <p>Step 1: The code creates a new array with <code>n</code> elements.</p>
        <p>Step 2: If <code>n</code> grows, the array requires proportionally more memory.</p>
        <p>Result: <strong><code>O(n)</code></strong> auxiliary space.</p>
        <h2>Example 5.2 – Use only a few variables</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"int sum = 0;\n\nfor (int i = 0; i < n; i++)\n{\n    sum += i;\n}\n\nConsole.WriteLine(sum);"}</code></pre>
        <h3>Time Complexity: <code>O(n)</code></h3>
        <p>The loop runs <code>n</code> times, with constant work in each iteration.</p>
        <p>Result: <strong><code>O(n)</code></strong>.</p>
        <h3>Auxiliary Space Complexity: <code>O(1)</code></h3>
        <p>The code uses <code>sum</code> and <code>i</code>. It does not create a data structure whose size grows with <code>n</code>.</p>
        <p>Result: <strong><code>O(1)</code></strong>.</p>
        <h2>Example 5.3 – Create an array, fill it, and print it</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"int[] numbers = new int[n];\n\nfor (int i = 0; i < n; i++)\n{\n    numbers[i] = i;\n}\n\nfor (int i = 0; i < n; i++)\n{\n    Console.WriteLine(numbers[i]);\n}"}</code></pre>
        <h3>Time Complexity: <code>O(n)</code></h3>
        <p>Step 1: The first loop runs <code>n</code> times.</p>
        <p>Step 2: The second loop runs <code>n</code> times.</p>
        <p>Step 3: Total work is <code>n + n = 2n</code>.</p>
        <p>Step 4: Ignore the constant multiplier.</p>
        <p>Result: <strong><code>O(n)</code></strong>.</p>
        <h3>Auxiliary Space Complexity: <code>O(n)</code></h3>
        <p>The new array contains <code>n</code> elements.</p>
        <p>Result: <strong><code>O(n)</code></strong>.</p>
        <h2>Example 5.4 – Store n entries in a Dictionary</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"Dictionary<int, int> frequency = new Dictionary<int, int>();\n\nfor (int i = 0; i < n; i++)\n{\n    frequency[i] = i;\n}"}</code></pre>
        <h3>Average-case Time Complexity: <code>O(n)</code></h3>
        <p>Step 1: The loop runs <code>n</code> times.</p>
        <p>Step 2: A Dictionary insertion is <code>O(1)</code> on average.</p>
        <p>Step 3: There are <code>n</code> insertions.</p>
        <p>Result: <strong><code>O(n)</code> average-case time</strong>.</p>
        <h3>Auxiliary Space Complexity: <code>O(n)</code></h3>
        <p>The Dictionary stores <code>n</code> key-value pairs.</p>
        <p>Result: <strong><code>O(n)</code></strong>.</p>
        <h2>Example 5.5 – Create an n × n matrix</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"int[,] matrix = new int[n, n];\n\nfor (int i = 0; i < n; i++)\n{\n    for (int j = 0; j < n; j++)\n    {\n        matrix[i, j] = i + j;\n    }\n}"}</code></pre>
        <h3>Time Complexity: <code>O(n²)</code></h3>
        <p>Step 1: The outer loop runs <code>n</code> times.</p>
        <p>Step 2: The inner loop runs <code>n</code> times for each outer iteration.</p>
        <p>Step 3: There are <code>n × n = n²</code> assignments.</p>
        <p>Result: <strong><code>O(n²)</code></strong>.</p>
        <h3>Auxiliary Space Complexity: <code>O(n²)</code></h3>
        <p>Step 1: The matrix has <code>n</code> rows.</p>
        <p>Step 2: Each row has <code>n</code> columns.</p>
        <p>Step 3: Total elements are <code>n × n = n²</code>.</p>
        <p>Result: <strong><code>O(n²)</code></strong>.</p>
        </div>
      </details>
      <details>
        <summary><span>06</span>Recursion</summary>
        <div className="cg-content">
        <h2>6.1 What is recursion?</h2>
        <p>Recursion happens when a method calls itself.</p>
        <p>A recursive method normally needs</p><ul><li>A <strong>base case</strong> to stop the calls.</li><li>A <strong>recursive call</strong> that moves toward the base case.</li></ul>
        <p>When a method calls itself, each active call uses call-stack memory.</p>
        <p><strong>Important:</strong> Total number of recursive calls determines work. Maximum number of simultaneously active calls determines stack space. These are not necessarily the same.</p>
        <h2>Example 6.1 – One recursive call with n - 1</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"void PrintNumbers(int n)\n{\n    if (n <= 0)\n        return;\n\n    Console.WriteLine(n);\n    PrintNumbers(n - 1);\n}"}</code></pre>
        <h3>Time Complexity: <code>O(n)</code></h3>
        <p>Step 1: Each call decreases <code>n</code> by 1.</p>
        <p>Step 2: The calls are <code>n</code>, <code>n - 1</code>, <code>n - 2</code>, and so on, until the base case.</p>
        <p>Step 3: There are approximately <code>n</code> calls.</p>
        <p>Result: <strong><code>O(n)</code></strong>.</p>
        <h3>Auxiliary Space Complexity: <code>O(n)</code></h3>
        <p>Step 1: Each call stays active while waiting for the next call to finish.</p>
        <p>Step 2: The maximum call-stack depth is approximately <code>n</code>.</p>
        <p>Result: <strong><code>O(n)</code></strong> stack space.</p>
        <h2>Example 6.2 – Two recursive calls, each with n - 1</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"void Calculate(int n)\n{\n    if (n <= 1)\n        return;\n\n    Calculate(n - 1);\n    Calculate(n - 1);\n}"}</code></pre>
        <h3>Time Complexity: <code>O(2ⁿ)</code></h3>
        <p>Step 1: Each non-base call makes two recursive calls.</p>
        <p>Step 2: Both calls receive an input of <code>n - 1</code>.</p>
        <p>Step 3: Each level creates roughly twice as many calls as the previous level.</p>
        <p>Step 4: The total number of calls grows exponentially.</p>
        <p>Result: <strong><code>O(2ⁿ)</code></strong>.</p>
        <h3>Auxiliary Space Complexity: <code>O(n)</code></h3>
        <p>Step 1: Follow one branch of recursion: <code>n</code>, <code>n - 1</code>, <code>n - 2</code>, and so on.</p>
        <p>Step 2: The maximum active depth is approximately <code>n</code>.</p>
        <p>Step 3: The two branches execute one after the other. The second recursive call starts after the first one returns.</p>
        <p>Result: <strong><code>O(n)</code></strong> stack space.</p>
        <h2>Example 6.3 – One recursive call with n / 2</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"void Calculate(int n)\n{\n    if (n <= 1)\n        return;\n\n    Calculate(n / 2);\n}"}</code></pre>
        <h3>Time Complexity: <code>O(log n)</code></h3>
        <p>Step 1: Each call divides the input by 2.</p>
        <p>Step 2: The input values become approximately <code>n</code>, <code>n/2</code>, <code>n/4</code>, <code>n/8</code>, and so on.</p>
        <p>Step 3: The number of times we can halve <code>n</code> before reaching 1 is logarithmic.</p>
        <p>Result: <strong><code>O(log n)</code></strong>.</p>
        <h3>Auxiliary Space Complexity: <code>O(log n)</code></h3>
        <p>Each call remains active until its child call returns.</p>
        <p>The maximum active call-stack depth is logarithmic.</p>
        <p>Result: <strong><code>O(log n)</code></strong>.</p>
        <h2>Example 6.4 – Two recursive calls with n / 2</h2>
        <pre tabIndex={0} aria-label="C# example"><code>{"void Calculate(int n)\n{\n    if (n <= 1)\n        return;\n\n    Calculate(n / 2);\n    Calculate(n / 2);\n}"}</code></pre>
        <h3>Time Complexity: <code>O(n)</code></h3>
        <p>Step 1: Each call creates two subcalls, each with input approximately <code>n/2</code>.</p>
        <p>Step 2: At the next level, there are 2 calls of size <code>n/2</code>.</p>
        <p>Step 3: The following level has 4 calls of size <code>n/4</code>.</p>
        <p>Step 4: The number of levels is approximately <code>log₂(n)</code>.</p>
        <p>Step 5: The total number of calls is approximately:</p>
        <p><code>1 + 2 + 4 + ... + n</code></p>
        <p>Step 6: This geometric sum is proportional to <code>n</code>.</p>
        <p>Result: <strong><code>O(n)</code></strong>.</p>
        <h3>Auxiliary Space Complexity: <code>O(log n)</code></h3>
        <p>Step 1: Each branch reduces the input by half.</p>
        <p>Step 2: The maximum depth is approximately <code>log₂(n)</code>.</p>
        <p>Step 3: The two recursive calls run sequentially. Both branches are not held on the call stack at the same time.</p>
        <p>Result: <strong><code>O(log n)</code></strong> stack space.</p>
        </div>
      </details>
      <details>
        <summary><span>07</span>Recursion Summary</summary>
        <div className="cg-content">
        <div className="complexity-table" tabIndex={0}><table>
          <thead>
            <tr>
              <th>Recursive pattern</th>
              <th>Time Complexity</th>
              <th>Stack Space</th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td>One call: <code>n - 1</code></td>
              <td><code>O(n)</code></td>
              <td><code>O(n)</code></td>
            </tr>
            <tr>
              <td>Two calls: <code>n - 1</code></td>
              <td><code>O(2ⁿ)</code></td>
              <td><code>O(n)</code></td>
            </tr>
            <tr>
              <td>One call: <code>n / 2</code></td>
              <td><code>O(log n)</code></td>
              <td><code>O(log n)</code></td>
            </tr>
            <tr>
              <td>Two calls: <code>n / 2</code></td>
              <td><code>O(n)</code></td>
              <td><code>O(log n)</code></td>
            </tr>
          </tbody>
        </table></div>
        <h2>The most important recursion lesson</h2>
        <p>Do not assume that two recursive calls automatically mean <code>O(2ⁿ)</code> time.</p>
        <p>Check how the input changes</p><ul><li>Two calls with <code>n - 1</code> → exponential time, <code>O(2ⁿ)</code>.</li><li>Two calls with <code>n / 2</code> → linear time, <code>O(n)</code>.</li></ul>
        <p>Also, do not calculate stack space by counting every call in the recursion tree. Calculate the maximum active depth.</p>
        </div>
      </details>
      <details>
        <summary><span>08</span>Quick Revision Checklist</summary>
        <div className="cg-content">
        <p>Before answering a complexity question, ask these questions in order:</p>
        <ol type="1">
          <li>What is the input size? Identify <code>n</code>.</li>
          <li>How many times does each loop run?</li>
          <li>Are the loops separate or nested?</li>
          <li>Does a loop increment by 1, multiply by 2, or divide the input?</li>
          <li>Does the code create a new array, List, Dictionary, or matrix?</li>
          <li>Does recursion happen? How many recursive calls are made?</li>
          <li>What is the maximum active recursion depth?</li>
          <li>Have Time Complexity and Auxiliary Space been calculated separately?</li>
          <li>Have constant multipliers and lower-order terms been removed?</li>
        </ol>
        <h2>Pattern cheat sheet</h2>
        <div className="complexity-table" tabIndex={0}><table>
          <thead>
            <tr>
              <th>Code pattern</th>
              <th>Time Complexity</th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td>One loop from 0 to n</td>
              <td><code>O(n)</code></td>
            </tr>
            <tr>
              <td>Two separate loops from 0 to n</td>
              <td><code>O(n)</code></td>
            </tr>
            <tr>
              <td>Nested loops, both run n times</td>
              <td><code>O(n²)</code></td>
            </tr>
            <tr>
              <td>Outer n, inner fixed 5</td>
              <td><code>O(n)</code></td>
            </tr>
            <tr>
              <td>Outer n, inner n/2</td>
              <td><code>O(n²)</code></td>
            </tr>
            <tr>
              <td><code>i *= 2</code> until i reaches n</td>
              <td><code>O(log n)</code></td>
            </tr>
            <tr>
              <td>Outer n, inner log n</td>
              <td><code>O(n log n)</code></td>
            </tr>
            <tr>
              <td>Two recursive calls with n - 1</td>
              <td><code>O(2ⁿ)</code></td>
            </tr>
            <tr>
              <td>Two recursive calls with n / 2</td>
              <td><code>O(n)</code></td>
            </tr>
          </tbody>
        </table></div>
        <h2>Auxiliary Space cheat sheet</h2>
        <div className="complexity-table" tabIndex={0}><table>
          <thead>
            <tr>
              <th>Extra memory used</th>
              <th>Auxiliary Space</th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td>A fixed number of variables</td>
              <td><code>O(1)</code></td>
            </tr>
            <tr>
              <td>New array of n elements</td>
              <td><code>O(n)</code></td>
            </tr>
            <tr>
              <td>New List with n elements</td>
              <td><code>O(n)</code></td>
            </tr>
            <tr>
              <td>Dictionary with n entries</td>
              <td><code>O(n)</code></td>
            </tr>
            <tr>
              <td>New n × n matrix</td>
              <td><code>O(n²)</code></td>
            </tr>
            <tr>
              <td>Recursion depth n</td>
              <td><code>O(n)</code> stack</td>
            </tr>
            <tr>
              <td>Recursion depth log n</td>
              <td><code>O(log n)</code> stack</td>
            </tr>
          </tbody>
        </table></div>
        </div>
      </details>
      <details>
        <summary><span>09</span>Practice Checklist</summary>
        <div className="cg-content">
        <p>Mark each topic when you can solve it without looking at the answer.</p>
        <ul>
          <li><label><input type="checkbox" />Explain Time Complexity in your own words.</label></li>
          <li><label><input type="checkbox" />Explain Auxiliary Space in your own words.</label></li>
          <li><label><input type="checkbox" />Identify <code>O(1)</code>, <code>O(n)</code>, and <code>O(log n)</code>.</label></li>
          <li><label><input type="checkbox" />Analyze two separate loops.</label></li>
          <li><label><input type="checkbox" />Analyze nested loops.</label></li>
          <li><label><input type="checkbox" />Analyze a fixed-count inner loop.</label></li>
          <li><label><input type="checkbox" />Analyze a loop where the variable doubles.</label></li>
          <li><label><input type="checkbox" />Calculate array, Dictionary, and matrix space.</label></li>
          <li><label><input type="checkbox" />Analyze one recursive call.</label></li>
          <li><label><input type="checkbox" />Analyze two recursive calls.</label></li>
          <li><label><input type="checkbox" />Distinguish total recursive work from maximum call-stack depth.</label></li>
        </ul>
        <p><strong>Final study habit:</strong> For every code snippet, write two separate lines:</p>
        <p><code>Time Complexity = ...</code></p>
        <p><code>Auxiliary Space Complexity = ...</code></p>
        <p>Then write one or two sentences explaining how you counted the work and memory.</p>
        </div>
      </details>
    </article>
  );
}
