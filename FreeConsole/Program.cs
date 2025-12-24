using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace FreeConsole{
    internal abstract class Program{
        private const string Version = "1";
        
        private static Process? ChildProcess;
        
        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();
        
        [DllImport("kernel32.dll")]
        private static extern bool FreeConsole();

        public static int Main(string[] Args){
            AllocConsole();

            Console.WriteLine("БОЖЕ СПАСИБО WOOWZ11 ЗА FREECONSOLE!!! V." + Version);
            Console.WriteLine(":------------------------------------------------:");

            string ProxyExePath = System.Diagnostics.Process.GetCurrentProcess().MainModule!.FileName!;
            string WorkingDirectory = Path.GetDirectoryName(ProxyExePath)!;

            string SelfExeName = Path.GetFileName(ProxyExePath);

            const string Prefix = "FreeConsole-";

            if(!SelfExeName.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase)){
                Console.WriteLine("Имя exe не содержит \"" + Prefix + "\"!");
                Console.ReadKey();
                return -1;
            }

            string ExeName = SelfExeName.Substring(Prefix.Length);
            
            string RealExePath = Path.Combine(WorkingDirectory, ExeName);
            
            if(!File.Exists(RealExePath)){
                Console.WriteLine("Не найден проксируемый exe файл!");
                Console.ReadKey();
                return -1;
            }
            
            bool IsSteamGame = RealExePath.Contains("steamapps");

            Console.CancelKeyPress += (_, e) => { if(ChildProcess is { HasExited: false }){ ChildProcess.Kill(); } };
            
            ChildProcess = System.Diagnostics.Process.Start(new ProcessStartInfo{
                FileName = RealExePath,
                Arguments = string.Join(" ", Args),
                WorkingDirectory = WorkingDirectory,
                UseShellExecute = IsSteamGame
            })!;
            
            Console.WriteLine("Запущен процесс [" + ExeName + "]" + (IsSteamGame ? " (Steam)" : "") + ": " + ChildProcess.Id);

            ChildProcess.WaitForExit();
            
            Console.WriteLine("Процесс завершён!");
            FreeConsole();
            return ChildProcess.ExitCode;
        }
    }
}