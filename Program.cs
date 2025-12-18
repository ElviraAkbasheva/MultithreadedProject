using System.Diagnostics;

namespace MultithreadedProject
{
    //Intel(R) Core(TM) i5-6500 CPU 3.2GHz 4 ядра 4 логических процесса, Win10 Home 
    class Program
    {
        static void Main()
        {
            int[] sizes = { 100_000, 1_000_000, 10_000_000, 100_000_000 };

            foreach (int size in sizes)
            {
                Console.WriteLine($"\nРазмер массива: {size:N0}");
                int[] array = GenerateRandomArray(size);

                // Обычное последовательное суммирование
                MeasureTime("Последовательная сумма", () => SequentialSum(array));

                // Параллельное суммирование с использованием потоков
                MeasureTime("Параллельная сумма (Thread)", () => ParallelThreadSum(array));

                // Параллельное суммирование с помощью LINQ
                MeasureTime("Параллельная сумма (LINQ)", () => ParallelLinqSum(array));
            }
        }

        static int[] GenerateRandomArray(int size)
        {
            Random rand = new Random();
            int[] array = new int[size];
            for (int i = 0; i < size; i++)
            {
                array[i] = rand.Next(1, 100);
            }
            return array;
        }

        static long SequentialSum(int[] array)
        {
            long sum = 0;
            foreach (int num in array)
            {
                sum += num;
            }
            return sum;
        }

        static long ParallelThreadSum(int[] array)
        {
            int threadCount = Environment.ProcessorCount;
            int chunkSize = array.Length / threadCount;

            long[] partialSums = new long[threadCount];
            Thread[] threads = new Thread[threadCount];

            for (int i = 0; i < threadCount; i++)
            {
                int start = i * chunkSize;
                int end = (i == threadCount - 1) ? array.Length : start + chunkSize;
                int threadIndex = i;

                threads[i] = new Thread(() =>
                {
                    long localSum = 0;
                    for (int j = start; j < end; j++)
                    {
                        localSum += array[j];
                    }
                    partialSums[threadIndex] = localSum;
                });

                threads[i].Start();
            }

            foreach (var thread in threads)
            {
                thread.Join();
            }

            return partialSums.Sum();
        }

        static long ParallelLinqSum(int[] array)
        {
            return array.AsParallel().Sum(x => (long)x);
        }

        static void MeasureTime(string description, Func<long> operation)
        {
            Stopwatch sw = Stopwatch.StartNew();
            long sum = operation();
            sw.Stop();

            Console.WriteLine($"{description}:");
            Console.WriteLine($"  Сумма = {sum:N0}");
            Console.WriteLine($"  Время = {sw.Elapsed.TotalMilliseconds:F2} мс");
        }
    }
}
