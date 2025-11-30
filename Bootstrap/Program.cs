using System;
using CosmeticApp.WinForms;
using CosmeticApp.Presenter;

namespace CosmeticApp.Bootstrap
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Console.WriteLine("=== COSMETIC APP BOOTSTRAP ===");
            Console.WriteLine("1. Запуск WinForms приложения");
            Console.WriteLine("2. Запуск Console приложения");
            Console.Write("Выберите режим: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    LaunchWinFormsApp();
                    break;
                case "2":
                    LaunchConsoleApp();
                    break;
                default:
                    Console.WriteLine("Неверный выбор. Запуск WinForms...");
                    LaunchWinFormsApp();
                    break;
            }
        }

        private static void LaunchWinFormsApp()
        {
            // СНАЧАЛА получаем тип репозитория, ПОТОМ закрываем консоль
            string repositoryType = SelectRepositoryType();

            // Теперь закрываем консоль
            NativeMethods.FreeConsole();

            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

            var mainForm = new MainForm();
            var presenter = ApplicationRunner.CreateWinFormsPresenter(mainForm, repositoryType);

            System.Windows.Forms.Application.Run(mainForm);
        }

        private static void LaunchConsoleApp()
        {
            string repositoryType = SelectRepositoryType();
            var presenter = ApplicationRunner.CreateConsolePresenter(repositoryType);
            presenter.Run();
        }

        private static string SelectRepositoryType()
        {
            Console.WriteLine("\n=== ВЫБОР РЕПОЗИТОРИЯ ===");
            Console.WriteLine("1. Entity Framework");
            Console.WriteLine("2. Dapper");
            Console.Write("Выберите репозиторий: ");

            var choice = Console.ReadLine();
            return choice == "2" ? "Dapper" : "EntityFramework";
        }
    }

    internal static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("kernel32.dll")]
        public static extern bool AllocConsole();

        [System.Runtime.InteropServices.DllImport("kernel32.dll")]
        public static extern bool FreeConsole();
    }
}