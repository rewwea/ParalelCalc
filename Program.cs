using System.Diagnostics;

// public class Integral
// {
//     static double function(double x) { return x * x; }
//     public static double integral(int a, int b, int n)
//     {
//         double h = (b - a) / n;
//         double pl = 0;
//         object local = new object();
//         Parallel.For(0, n, () => 0,
//             (i, loopState, localsum) =>
//             {
//                 double x = a + i * h;
//                 return (int)(localsum + function(x));
//             },
//             localsum =>
//             {
//                 lock (local)
//                 {
//                     pl += localsum;
//                 }
//             }
//         );
//         return pl * h;
//     }
// }
class Program
{
    static void Main(string[] args)
    {
        int[] nums = new int[1000000];
        Random rand = new Random();
        for (int i = 0; i < nums.Length; i++)
        {
            nums[i] = rand.Next(1, 101);
        }
        
        var sw1 = Stopwatch.StartNew();
        long sum1 = 0;
        int min1 = int.MaxValue;
        int max1 = int.MinValue;
        for (int i = 0; i < nums.Length; i++)
        {
            int num = nums[i];
            sum1 += num;
            if (num < min1) min1 = num;
            if (num > max1) max1 = num;
        }
        double avg1 = sum1 / (double)nums.Length;
        sw1.Stop();

        var sw2 = Stopwatch.StartNew();
        long sum2 = 0;
        int min2 = int.MaxValue;
        int max2 = int.MinValue;
        object obj = new object();
        Parallel.For(0, nums.Length, () =>
            new { localmin = int.MaxValue, localmax = int.MinValue, localsum = 0L },
            (i, localstate, local) =>
            {
                int num = nums[i];
                return new
                {
                    localmin = Math.Min(local.localmin, num),
                    localmax = Math.Max(local.localmax, num),
                    localsum = local.localsum + num
                };
            },
            local =>
            {
                lock (obj)
                {
                    min2 = Math.Min(min2, local.localmin);
                    max2 = Math.Max(max2, local.localmax);
                    sum2 += local.localsum;
                }
            });
        double avg2 = sum2 / (double)nums.Length;
        sw2.Stop();

        Console.WriteLine($"Последовательно: sum={sum1}, min={min1}, max={max1}, avg={avg1:F2}, time={sw1.ElapsedMilliseconds} ms");
        Console.WriteLine($"Параллельно: sum={sum2}, min={min2}, max={max2}, avg={avg2:F2}, time={sw2.ElapsedMilliseconds} ms");
    }
}