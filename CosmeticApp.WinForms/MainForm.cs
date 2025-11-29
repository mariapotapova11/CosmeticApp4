using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using CosmeticApp.Model;
using CosmeticApp.Shared;

namespace CosmeticApp.WinForms
{
    /// <summary>
    /// Главная форма приложения для работы с косметическими продуктами
    /// </summary>
    public partial class MainForm : Form, ICosmeticView
    {
        /// <summary>
        /// Событие запроса загрузки всех косметических продуктов
        /// </summary>
        public event EventHandler? LoadCosmeticsRequested;

        /// <summary>
        /// Событие выбора конкретного косметического продукта
        /// </summary>
        public event EventHandler<int>? CosmeticSelected;

        /// <summary>
        /// Событие запроса создания нового косметического продукта
        /// </summary>
        public event EventHandler<Cosmetic>? CosmeticCreateRequested;

        /// <summary>
        /// Событие запроса обновления существующего косметического продукта
        /// </summary>
        public event EventHandler<Cosmetic>? CosmeticUpdateRequested;

        /// <summary>
        /// Событие запроса удаления косметического продукта
        /// </summary>
        public event EventHandler<int>? CosmeticDeleteRequested;

        /// <summary>
        /// Событие фильтрации продуктов по бренду
        /// </summary>
        public event EventHandler<Brand>? FilterByBrandRequested;

        /// <summary>
        /// Событие фильтрации дорогих продуктов
        /// </summary>
        public event EventHandler<decimal>? FilterExpensiveRequested;

        /// <summary>
        /// Инициализирует новый экземпляр главной формы
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            InitializeDataGridView();
            ApplyPinkTheme();

            // Подписываемся на событие загрузки формы
            this.Load += MainForm_Load;
        }

        /// <summary>
        /// Применяет розовую цветовую тему к элементам формы
        /// </summary>
        private void ApplyPinkTheme()
        {
            // Основной фон формы
            this.BackColor = Color.FromArgb(255, 253, 245, 250);

            // Заголовок
            panelHeader.BackColor = Color.FromArgb(255, 219, 112, 147);
            labelHeader.ForeColor = Color.White;
            labelHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);

            // Основные кнопки
            buttonAdd.BackColor = Color.FromArgb(255, 255, 105, 180);
            buttonUpdate.BackColor = Color.FromArgb(255, 255, 128, 171);
            buttonDelete.BackColor = Color.FromArgb(255, 219, 112, 147);

            // Кнопки фильтрации
            Color filterButtonColor = Color.FromArgb(255, 255, 182, 193);
            buttonFind.BackColor = filterButtonColor;
            buttonShowByBrand.BackColor = filterButtonColor;
            buttonShowExpensive.BackColor = filterButtonColor;
            buttonShowAll.BackColor = filterButtonColor;

            // Стилизация всех кнопок
            var buttons = new[] {
                buttonAdd, buttonUpdate, buttonDelete,
                buttonFind, buttonShowByBrand, buttonShowExpensive, buttonShowAll
            };

            foreach (var button in buttons)
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.ForeColor = Color.White;
                button.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
                button.Cursor = Cursors.Hand;
            }
        }

        /// <summary>
        /// Инициализирует DataGridView для отображения косметических продуктов
        /// </summary>
        private void InitializeDataGridView()
        {
            // Настройка внешнего вида DataGridView
            dataGridViewCosmetics.AutoGenerateColumns = false;
            dataGridViewCosmetics.Columns.Clear();
            dataGridViewCosmetics.BackgroundColor = Color.FromArgb(255, 253, 245, 250);
            dataGridViewCosmetics.BorderStyle = BorderStyle.None;
            dataGridViewCosmetics.EnableHeadersVisualStyles = false;

            // Настройка столбцов
            dataGridViewCosmetics.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 50
            });
            dataGridViewCosmetics.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Название",
                DataPropertyName = "Name",
                Width = 150
            });
            dataGridViewCosmetics.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Бренд",
                DataPropertyName = "Brand",
                Width = 100
            });
            dataGridViewCosmetics.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Категория",
                DataPropertyName = "Category",
                Width = 120
            });
            dataGridViewCosmetics.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Цена",
                DataPropertyName = "Price",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" },
                Width = 80
            });
            dataGridViewCosmetics.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Срок годности",
                DataPropertyName = "ExpiryInMonths",
                Width = 120
            });

            // Настройка поведения
            dataGridViewCosmetics.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewCosmetics.ReadOnly = true;
            dataGridViewCosmetics.MultiSelect = false;
            dataGridViewCosmetics.AllowUserToAddRows = false;
            dataGridViewCosmetics.AllowUserToDeleteRows = false;
            dataGridViewCosmetics.AllowUserToResizeRows = false;
        }

        /// <summary>
        /// Отображает список косметических продуктов
        /// </summary>
        /// <param name="cosmetics">Коллекция косметических продуктов для отображения</param>
        public void DisplayCosmetics(IEnumerable<Cosmetic> cosmetics)
        {
            // Проверка на вызов из другого потока
            if (InvokeRequired)
            {
                Invoke(new Action<IEnumerable<Cosmetic>>(DisplayCosmetics), cosmetics);
                return;
            }

            var cosmeticsList = cosmetics?.ToList() ?? new List<Cosmetic>();
            dataGridViewCosmetics.DataSource = cosmeticsList;
            UpdateStatusBar(cosmeticsList.Count);
        }

        /// <summary>
        /// Отображает информационное сообщение для пользователя
        /// </summary>
        /// <param name="message">Текст сообщения</param>
        public void DisplayMessage(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(DisplayMessage), message);
                return;
            }

            MessageBox.Show(message, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Отображает сообщение об ошибке
        /// </summary>
        /// <param name="error">Текст ошибки</param>
        public void DisplayError(string error)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(DisplayError), error);
                return;
            }

            MessageBox.Show(error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// Очищает форму ввода данных
        /// </summary>
        public void ClearForm()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ClearForm));
                return;
            }

            dataGridViewCosmetics.ClearSelection();
        }

        /// <summary>
        /// Заполняет форму данными выбранного косметического продукта
        /// </summary>
        /// <param name="cosmetic">Косметический продукт для отображения в форме</param>
        public void PopulateForm(Cosmetic cosmetic)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<Cosmetic>(PopulateForm), cosmetic);
                return;
            }

            if (cosmetic != null)
            {
                // Выделяем найденный продукт в таблице
                foreach (DataGridViewRow row in dataGridViewCosmetics.Rows)
                {
                    if (row.DataBoundItem is Cosmetic rowCosmetic && rowCosmetic.Id == cosmetic.Id)
                    {
                        row.Selected = true;
                        dataGridViewCosmetics.FirstDisplayedScrollingRowIndex = row.Index;
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Обновляет информацию в статусной строке
        /// </summary>
        /// <param name="itemCount">Количество отображаемых записей</param>
        private void UpdateStatusBar(int itemCount)
        {
            statusLabel.Text = $"Записей: {itemCount}";
        }

        /// <summary>
        /// Обрабатывает событие загрузки формы
        /// </summary>
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Запрашиваем загрузку данных при запуске формы
            LoadCosmeticsRequested?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки добавления продукта
        /// </summary>
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditForm();
            if (addForm.ShowDialog() == DialogResult.OK && addForm.Cosmetic != null)
            {
                CosmeticCreateRequested?.Invoke(this, addForm.Cosmetic);
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки обновления продукта
        /// </summary>
        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewCosmetics.SelectedRows.Count == 0)
            {
                DisplayError("Выберите продукт для обновления.");
                return;
            }

            var selectedCosmetic = (Cosmetic)dataGridViewCosmetics.SelectedRows[0].DataBoundItem;
            var editForm = new AddEditForm(selectedCosmetic);
            if (editForm.ShowDialog() == DialogResult.OK && editForm.Cosmetic != null)
            {
                CosmeticUpdateRequested?.Invoke(this, editForm.Cosmetic);
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки удаления продукта
        /// </summary>
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewCosmetics.SelectedRows.Count == 0)
            {
                DisplayError("Выберите продукт для удаления.");
                return;
            }

            var selectedCosmetic = (Cosmetic)dataGridViewCosmetics.SelectedRows[0].DataBoundItem;
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить продукт '{selectedCosmetic.Name}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                CosmeticDeleteRequested?.Invoke(this, selectedCosmetic.Id);
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки поиска по ID
        /// </summary>
        private void buttonFind_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox("Введите ID продукта:", "Поиск по ID", "");
            if (int.TryParse(input, out int id))
            {
                CosmeticSelected?.Invoke(this, id);
            }
            else if (!string.IsNullOrEmpty(input))
            {
                DisplayError("Неверный формат ID. Введите целое число.");
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки показа всех продуктов
        /// </summary>
        private void buttonShowAll_Click(object sender, EventArgs e)
        {
            LoadCosmeticsRequested?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки фильтрации по бренду
        /// </summary>
        private void buttonShowByBrand_Click(object sender, EventArgs e)
        {
            var brands = Enum.GetValues(typeof(Brand)).Cast<Brand>().ToList();
            string brandList = string.Join("\n", brands.Select((b, i) => $"{i + 1}. {b}"));
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Выберите бренд:\n{brandList}",
                "Фильтр по бренду",
                "");

            if (int.TryParse(input, out int brandIndex) && brandIndex > 0 && brandIndex <= brands.Count)
            {
                Brand selectedBrand = brands[brandIndex - 1];
                FilterByBrandRequested?.Invoke(this, selectedBrand);
            }
            else if (!string.IsNullOrEmpty(input))
            {
                DisplayError("Неверный выбор бренда.");
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки фильтрации дорогих продуктов
        /// </summary>
        private void buttonShowExpensive_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox("Введите пороговую цену:", "Дорогие продукты", "1500");
            if (decimal.TryParse(input, out decimal threshold))
            {
                FilterExpensiveRequested?.Invoke(this, threshold);
            }
            else if (!string.IsNullOrEmpty(input))
            {
                DisplayError("Неверный формат цены.");
            }
        }

        /// <summary>
        /// Обрабатывает клик по заголовку формы
        /// </summary>
        private void labelHeader_Click(object sender, EventArgs e)
        {
            // Можно добавить дополнительную функциональность при клике на заголовок
        }

        /// <summary>
        /// Обрабатывает событие закрытия формы
        /// </summary>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Запрос подтверждения при закрытии формы
            var result = MessageBox.Show(
                "Вы уверены, что хотите выйти из приложения?",
                "Подтверждение выхода",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}