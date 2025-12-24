using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace FreeConsole{
    internal class Program{
        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();
        
        public static int Main(string[] Args){
            AllocConsole();

            Console.WriteLine("БОЖЕ СПАСИБО WOOWZ11 ЗА FREECONSOLE!!!");
            Console.WriteLine("------------------------------------");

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

            using Process Process = System.Diagnostics.Process.Start(new ProcessStartInfo{
                FileName = RealExePath,
                Arguments = string.Join(" ", Args),
                WorkingDirectory = WorkingDirectory,
                UseShellExecute = false
            })!;
            
            Console.WriteLine("Запущен процесс [" + ExeName + "]: " + Process.Id);

            Process.WaitForExit();
            
            Console.WriteLine("Процесс завершён!");

            Console.ReadKey();
            return Process.ExitCode;
        }
    }
}