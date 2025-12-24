using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace FreeConsole{
    internal abstract class Program{
        private static Process? ChildProcess;
        
        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();

        private delegate bool ConsoleCtrlDelegate(CtrlType Type);
        
        private enum CtrlType {
            CTRL_C_EVENT        = 0,
            CTRL_BREAK_EVENT    = 1,
            CTRL_CLOSE_EVENT    = 2,
            CTRL_LOGOFF_EVENT   = 5,
            CTRL_SHUTDOWN_EVENT = 6
        }

        [DllImport("kernel32.dll")]
        private static extern bool SetConsoleCtrlHandler(ConsoleCtrlDelegate Handler, bool Add);
        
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

            SetConsoleCtrlHandler(ConsoleCloseHandler, true);
            
            ChildProcess = System.Diagnostics.Process.Start(new ProcessStartInfo{
                FileName = RealExePath,
                Arguments = string.Join(" ", Args),
                WorkingDirectory = WorkingDirectory,
                UseShellExecute = false
            })!;
            
            Console.WriteLine("Запущен процесс [" + ExeName + "]: " + ChildProcess.Id);

            ChildProcess.WaitForExit();
            
            Console.WriteLine("Процесс завершён!");
            return ChildProcess.ExitCode;
        }

        private static bool ConsoleCloseHandler(CtrlType Type){
            if(ChildProcess is { HasExited: false }){ try{ ChildProcess.Kill(); }catch{} }
            return false;
        }
    }
}