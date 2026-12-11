using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _1_4Task
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var plc = new PlcDevice();


            /* plc.DataReceived += OnDataReceived;*/     // 订阅事件
            plc.DataReceived -= ShowValue;
            plc.DataReceived -= LogValue;

            plc.DataReceived += ShowValue;
            plc.DataReceived += LogValue;

            try
            {
                await plc.Run(CancellationToken.None);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Main 捕获异常：{ex.Message}");
            }

            /*await plc.Run(PrintValue, CancellationToken.None);*/  // 启动 PLC，等它发完 5 次通知
        }

        private static int receivedCount = 0;


        private static void OnDataReceived(object sender, DataReceivedEventArgs e)
        {
            receivedCount++;
            Console.WriteLine($"收到第 {receivedCount} 条：{e.Time:HH:mm:ss.fff}，值：{e.Value}");

            if (receivedCount == 3 && sender is PlcDevice plc)
            {
                plc.DataReceived -= OnDataReceived;
                Console.WriteLine("已取消订阅");
            }
        }

        private static void ShowValue(object sender, DataReceivedEventArgs e)
        {
            Console.WriteLine($"界面收到：{e.Value}");
            throw new InvalidOperationException("界面处理数据失败");
        }

        private static void LogValue(object sender, DataReceivedEventArgs e)
        {
            Console.WriteLine($"日志收到：{e.Value}");
        }

        private static void PrintValue(double value)
        {
            Console.WriteLine($"回调收到数值：{value}");
        }

        public class DataReceivedEventArgs : EventArgs
        {
            public DateTime Time { get; set; }
            public double Value { get; set; }
        }

        public class PlcDevice
        {
            public event EventHandler<DataReceivedEventArgs> DataReceived;


            public async Task Run(CancellationToken ct)
            {
                Random random = new Random();

                for (int i = 0; i < 5; i++)
                {
                    await Task.Delay(300, ct);

                    var data = new DataReceivedEventArgs();
                    data.Time = DateTime.Now;
                    data.Value = random.Next(0, 100);

                    DataReceived?.Invoke(this, data);
                }
            }

            public async Task Run(Action<double> callback, CancellationToken ct)
            {
                Random random = new Random();

                for (int i = 0; i < 5; i++)
                {
                    await Task.Delay(300, ct);

                    double value = random.Next(0, 100);
                    callback(value);
                }
            }
        }
    }
}
