using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _1_6Task
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            #region 第三步

            //CancellationToken ct = CancellationToken.None;
            //Stopwatch watch = new Stopwatch();

            //// 第一次：先让 5 台设备都开始读，再一起等
            //watch.Start();

            //Task<double> task1 = ReadTemperatureAsync("PLC一号", ct);
            //Task<double> task2 = ReadTemperatureAsync("PLC二号", ct);
            //Task<double> task3 = ReadTemperatureAsync("PLC三号", ct);
            //Task<double> task4 = ReadTemperatureAsync("PLC四号", ct);
            //Task<double> task5 = ReadTemperatureAsync("PLC五号", ct);

            ////await Task.WhenAll(task1, task2, task3, task4, task5);

            //IProgress<string> progress = new ConsoleProgress();

            //// 把已经启动的五个任务放进列表
            //List<Task<double>> pending = new List<Task<double>>{task1, task2, task3, task4, task5};

            //int total = pending.Count;
            //int readCount = 0;

            //while (pending.Count > 0)
            //{
            //    Task<double> finished = await Task.WhenAny(pending);
            //    await finished;

            //    pending.Remove(finished);
            //    readCount++;

            //    progress.Report("已读 " + readCount + "/" + total);
            //}

            //watch.Stop();
            //Console.WriteLine("并发读取耗时：" + watch.ElapsedMilliseconds + " 毫秒");

            //// 第二次：读完一台，再开始读下一台
            //watch.Restart();  // 秒表清零，重新计时

            //await ReadTemperatureAsync("PLC一号", ct);
            //await ReadTemperatureAsync("PLC二号", ct);
            //await ReadTemperatureAsync("PLC三号", ct);
            //await ReadTemperatureAsync("PLC四号", ct);
            //await ReadTemperatureAsync("PLC五号", ct);

            //watch.Stop();
            //Console.WriteLine("逐台读取耗时：" + watch.ElapsedMilliseconds + " 毫秒");

            #endregion

            #region 第四步

            //using (CancellationTokenSource cts = new CancellationTokenSource())
            //{
            //    cts.CancelAfter(1200);  // 从现在起，1.2 秒后发出取消通知
            //    CancellationToken ct = cts.Token;

            //    Task<double> task1 = ReadTemperatureAsync("PLC一号", ct);
            //    Task<double> task2 = ReadTemperatureAsync("PLC二号", ct);  

            //    await Task.Delay(900);  // 让另外三台晚一点开始

            //    Task<double> task3 = ReadTemperatureAsync("PLC三号", ct);
            //    Task<double> task4 = ReadTemperatureAsync("PLC四号", ct);
            //    Task<double> task5 = ReadTemperatureAsync("PLC五号", ct);

            //    try
            //    {
            //        await Task.WhenAll(task1, task2, task3, task4, task5);
            //    }
            //    catch (OperationCanceledException)
            //    {
            //        Console.WriteLine("收到了取消通知");
            //    }

            //    Console.WriteLine("PLC一号：" + task1.Status);
            //    Console.WriteLine("PLC二号：" + task2.Status);
            //    Console.WriteLine("PLC三号：" + task3.Status);
            //    Console.WriteLine("PLC四号：" + task4.Status);
            //    Console.WriteLine("PLC五号：" + task5.Status);
            //}

            #endregion

            #region 第五步

            Task task1 = Task.Run(AddValues);
            Task task2 = Task.Run(AddValues);
            Task task3 = Task.Run(AddValues);
            Task task4 = Task.Run(AddValues);
            Task task5 = Task.Run(AddValues);

            try
            {
                await Task.WhenAll(task1, task2, task3, task4, task5);
            }
            catch (Exception ex)
            {
                Console.WriteLine("写入时发生异常：" + ex.Message);
            }

            Console.WriteLine("预期数量：5000");
            Console.WriteLine("实际数量：" + values.Count);

            #endregion
        }

        static readonly List<double> values = new List<double>();

        static readonly object listLock = new object();

        static void AddValues()
        {
            for (int i = 0; i < 1000; i++)
            {
                lock (listLock)
                {
                    values.Add(i);
                }
            }
        }


        static async Task<double> ReadTemperatureAsync(string device, CancellationToken ct)
        {
            Console.WriteLine("正在读取：" + device);

            await Task.Delay(500, ct);

            Random random = new Random();
            double temperature = random.Next(20, 36);

            return temperature;
        }

        public class ConsoleProgress : IProgress<string>
        {
            public void Report(string message)
            {
                Console.WriteLine(message);
            }
        }

    }
}
