using Ninject;
using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using WpfView.ViewManager;
using ConsoleView;

namespace StartUp
{
    public static class Program
    {
        [DllImport("kernel32.dll")]
        private static extern IntPtr GetConsoleWindow();

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SwHide = 0;

        [STAThread]
        public static void Main()
        {
            using IKernel kernel = new StandardKernel(new AppNinjectModule());

            Console.WriteLine("=== Выберите представление для запуска ===");
            Console.WriteLine("1 - WPF (Оконный интерфейс)");
            Console.WriteLine("2 - Console (Консольный интерфейс)");
            Console.Write("Ваш выбор: ");

            var choice = Console.ReadLine();

            if (choice == "1")
            {
                var handle = GetConsoleWindow();
                if (handle != IntPtr.Zero) ShowWindow(handle, SwHide);

                var app = new Application();
                var viewManager = kernel.Get<IViewManager>();
                viewManager.Show(ViewType.Main);
                app.Run();
            }
            else if (choice == "2")
            {
                var consoleView = kernel.Get<ConsoleView.ConsoleView>();
                consoleView.RunAsync().GetAwaiter().GetResult();
            }
            else
            {
                Console.WriteLine("Неверный выбор. Завершение работы.");
            }
        }
    }
}
