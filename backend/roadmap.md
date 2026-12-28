# C# DSA Roadmap

**What this is:** a plan that starts from the 30 problems you already solved (recorded in
`data-updated.md`) and walks you, stage by stage, to interview-ready data structures and
algorithms.

**What this is not:** a list of 500 links to grind. Each stage has a theme, a short list of
problems, a rule to follow while solving them, and a clear "you are ready to move on" test.

**Start here:** read §0, then §1 to see the journey, then do Stage 1 today.
**Need the full problem list to practice next?** See `README.md` → "Next up".

---

## 0. Where you stand today

You have solved 30 distinct problems (46 logged rows): 12 Arrays, 1 Dictionary, 17 Strings.
That is a solid **warm-up layer** — you are comfortable with loops, arrays, strings, and
`HashSet`/`Dictionary`. It is not yet a DSA layer.

**What you already own**

| Skill | Evidence in `data-updated.md` |
|---|---|
| Hash-set / dictionary frequency counting | Arrays 1, 5, 6; Strings 1, 4 |
| Single-pass max / second-max tracking | Arrays 2, 7 |
| Two pointers from both ends | Arrays 12; Strings 1, 3 |
| In-place compaction with a write pointer | Arrays 8, 9 |
| Running-sum trick | Arrays 11 |
| Library-API comfort (`Split`, `Replace`, `IndexOf`, `StringBuilder`) | Strings 5, 6, 13, 14, 15, 17 |

**What you have not touched yet**

Sliding window, prefix sums, sorting + two pointers, binary search on the answer,
recursion and backtracking, stacks, queues, linked lists, trees, graphs, heaps, tries,
dynamic programming, greedy argumentation, matrix problems.

**What to do about the duplicated rows**

Several rows are near-identical repeats: Arrays 3, 4, 5, 10 and Strings 1, 4, 7, 8, 9 are all
frequency counting; Arrays 12 and Strings 1, 2 are all reversing. They were good repetition
at the time — do not repeat them again.

**Four re-solves that are still worth doing**

Arrays 3, 4, 10, and Strings 2 are the `O(n^2)` / `List.Contains` versions of problems you
later solved in `O(n)` with a `HashSet` or `Dictionary`. Re-solve each once, in one pass,
so the `O(n^2)` -> `O(n)` upgrade becomes automatic.

---

## 1. The journey

| Stage | Theme | New problems | You can move on when… |
|---|---|---|---|
| 1 | Complexity audition | 4 re-solves | You state time and space of every logged row without looking |
| 2 | Hash structures, done properly | 10 | Each problem solved in `O(n)` on the first try |
| 3 | Sorting & two pointers | 12 | "Sorted input" makes you reach for two pointers first |
| 4 | Sliding window & prefix sums | 12 | You pick the window shape deliberately, not by trial |
| 5 | Binary search (index & answer) | 10 | You write a bug-free binary search from memory |
| 6 | Stack, queue, linked list | 14 | You implement stack, queue, and linked list from scratch |
| 7 | Recursion, backtracking, trees | 18 | You trace a recursion tree on paper before coding |
| 8 | Graphs | 14 | BFS/DFS templates from memory in under 5 minutes |
| 9 | Heap, greedy, tries | 10 | You justify the greedy choice against a counterexample |
| 10 | Dynamic programming | 22 | You write the recurrence before the code |
| 11 | Patterns & mock interviews | 12 | Two mediums in 70 minutes, narrating aloud |

Roughly 130 new problems. At 4 per week that is about 8 months; at 8 per week, about 4.
**Move on only after the exit test passes twice — not once.**

---

## 2. Rules for every problem

These thirteen habits are what turn "code that passes" into real DSA skill. Print them, or
keep this section open while you solve.

1. **Signature first.** Write a `public static` method with parameters and a return value
   before any body code. A final `Console.WriteLine` is fine, but the logic lives in the method.
2. **Name the pattern before you code.** One word: hash, two-pointer, window, binary-search,
   stack, recursion, graph, heap, dp. If you cannot name it, you have not understood the problem.
3. **Write the brute force in one line** — on paper — and its complexity, before optimising.
4. **Write the target complexity before you code**, and derive it from the input size:
   n up to 10 allows exponential; n up to 10^5 needs `O(n log n)` or better.
5. **No library shortcuts on the first pass.** `OrderBy`, `GroupBy`, `Distinct`, `Array.Sort`,
   `Array.Reverse` only after a manual version exists. The algorithm is the point.
6. **Hand-trace before you run.** Walk the sample and one edge case through your code on paper.
7. **Time-box: 30 minutes easy, 45 minutes medium.** At the cap, read the explanation, close
   the tab, and **re-solve from scratch the next day.** The re-solve is the learning; the reading
   is not.
8. **Write the complexity from your code**, not from the editorial. Wrong complexity means the
   problem is not finished.
9. **Write down the edge cases you are treating:** empty input, one element, all equal, all
   distinct, negatives, max values, duplicates. Then note which one would have broken your code.
10. **Re-solve at day 3, day 10, day 30** (see §4). If a re-solve fails, write it down and
    reset that problem to a 1-day interval.
11. **Log every attempt in `data-updated.md`.** A new row per attempt: new unique `id`, the
    attempt date, the next free `serialNumber` in its category.
12. **Naming:** `Solutions/<Category>/<NNN>/Solution.cs`, e.g.
    `Solutions/TwoPointers/018/Solution.cs`. Keep methods small — a 40-line method usually means
    the pattern is not clear to you yet.
13. **Never paste editorial code.** Type it from understanding, with variable names you chose.

---

## 3. The stages

Each stage below lists: the idea, the problems to practise, and one rule that matters most
for that stage.

### Stage 1 — Complexity audition

**Purpose:** make the work you have already done honest, so every later stage builds on facts.

1. Go through each row of `data-updated.md`. Without looking at the stored complexity, write
   your own time and space complexity. Compare. Fix any row that is wrong.
2. Re-solve Arrays 3, 4, 10 with a `HashSet` / `Dictionary` in one pass. Keep the `O(n^2)`
   and `O(n)` versions side by side so the difference is visible.
3. Re-solve Strings 2 using `char[]` and write down why `StringBuilder` is preferred.

### Stage 2 — Hash structures, done properly

**Idea:** one hash structure plus one or two passes solves a surprising number of problems.
You already know the basics from the frequency-count rows; now use them with a purpose.

**Problems:** Two Sum; Group Anagrams; Contains Duplicate II; Longest Consecutive Sequence;
Intersection of Two Arrays; Valid Sudoku; Product of Array Except Self; Subarray Sum Equals K;
Isomorphic Strings; Ransom Note.

**Rule:** every solution here is one hash structure and one or two passes. If you find yourself
writing two nested loops, stop and restart.

### Stage 3 — Sorting and two pointers

**Idea:** sorting can turn an `O(n^2)` scan into an `O(n log n)` scan. Two pointers on a sorted
array is the most reusable trick in the book.

**Warm-up:** implement quicksort or mergesort once from scratch before you use `Array.Sort`.

**Problems:** Two Sum II (sorted input); 3Sum; Container With Most Water; Valid Palindrome II;
Remove Duplicates from Sorted Array II; Sort Colors; Merge Sorted Array; Squares of a Sorted
Array; Boats to Save People; 4Sum; Trapping Rain Water; Longest Substring Without Repeating
Characters (a bridge into Stage 4).

**You are ready when:** given a sorted array and a target, you reach for two pointers without
considering a hash map.

### Stage 4 — Sliding window and prefix sums

**Idea:** a window is a moving subarray; a prefix sum is a precomputed running total. Both
answer "about this subarray" questions in `O(n)`.

**Problems:** Minimum Size Subarray Sum; Longest Repeating Character Replacement; Permutation
in String; Find All Anagrams in a String; Maximum Average Subarray I; Subarray Sums Divisible
by K; Range Sum Query Immutable; Minimum Window Substring; Fruit Into Baskets; Maximum
Consecutive Ones III; Sliding Window Maximum; Prefix Common Array.

**Rule:** write the window invariant in one sentence before coding — "window `[left, right]`
always satisfies …". Fixed-size versus variable-size must be a deliberate choice.

### Stage 5 — Binary search

**Idea:** one of the highest-yield patterns and the easiest to get subtly wrong. Learn the
index form first, then "binary search on the answer".

**Problems:** Binary Search; Search Insert Position; First Bad Version; Find Minimum in
Rotated Sorted Array; Search in Rotated Sorted Array; Find Peak Element; Koko Eating Bananas;
Split Array Largest Sum; Capacity to Ship Packages; Median of Two Sorted Arrays (stretch).

**You are ready when:** you write `low <= high` and `mid = low + (high - low) / 2` from memory,
and can explain in one sentence what the invariant is for a search on the answer.

### Stage 6 — Stack, queue, linked list

**Idea:** the first structures you implement yourself. Once you can build them, you will stop
treating them as a black box.

**Warm-up:** implement a stack and a queue — array-backed, singly-linked-list-backed, and
queue-from-two-stacks — without the BCL collections.

**Problems:** Valid Parentheses; Min Stack; Daily Temperatures; Next Greater Element;
Evaluate Reverse Polish Notation; Implement Queue using Stacks; Implement Stack using Queues;
Reverse Linked List; Merge Two Sorted Lists; Remove Nth Node From End; Detect Cycle;
Reorder List; LRU Cache; Valid Palindrome Linked List.

### Stage 7 — Recursion, backtracking, trees

**Idea:** recursion is the gateway to trees, graphs, and dynamic programming. Backtracking is
recursion where you build an answer and undo a choice.

**Warm-up:** print, sum, reverse a list, and Fibonacci with and without memoisation (a bridge
to Stage 10).

**Problems:** Subsets; Permutations; Combination Sum; Palindrome Partitioning; N-Queens;
Word Search; Letter Combinations of a Phone Number; Maximum Depth of Binary Tree; Invert
Binary Tree; Symmetric Tree; Binary Tree Level Order Traversal; Validate Binary Search Tree;
Lowest Common Ancestor of a BST; Kth Smallest Element in a BST; Construct Binary Tree from
Preorder and Inorder; Diameter of Binary Tree; Path Sum; Serialize and Deserialize Binary Tree.

**Rule:** write the recursive function's contract as a comment before the body — input,
return value, base case. A missing base case counts as not solved.

### Stage 8 — Graphs

**Idea:** most graph problems are one of two traversals (BFS, DFS) plus a little bookkeeping.

**Warm-up:** write your own adjacency-list and adjacency-matrix helpers first.

**Problems:** Number of Islands; Clone Graph; Course Schedule I and II (topological sort);
Rotting Oranges; Word Ladder; Flood Fill; Pacific Atlantic Water Flow; Surrounded Regions;
Graph Valid Tree; Number of Connected Components; Shortest Path in an Unweighted Graph (BFS);
Dijkstra (adjacency list + heap); Detect Cycle in an Undirected Graph; Network Delay Time.

**You are ready when:** you can type the BFS and DFS templates from memory in under 5 minutes.

### Stage 9 — Heap, greedy, tries

**Idea:** heaps for "top k / smallest / largest so far", greedy for local choices with a
proof, tries for prefix problems.

**Problems:** Kth Largest Element; Top K Frequent Elements; Merge K Sorted Lists; Find Median
from Data Stream; Task Scheduler; Gas Station; Jump Game I and II; Partition Labels;
Non-overlapping Intervals; Implement Trie.

**Add one deliberate failure:** solve Coin Change greedily, find the counterexample, then solve
it properly in Stage 10. The counterexample is the lesson.

### Stage 10 — Dynamic programming

**Idea:** recursion plus remembering answers. Take the order seriously: 1-D, then 2-D grid,
then strings, then subsequences, then knapsack.

**Problems:** Climbing Stairs; House Robber; Coin Change; Word Break; Longest Increasing
Subsequence; Longest Common Subsequence; Edit Distance; Unique Paths; Minimum Path Sum;
0/1 Knapsack; Target Sum; Longest Palindromic Substring; Decode Ways; Best Time to Buy and
Sell Stock (all its variants); Maximum Subarray; Partition Equal Subset Sum; Burst Balloons.

**Then:** take two older problems and solve them naive -> memoised -> tabulated, so the three
steps feel like one idea.

**Rule:** write down what `dp[i]` means in one sentence before writing code. If you cannot,
the solution is not designed yet.

### Stage 11 — Patterns and mock interviews

Pick 12 problems across Stages 2–10 and re-solve them under a timer — 45 minutes for a medium,
60 for a hard — talking your reasoning aloud the whole way. Record three sessions (friend or a
recorder) and review them for **spoken** reasoning, not just for the right answer.

---

## 4. Practice log and revision

Every attempt adds one row to `data-updated.md`.

| Column | What to put in it |
|---|---|
| `id` | a new, unique id |
| `title` | same title as the original problem, so the pair is easy to find |
| `category` | the stage's topic name: `TwoPointers`, `SlidingWindow`, `BinarySearch`, `Stack`, `LinkedList`, `Trees`, `Graphs`, `Heap`, `DP`, … |
| `serialNumber` | the next free number in that category |
| `statement` | the problem statement — rewrite it if the framing differs |
| `code` | the version you wrote **this time** |
| `explanation` | 2–4 sentences: the observation that made it work |
| `timeComplexity` / `spaceComplexity` | derived from this code |
| `leetcodeUrl` | fill it in — it is currently empty for all 46 existing rows |
| `practicedDate` | the date of the attempt |
| `solutionFilePath` | `Solutions/<Category>/<NNN>/Solution.cs` |

**Revision rule:** a problem counts as "known" only after three successful re-solves, on days
3, 10, and 30, with nothing looked up. Log each re-solve as its own row. Anything that fails
goes on a short list and comes back at day 1.

---

## 5. Your week

| Day | Work |
|---|---|
| Mon | 2 new problems from the current stage |
| Tue | 2 new problems + log them |
| Wed | 1 new problem + 2 re-solves from the day-3/10/30 queue |
| Thu | 2 new problems |
| Fri | 1 new problem + review this week's failed problems |
| Sat | Implement one data structure from scratch — rotate: hash map, deque, heap, trie, graph |
| Sun | Rest, or re-solve one hard problem from two stages back |

If a week has 3 or more failed re-solves, **repeat the stage's problem list instead of moving on.**

---

## 6. Anti-goals

- Do not add more frequency-count problems. You have covered that pattern five times over.
- Do not reach for LINQ while practising (`Distinct`, `GroupBy`, `OrderBy`) — write the loop.
- Do not read an editorial and mark the problem done. Re-solve it from scratch first.
- Do not skip the complexity step. An unstated complexity means an unverified answer.
- Do not start Stage 7 before Stage 6's exit test passes; tree recursion trips up everyone
  who skipped linked-list recursion.
- Do not open a solution while your own 30-minute timer is still running.
