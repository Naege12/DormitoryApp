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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void confirmButton_Click(object sender, EventArgs e)
        {
            if (checkedListBox.CheckedItems.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один пункт.");
            }

            if (roomTextBox.Text == "")
            { 
                MessageBox.Show("Введите номер комнаты!");
            }

            if (checkedListBox.CheckedItems.Count > 0 && roomTextBox.Text != "")
            {
                MessageBox.Show($"Данные успешно отправлены!");
            }
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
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
            // Уже на главной форме
            MessageBox.Show("Вы уже находитесь на главной форме.");
        }

        private void residentsFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ResidentsForm residentsForm = new ResidentsForm();
            residentsForm.Show();
            this.Hide();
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
