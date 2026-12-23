using System;
using System.Collections.Generic;
namespace KT1_algorithms;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задача 1: " + Task1());

        Console.WriteLine("Задача 2:");
        Task2();

        Console.WriteLine("Задача 3: " + Task3());
        Console.WriteLine("Задача 4: " + Task4());
        Console.WriteLine("Задача 5: " + Task5());
        Console.WriteLine("Задача 6: " + Task6());
    }

    static int Task1()
    {
        int[] nums = { 100, 4, 200, 1, 3, 2 };

        // Паттерн: Hash Set.
        // Позволяет быстро проверять числа и находить начало последовательности.
        HashSet<int> set = new HashSet<int>(nums);

        int max = 0;

        foreach (int num in set)
        {
            if (num == int.MinValue || !set.Contains(num - 1))
            {
                int current = num;
                int length = 1;

                while (current < int.MaxValue && set.Contains(current + 1))
                {
                    current++;
                    length++;
                }

                max = Math.Max(max, length);
            }
        }

        return max;
    }

    static void Task2()
    {
        int[] nums = { -1, 0, 1, 2, -1, -4 };
        Array.Sort(nums);

        // Паттерн: Two Pointers.
        // Два указателя помогают найти тройки без перебора всех комбинаций.
        for (int i = 0; i < nums.Length - 2; i++)
        {
            if (i > 0 && nums[i] == nums[i - 1])
                continue;

            int left = i + 1;
            int right = nums.Length - 1;

            while (left < right)
            {
                int sum = nums[i] + nums[left] + nums[right];

                if (sum == 0)
                {
                    Console.WriteLine($"[{nums[i]}, {nums[left]}, {nums[right]}]");

                    left++;
                    right--;

                    while (left < right && nums[left] == nums[left - 1])
                        left++;

                    while (left < right && nums[right] == nums[right + 1])
                        right--;
                }
                else if (sum < 0)
                    left++;
                else
                    right--;
            }
        }
    }

    static int Task3()
    {
        int[] items = { 1, 2, 3, 2, 2 };

        // Паттерн: Sliding Window.
        // Позволяет найти самый длинный участок, изменяя его границы.
        Dictionary<int, int> types = new Dictionary<int, int>();

        int left = 0;
        int max = 0;

        for (int right = 0; right < items.Length; right++)
        {
            if (!types.ContainsKey(items[right]))
                types[items[right]] = 0;

            types[items[right]]++;

            while (types.Count > 2)
            {
                types[items[left]]--;

                if (types[items[left]] == 0)
                    types.Remove(items[left]);

                left++;
            }

            max = Math.Max(max, right - left + 1);
        }

        return max;
    }

    static long Task4()
    {
        int[] nums = { 1, -1, 0 };
        long k = 0;

        // Паттерн: Prefix Sum + Hash Map.
        // Словарь помогает быстро находить предыдущие суммы подмассивов.
        Dictionary<long, long> sums = new Dictionary<long, long>();
        sums[0] = 1;

        long sum = 0;
        long count = 0;

        foreach (int num in nums)
        {
            sum += num;

            if (sums.ContainsKey(sum - k))
                count += sums[sum - k];

            if (!sums.ContainsKey(sum))
                sums[sum] = 0;

            sums[sum]++;
        }

        return count;
    }

    static long Task5()
    {
        int[] height = { 1, 8, 6, 2, 5, 4, 8, 3, 7 };

        // Паттерн: Two Pointers.
        // Два указателя помогают найти максимальную площадь контейнера.
        int left = 0;
        int right = height.Length - 1;

        long max = 0;

        while (left < right)
        {
            long area = (long)(right - left) *
                Math.Min(height[left], height[right]);

            max = Math.Max(max, area);

            if (height[left] < height[right])
                left++;
            else
                right--;
        }

        return max;
    }

    static string Task6()
    {
        string source = "ADOBECODEBANC";
        string target = "ABC";

        // Паттерн: Sliding Window.
        // Позволяет найти минимальную подстроку, постепенно сужая окно.
        int[] count = new int[128];

        foreach (char c in target)
            count[c]++;

        int left = 0;
        int needed = target.Length;

        int min = int.MaxValue;
        int start = 0;

        for (int right = 0; right < source.Length; right++)
        {
            char c = source[right];

            if (count[c] > 0)
                needed--;

            count[c]--;

            while (needed == 0)
            {
                if (right - left + 1 < min)
                {
                    min = right - left + 1;
                    start = left;
                }

                char first = source[left];
                count[first]++;

                if (count[first] > 0)
                    needed++;

                left++;
            }
        }

        if (min == int.MaxValue)
            return "";

        return source.Substring(start, min);
    }
}
