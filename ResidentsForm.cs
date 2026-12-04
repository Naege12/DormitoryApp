using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DormitoryApp
{
    public partial class ResidentsForm : Form
    {
        // Класс данных жильца для BindingSource
        public class Resident
        {
            public int Id { get; set; }
            public string FullName { get; set; }
            public string Group { get; set; }
            public string Room { get; set; }
            public string Faculty { get; set; }
            public string Phone { get; set; }

            public Resident(int id, string fullName, string group, string room, string faculty, string phone)
            {
                Id = id;
                FullName = fullName;
                Group = group;
                Room = room;
                Faculty = faculty;
                Phone = phone;
            }
        }

        private BindingList<Resident> residentsList;

        public ResidentsForm()
        {
            InitializeComponent();
            LoadResidents();
        }

        private void LoadResidents()
        {
            residentsList = new BindingList<Resident>
            {
                new Resident(1, "Иванов Иван Петрович", "ИС-21", "101", "Информатика", "+7 (900) 111-22-33"),
                new Resident(2, "Петрова Анна Сергеевна", "ИС-21", "102", "Информатика", "+7 (900) 222-33-44"),
                new Resident(3, "Сидоров Дмитрий Алексеевич", "ПИ-22", "103", "Программирование", "+7 (900) 333-44-55"),
                new Resident(4, "Кузнецова Мария Владимировна", "ИС-22", "104", "Информатика", "+7 (900) 444-55-66"),
                new Resident(5, "Смирнов Алексей Николаевич", "МА-31", "201", "Математика", "+7 (900) 555-66-77"),
                new Resident(6, "Попова Елена Дмитриевна", "ПИ-21", "202", "Программирование", "+7 (900) 666-77-88"),
                new Resident(7, "Васильев Игорь Сергеевич", "ИС-31", "203", "Информатика", "+7 (900) 777-88-99"),
                new Resident(8, "Михайлова Ольга Павловна", "ЭК-21", "204", "Экономика", "+7 (900) 888-99-00"),
                new Resident(9, "Фёдоров Николай Иванович", "ИС-21", "301", "Информатика", "+7 (900) 999-00-11"),
                new Resident(10, "Морозова Татьяна Андреевна", "ПИ-22", "302", "Программирование", "+7 (900) 000-11-22"),
                new Resident(11, "Волков Сергей Владимирович", "МА-21", "303", "Математика", "+7 (900) 111-00-22"),
                new Resident(12, "Новикова Юлия Олеговна", "ИС-22", "304", "Информатика", "+7 (900) 222-11-33")
            };

            // Связываем BindingSource с данными и таблицей
            // (если конструктор формы не создал BindingSource — создаём его здесь)
            if (residentsBindingSource == null)
            {
                residentsBindingSource = new BindingSource();
            }
            residentsBindingSource.DataSource = residentsList;
            residentsDataGridView.DataSource = residentsBindingSource;

            // Русские заголовки столбцов
            if (residentsDataGridView.Columns["Id"] != null)
            {
                residentsDataGridView.Columns["Id"].HeaderText = "№";
                residentsDataGridView.Columns["FullName"].HeaderText = "ФИО";
                residentsDataGridView.Columns["Group"].HeaderText = "Группа";
                residentsDataGridView.Columns["Room"].HeaderText = "Комната";
                residentsDataGridView.Columns["Faculty"].HeaderText = "Факультет";
                residentsDataGridView.Columns["Phone"].HeaderText = "Телефон";
            }
        }

        // ===== Поиск по таблице =====
        private void searchButton_Click(object sender, EventArgs e)
        {
            FindInTable();
        }

        private void searchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            // Поиск по нажатию Enter
            if (e.KeyCode == Keys.Enter)
            {
                FindInTable();
            }
        }

        private void FindInTable()
        {
            string query = searchTextBox.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(query))
            {
                MessageBox.Show("Введите текст для поиска.", "Поиск",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                searchTextBox.Focus();
                return;
            }

            bool found = false;
            int foundRowIndex = -1;
            string foundText = "";

            // Сбрасываем предыдущую подсветку
            foreach (DataGridViewRow row in residentsDataGridView.Rows)
            {
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;
            }

            // Ищем по всем ячейкам строки (без учёта регистра)
            foreach (DataGridViewRow row in residentsDataGridView.Rows)
            {
                if (row.IsNewRow) continue;

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null &&
                        cell.Value.ToString().ToLower().Contains(query))
                    {
                        found = true;
                        foundRowIndex = row.Index;
                        foundText = cell.Value.ToString();
                        break;
                    }
                }
                if (found) break;
            }

            if (found)
            {
                // Подсвечиваем найденную строку
                DataGridViewRow foundRow = residentsDataGridView.Rows[foundRowIndex];
                foundRow.DefaultCellStyle.BackColor = Color.LightYellow;
                foundRow.DefaultCellStyle.ForeColor = Color.DarkRed;

                // Выделяем строку и прокручиваем к ней
                residentsDataGridView.ClearSelection();
                foundRow.Selected = true;
                residentsDataGridView.FirstDisplayedScrollingRowIndex = foundRowIndex;
                residentsDataGridView.CurrentCell = residentsDataGridView.Rows[foundRowIndex].Cells[0];

                // Синхронизируем BindingSource с найденной записью
                residentsBindingSource.Position = foundRowIndex;

                searchResultLabel.Text = $"Найдено в строке {foundRowIndex + 1}: «{foundText}»";
                searchResultLabel.ForeColor = Color.DarkGreen;
            }
            else
            {
                searchResultLabel.Text = $"По запросу «{searchTextBox.Text.Trim()}» ничего не найдено.";
                searchResultLabel.ForeColor = Color.DarkRed;
                MessageBox.Show($"По запросу «{searchTextBox.Text.Trim()}» ничего не найдено.",
                    "Поиск", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void resetSearchButton_Click(object sender, EventArgs e)
        {
            searchTextBox.Clear();
            searchResultLabel.Text = "";
            foreach (DataGridViewRow row in residentsDataGridView.Rows)
            {
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;
            }
            residentsDataGridView.ClearSelection();
            searchTextBox.Focus();
        }

        // ===== Меню: Файл =====
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ===== Меню: Формы (переходы) =====
        private void loginFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void mainFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
        }

        private void residentsFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Уже на форме таблицы
            MessageBox.Show("Вы уже находитесь на форме таблицы жильцов.");
        }

        // ===== Меню: Справка =====
        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HelpForm helpForm = new HelpForm();
            helpForm.ShowDialog(this);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutForm aboutForm = new AboutForm();
            aboutForm.ShowDialog(this);
        }
    }
}
