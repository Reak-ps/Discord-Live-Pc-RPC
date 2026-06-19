using System;
using System.Diagnostics;
using DiscordRPC;

string clientID = "";

if (File.Exists("id.txt"))
{
    clientID = File.ReadAllText("id.txt");
}
else
{
    Console.WriteLine("ID not found, Please type your Discord Bot ID:");
    clientID = Console.ReadLine();
    File.WriteAllText("id.txt", clientID);
}


DiscordRpcClient client = new DiscordRpcClient(clientID);

client.Initialize();
PerformanceCounter cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
PerformanceCounter memoryCounter = new PerformanceCounter("Memory", "Available MBytes");

cpuCounter.NextValue();
Console.WriteLine("Status sent to Discord!");

while (true)
{
    long totalRamMB = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1048576;
    long freeRamMB = (long)memoryCounter.NextValue();
    long usedRamMB = totalRamMB - freeRamMB;
    long usedRamGB = usedRamMB / 1024;
    long totalRamGB = (long)Math.Ceiling(totalRamMB / 1024.0);
    
    System.Threading.Thread.Sleep(2500);
    client.SetPresence(new RichPresence()
    {
        
        Details = $"CPU: {(int)cpuCounter.NextValue()}%",
        State = $"RAM: {usedRamGB}GB / {totalRamGB}GB",
        Assets = new Assets()
        {
            LargeImageKey = "https://cdn-icons-png.flaticon.com/256/4703/4703487.png", 
            LargeImageText = "Live Specs" 
        }
    });
    
}