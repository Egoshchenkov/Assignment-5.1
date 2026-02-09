using System.Collections;

namespace Assignment_5._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1.

            Console.WriteLine("Is 121 palindrome: " + IsNumPalindrome(121));
            Console.WriteLine("Is -121 palindrome: " + IsNumPalindrome(-121));
            Console.WriteLine("Is 765342 palindrome: " + IsNumPalindrome(765342));

            // 2.

            Console.WriteLine("The sum of the digits of the number 1234 is :  " + Sum(1234));
            Console.WriteLine("The sum of the digits of the number 752 is :  " + Sum(752));

            // 3.

            Console.WriteLine("Is [1, 2, 3, 1] contains duplicate:  " + IsContainsDuplicate([1, 2, 3, 1]));
            Console.WriteLine("Is [1, 2, 3, 4] contains duplicate:  " + IsContainsDuplicate([1, 2, 3, 4]));
            Console.WriteLine("Is [1, 1, 1, 3, 3, 4, 3, 2, 4, 2] contains duplicate:  " + IsContainsDuplicate([1, 1, 1, 3, 3, 4, 3, 2, 4, 2]));
        }
        public static bool IsNumPalindrome(int n)
        {
            if (n < 0) return false;

            List<int> list = new List<int>();

            while (n > 0) 
            {
                list.Add(n % 10);
                n /= 10;
            }

            for (int i = 0; i < list.Count / 2; i++)
            {
                if (list[i] != list[list.Count - 1 - i])
                {
                    return false;
                }
            }
            return true;
        }

        public static int Sum(int n)
        {
            if (n < 0) n *= -1;

            if (n <= 0) return 0;

            return n % 10 + Sum(n / 10);
        }

        public static bool IsContainsDuplicate(int[] n)
        {
            Dictionary<int, int> nums = new Dictionary<int, int>();

            for(int i  = 0; i < n.Length; i++)
            {
                if (nums.ContainsKey(n[i]))
                    return true;   
                else
                    nums[n[i]] = 1;
            }


            return false;
        }
    }
}
