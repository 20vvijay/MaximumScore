namespace LeetCodeMaximumScoreOfASplit
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] testCase01 = [10, -1, 3, -4, -5];
            int[] testCase02 = [-7, -5, 3];
            int[] testCase03 = [1, 1];
            int[][] cases = [testCase01, testCase02, testCase03];
            int[] expected = [17, -2, 0];

            var solution = new Solution();

            for (int i = 0; i < expected.Length; i++)
            {
                if (solution.MaximumScore(cases[i]) == expected[i])
                {
                    Console.WriteLine("True");
                }
                else
                {
                    Console.WriteLine("False");
                }
            }

        }
    }

    public class Solution
    {
        public long MaximumScore(int[] nums)
        {
            long[] prefixSum = new long[nums.Length - 1];
            long[] suffixMin = new long[nums.Length - 1];
            long scoreMax;
            int j;

            prefixSum[0] = nums[0];
            suffixMin[nums.Length - 2] = nums[nums.Length - 1];

            for (int i = 1; i <= nums.Length - 2; i++)
            {
                j = nums.Length - 1 - i;
                prefixSum[i] = prefixSum[i - 1] + nums[i];

                if (nums[j] < suffixMin[j])
                {
                    suffixMin[j - 1] = nums[j];
                }
                else
                {
                    suffixMin[j - 1] = suffixMin[j];
                }
            }

            scoreMax = prefixSum[0] - suffixMin[0];
            for (int k = 1; k < nums.Length - 1; k++)
            {
                if (prefixSum[k] - suffixMin[k] > scoreMax)
                {
                    scoreMax = prefixSum[k] - suffixMin[k];
                }
            }

            return scoreMax;
        }

    }
}
