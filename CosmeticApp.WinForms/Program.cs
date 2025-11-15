using System;
using System.Windows.Forms;
using Ninject;
using CosmeticApp.Logic;
using CosmeticApp.Presenter; 
using CosmeticApp.Shared;    


namespace CosmeticApp.WinForms
{
    /// <summary>
    /// Главный класс приложения, содержащий точку входа
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string selectedRepository = ShowRepositorySelection();

            var kernel = new StandardKernel(new Logic.RepositoryModule(selectedRepository));

            var logic = kernel.Get<ICosmeticLogic>();

            Application.Run(new MainForm(logic));
        }

        /// <summary>
        /// Отображает форму выбора репозитория и возвращает выбранный тип
        /// </summary>
        /// <returns>Тип выбранного репозитория</returns>
        private static string ShowRepositorySelection()
        {
            using (var form = new RepositorySelectionForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    return form.SelectedRepository;
                }
                return "EntityFramework";
            }
        }
    }
}