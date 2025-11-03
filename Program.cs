using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        string filePath = "output_async.txt";
        // Създаваме StreamWriter с асинхронна поддръжка
        using (StreamWriter writer = new StreamWriter(filePath, append: false,
        encoding: Encoding.UTF8))
        {
            var tasks = new Task[5];
            for (int i = 0; i < tasks.Length; i++)
            {
                int threadId = i; // Локална променлива, за да избегнем затваряне на променлива
            tasks[i] = Task.Run(async () =>
            {
                // Симулирай работа
                await Task.Delay(1000 + threadId * 200); // различно време за всяка задача
            string message = $"Задача {threadId} приключи работа в { DateTime.Now:HH: mm: ss.fff}";
            lock (writer) // Синхронизация, защото StreamWriter не е threadsafe
                {
                    writer.WriteLine(message);
                }
            });
            }
            // Изчакай всички задачи да приключат
            await Task.WhenAll(tasks);
        }
        Console.WriteLine("Всички задачи приключиха. Файлът е затворен.");
    }
}