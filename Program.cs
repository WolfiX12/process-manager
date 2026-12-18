using System.Diagnostics;

void L()
{
    foreach (var p in Process.GetProcesses().OrderBy(x => x.Id))
    {
        string r;
        try { r = p.PriorityClass.ToString(); } catch { r = "-"; }
        Console.WriteLine($"{p.Id}\t{p.ProcessName}\t{r}");
    }
}

var t = new System.Timers.Timer(10000);
t.Elapsed += (s, e) => L();
t.Start();
L();

while (true)
{
    var a = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (a.Length == 0) continue;
    try
    {
        switch (a[0])
        {
            case "info":
                var p = Process.GetProcessById(int.Parse(a[1]));
                Console.WriteLine($"{p.Id}\t{p.ProcessName}\t{p.PriorityClass}");
                break;
            case "start":
                Process.Start(a[1], string.Join(' ', a.Skip(2)));
                break;
            case "prio":
                Process.GetProcessById(int.Parse(a[1])).PriorityClass = Enum.Parse<ProcessPriorityClass>(a[2], true);
                break;
            case "kill":
                Process.GetProcessById(int.Parse(a[1])).Kill();
                break;
            case "exit":
                return;
        }
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
    }
}
