using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _1_5Task
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            FakeConnection connection = new FakeConnection();
            connection.Address = "PLC-01";

            try
            {
                using (connection)
                {
                    bool result = await RetryAsync(connection.ConnectAsync, 3, CancellationToken.None);
                    Console.WriteLine($"最终结果：{result}");
                }
            }
            catch (DeviceException ex)
            {
                Console.WriteLine($"配置错误：{ex.Message}");
            }
        }

        public class DeviceException : Exception
        {
            public DeviceException(string message) : base(message)
            {
            }

        }

        static async Task<T> RetryAsync<T>(Func<CancellationToken, Task<T>> action,int maxRetry,CancellationToken ct)
        {
            int retryCount = 0;
            int delayMs = 200;

            while (true)
            {
                ct.ThrowIfCancellationRequested();

                try
                {
                    return await action(ct);
                }
                catch (TimeoutException)
                {
                    if (retryCount >= maxRetry)
                    {
                        throw;
                    }

                    retryCount++;
                    Console.WriteLine($"连接超时，等待 {delayMs} 毫秒后进行第 {retryCount} 次重试");
                    await Task.Delay(delayMs, ct);

                    delayMs = Math.Min(delayMs * 2, 800);
                }
            }
        }

        public class FakeConnection : IDisposable
        {
            public FakeConnection()
            {
                Console.WriteLine("创建连接");
            }

            public void Dispose()
            {
                Console.WriteLine("释放连接");
            }

            private int attemptCount = 0;

            public string Address { get; set; } = string.Empty;

            public Task<bool> ConnectAsync(CancellationToken ct)
            {
                ct.ThrowIfCancellationRequested();

                attemptCount++;
                Console.WriteLine($"第 {attemptCount} 次尝试连接");

                if (string.IsNullOrWhiteSpace(Address))
                {
                    throw new DeviceException("设备地址没填，请先检查配置");
                }

                if (attemptCount <= 3)
                {
                    throw new TimeoutException("模拟第一次连接超时");
                }

                return Task.FromResult(true);
            }
        }
    }
}
