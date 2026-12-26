public class Solution
{
    public int[] TwoSum(int[] numbers, int target)
    {
        int left = 0;
        int right = numbers.Length - 1;

        while (left < right)
        {
            long sum = (long)numbers[left] + numbers[right];

            if (sum == target)
            {
                return new[] { left + 1, right + 1 };
            }

            if (sum < target)
            {
                left++;
            }
            else
            {
                right--;
            }
        }

        throw new ArgumentException("The input does not contain a valid pair.", nameof(numbers));
    }
}
