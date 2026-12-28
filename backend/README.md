# DSA Practice — Next Up

A working checklist for the problems still to be practised. It picks up exactly where
`data-updated.md` stops: 30 problems done, everything below is still ahead.

**How to use this file**

1. Find the stage you are on (the roadmap, `roadmap.md`, explains the order and the rules).
2. Take the next unchecked problem in that stage.
3. Solve it following the rules in `roadmap.md` §2.
4. When it is done, change `[ ]` to `[x]` and add a row to `data-updated.md`.
5. Re-solve it on day 3, day 10, and day 30. Log each re-solve as its own row.

**Legend:** `[ ]` not started · `[x]` solved at least once · `[~]` attempted, not finished —
revisit within 24 hours.

---

## Stage 1 — Complexity audition (4 re-solves)

Re-solve in one pass with the right structure; keep the old and new versions side by side.

- [ ] Arrays 3 — Print Duplicate Elements (was `O(n^2)`, redo with `HashSet`)
- [ ] Arrays 4 — Count Occurrences (was `O(n^2)`, redo with `Dictionary`)
- [ ] Arrays 10 — Remove Duplicates (was `List.Contains`, redo with `HashSet`)
- [ ] Strings 2 — String In-Place Reversal (redo with `char[]`, compare to `StringBuilder`)

Also: re-read all 46 rows of `data-updated.md` and write your own complexity for each before
checking the stored value. Fix any row that is wrong.

---

## Stage 2 — Hash structures (10)

- [ ] Two Sum
- [ ] Group Anagrams
- [ ] Contains Duplicate II
- [ ] Longest Consecutive Sequence
- [ ] Intersection of Two Arrays
- [ ] Valid Sudoku
- [ ] Product of Array Except Self
- [ ] Subarray Sum Equals K
- [ ] Isomorphic Strings
- [ ] Ransom Note

Rule: one hash structure, one or two passes. Two nested loops means stop and restart.

## Stage 3 — Sorting and two pointers (12)

Warm-up: implement quicksort or mergesort once, from scratch.

- [ ] Two Sum II (sorted input)
- [ ] 3Sum
- [ ] Container With Most Water
- [ ] Valid Palindrome II
- [ ] Remove Duplicates from Sorted Array II
- [ ] Sort Colors
- [ ] Merge Sorted Array
- [ ] Squares of a Sorted Array
- [ ] Boats to Save People
- [ ] 4Sum
- [ ] Trapping Rain Water
- [ ] Longest Substring Without Repeating Characters

## Stage 4 — Sliding window and prefix sums (12)

- [ ] Minimum Size Subarray Sum
- [ ] Longest Repeating Character Replacement
- [ ] Permutation in String
- [ ] Find All Anagrams in a String
- [ ] Maximum Average Subarray I
- [ ] Subarray Sums Divisible by K
- [ ] Range Sum Query Immutable
- [ ] Minimum Window Substring
- [ ] Fruit Into Baskets
- [ ] Maximum Consecutive Ones III
- [ ] Sliding Window Maximum
- [ ] Prefix Common Array

Rule: write the window invariant in one sentence before coding.

## Stage 5 — Binary search (10)

- [ ] Binary Search
- [ ] Search Insert Position
- [ ] First Bad Version
- [ ] Find Minimum in Rotated Sorted Array
- [ ] Search in Rotated Sorted Array
- [ ] Find Peak Element
- [ ] Koko Eating Bananas
- [ ] Split Array Largest Sum
- [ ] Capacity to Ship Packages
- [ ] Median of Two Sorted Arrays (stretch)

## Stage 6 — Stack, queue, linked list (14)

Warm-up: stack and queue from scratch — array-backed, linked-list-backed, queue-from-stacks.

- [ ] Valid Parentheses
- [ ] Min Stack
- [ ] Daily Temperatures
- [ ] Next Greater Element
- [ ] Evaluate Reverse Polish Notation
- [ ] Implement Queue using Stacks
- [ ] Implement Stack using Queues
- [ ] Reverse Linked List
- [ ] Merge Two Sorted Lists
- [ ] Remove Nth Node From End
- [ ] Detect Cycle
- [ ] Reorder List
- [ ] LRU Cache
- [ ] Valid Palindrome Linked List

## Stage 7 — Recursion, backtracking, trees (18)

Warm-up: recursion basics — print, sum, reverse a list, Fibonacci with and without memo.

- [ ] Subsets
- [ ] Permutations
- [ ] Combination Sum
- [ ] Palindrome Partitioning
- [ ] N-Queens
- [ ] Word Search
- [ ] Letter Combinations of a Phone Number
- [ ] Maximum Depth of Binary Tree
- [ ] Invert Binary Tree
- [ ] Symmetric Tree
- [ ] Binary Tree Level Order Traversal
- [ ] Validate Binary Search Tree
- [ ] Lowest Common Ancestor of a BST
- [ ] Kth Smallest Element in a BST
- [ ] Construct Binary Tree from Preorder and Inorder
- [ ] Diameter of Binary Tree
- [ ] Path Sum
- [ ] Serialize and Deserialize Binary Tree

Rule: write the recursive contract (input, return, base case) before the body.

## Stage 8 — Graphs (14)

Warm-up: your own adjacency-list and adjacency-matrix helpers.

- [ ] Number of Islands
- [ ] Clone Graph
- [ ] Course Schedule I
- [ ] Course Schedule II
- [ ] Rotting Oranges
- [ ] Word Ladder
- [ ] Flood Fill
- [ ] Pacific Atlantic Water Flow
- [ ] Surrounded Regions
- [ ] Graph Valid Tree
- [ ] Number of Connected Components
- [ ] Shortest Path in an Unweighted Graph (BFS)
- [ ] Dijkstra (adjacency list + heap)
- [ ] Detect Cycle in an Undirected Graph
- [ ] Network Delay Time

## Stage 9 — Heap, greedy, tries (10 + 1)

- [ ] Kth Largest Element
- [ ] Top K Frequent Elements
- [ ] Merge K Sorted Lists
- [ ] Find Median from Data Stream
- [ ] Task Scheduler
- [ ] Gas Station
- [ ] Jump Game I
- [ ] Jump Game II
- [ ] Partition Labels
- [ ] Non-overlapping Intervals
- [ ] Implement Trie
- [ ] Coin Change — solve greedily first, find the counterexample (proper solution in Stage 10)

## Stage 10 — Dynamic programming (18)

- [ ] Climbing Stairs
- [ ] House Robber
- [ ] Coin Change
- [ ] Word Break
- [ ] Longest Increasing Subsequence
- [ ] Longest Common Subsequence
- [ ] Edit Distance
- [ ] Unique Paths
- [ ] Minimum Path Sum
- [ ] 0/1 Knapsack
- [ ] Target Sum
- [ ] Longest Palindromic Substring
- [ ] Decode Ways
- [ ] Best Time to Buy and Sell Stock (all variants)
- [ ] Maximum Subarray
- [ ] Partition Equal Subset Sum
- [ ] Burst Balloons
- [ ] Re-solve two older problems: naive -> memoised -> tabulated

Rule: write what `dp[i]` means in one sentence before coding.

## Stage 11 — Patterns and mock interviews (12)

Pick 12 problems from Stages 2–10 and re-solve them under a timer, talking aloud.

- [ ] Timer session 1 — two mediums, 70 minutes
- [ ] Timer session 2 — two mediums, 70 minutes
- [ ] Timer session 3 — one hard, 60 minutes
- [ ] Reviewed a recording of at least one session

---

## Re-solve queue

Track the day 3 / 10 / 30 re-solves here so nothing slips.

| Problem | Solved on | +3 days | +10 days | +30 days |
|---|---|---|---|---|
| | | | | |

## When you finish a stage

The stage's exit test is written in `roadmap.md` §1. If it passes twice, tick the stage off
below and move to the next one.

- [ ] Stage 1 passed
- [ ] Stage 2 passed
- [ ] Stage 3 passed
- [ ] Stage 4 passed
- [ ] Stage 5 passed
- [ ] Stage 6 passed
- [ ] Stage 7 passed
- [ ] Stage 8 passed
- [ ] Stage 9 passed
- [ ] Stage 10 passed
- [ ] Stage 11 passed
