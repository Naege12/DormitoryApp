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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        public int GetAccept(string login, string password)
        {
            string[][] auth = {
                new[] { "student", "student123", "1" },
                new[] { "admin", "admin123", "2" }
            };

            foreach (string[] lines in auth)
            {
                if (lines[0] == login && lines[1] == password)
                    return int.Parse(lines[2]);
            }

            return 0;
        }

        private void enterButton_Click(object sender, EventArgs e)
        {
            if (loginTextBox.Text == "" || passwordTextBox.Text == "")
            {
                MessageBox.Show("Please enter both login and password.");
                return;
            }
            switch (GetAccept(loginTextBox.Text, passwordTextBox.Text))
            {
                case 1:
                    MainForm mainForm = new MainForm();
                    mainForm.Show();
                    this.Hide();
                    break;
                case 2:
                    MainForm adminForm = new MainForm();
                    adminForm.Show();
                    this.Hide();
                    break;

                default:
                    MessageBox.Show("Invalid login or password.");
                    break;
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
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
            // Уже на форме авторизации
            MessageBox.Show("Вы уже находитесь на форме авторизации.");
        }

        private void mainFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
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
