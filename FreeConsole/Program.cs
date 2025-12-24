using System;
using System.Runtime.InteropServices;

namespace FreeConsole{
    internal class Program{
        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();
        
        public static int Main(string[] Args){
            AllocConsole();

            Console.WriteLine("БОЖЕ СПАСИБО WOOWZ11 ЗА FREECONSOLE!!!");
            Console.WriteLine("------------------------------------");
            
            while(true){
                
            }

            return 0;
        }
    }
}