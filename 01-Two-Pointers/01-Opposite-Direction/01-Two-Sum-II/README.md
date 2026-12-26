# Two Sum II — Input Array Is Sorted

Given a 1-indexed array of integers sorted in non-decreasing order and a target, return the indices of the two numbers whose sum equals the target. Exactly one solution is assumed, and the same element cannot be used twice.

## Approach

Start one pointer at each end of the array. If the current sum is too small, move the left pointer right; if it is too large, move the right pointer left. Since the array is sorted, each move eliminates values that cannot be part of the answer.

- **Time:** O(n)
- **Space:** O(1), excluding the returned pair
