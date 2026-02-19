using System.Diagnostics;
using System.Threading.Channels;

class Program
{
    static void Main()
    {
        while (true)
        {
            var processes = ProcessList();
            Console.WriteLine();
            Console.WriteLine("Выбор команды:");
            Console.WriteLine("1. kill");
            Console.WriteLine("2. start");
            Console.WriteLine("3. info");
            Console.WriteLine("4. output");

            switch (CorrectInt("Выберите команду: ", 1, 4))
            {
                case 1:
                    {
                        Console.WriteLine();
                        KillProcess(processes);
                        Console.WriteLine();
                        Console.WriteLine("Нажмите enter...");
                        Console.ReadLine();
                        break;
                    }
                case 2:
                    {
                        Console.WriteLine();
                        StartProcess();
                        Console.WriteLine();
                        Console.WriteLine("Нажмите enter...");
                        Console.ReadLine();
                        break;
                    }
                case 3:
                    {
                        Console.WriteLine();
                        InfoProcess(processes);
                        Console.WriteLine();
                        Console.WriteLine("Нажмите enter...");
                        Console.ReadLine();
                        break;
                    }
                case 4:
                    {
                        Console.WriteLine();
                        OutputProcess();
                        Console.WriteLine();
                        Console.WriteLine("Нажмите enter...");
                        Console.ReadLine();
                        break;
                    }
            }
        }
    }

    static int CorrectInt(string abc, int min, int max)
    {
        bool isCorrect;
        int value;
        do
        {
            Console.Write(abc);
            isCorrect = int.TryParse(Console.ReadLine(), out value);
            if (!isCorrect || value < min || value > max)
            {
                Console.WriteLine("Некорректный ввод");
            }
        } while (!isCorrect || value < min || value > max);
        return value;
    }

    static List<Process> ProcessList()
    {
        Console.WriteLine("Список процессов:");
        var process = Process.GetProcesses().OrderBy(x => x.ProcessName).ToList();
        Console.WriteLine($"{"id",6} | {"Имя",-25} | {"Время запуска",-20} | {"Приоритет",-15}");
        foreach(var p in process)
        {
            string startTime;
            string prioritet;
            try
            {
                startTime = p.StartTime.ToString("HH:mm:ss");
            }
            catch
            {
                startTime = "-";
            }
            try
            {
                prioritet = p.PriorityClass.ToString();
            }
            catch
            {
                prioritet = "-"; 
            }
            Console.WriteLine($"{p.Id,6} | {p.ProcessName,-25} | {startTime,-20} | {prioritet,-15}");
        }
        return process;
    }

    static int SelectId(List<Process> processes)
    {
        while (true)
        {
            Console.WriteLine("Введите id процесса:");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                if (processes.Any(p => p.Id == id))
                    return id;
            }

            Console.WriteLine("Такого процесса нет!");
        }
    }

    static void KillProcess(List<Process> processes)
    {
        int id = SelectId(processes);
        var process = Process.GetProcessById(id);
        process.Kill();
    }

    static void StartProcess()
    {
        Console.Write("Введите путь к программе: ");
        string path = Console.ReadLine();
        Process.Start(path);
    }

    static void InfoProcess(List<Process> processes)
    {
        int id = SelectId(processes);
        var process = Process.GetProcessById(id);
        Console.WriteLine("Информация о процессе:");
        Console.WriteLine($"id: {process.Id}");
        Console.WriteLine($"Имя: {process.ProcessName}");
        Console.WriteLine($"Потоки: {process.Threads.Count}");
        Console.WriteLine($"Память: {process.WorkingSet64}");
    }

    static void OutputProcess()
    {
        Console.Write("Введите путь: ");
        string path = Console.ReadLine();
        var startInfo = new ProcessStartInfo
        {
            FileName = path,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        Process p = Process.Start(startInfo)!;
        while (!p.StandardOutput.EndOfStream)
        {
            string? line = p.StandardOutput.ReadLine();
            if (line == null) continue;

            Console.WriteLine(line);
        }
        p.WaitForExit();
    }
}
