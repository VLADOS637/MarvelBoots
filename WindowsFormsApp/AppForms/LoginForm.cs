using System;
using System.Linq;
using System.Windows.Forms;
using MarvelBoots.Models;
using WindowsFormsApp;

namespace MarvelBoots.AppForms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBoxLogin.Text.Trim();
            if (string.IsNullOrWhiteSpace(login)) 
            {
                MessageBox.Show("Заполните Поле Логин!", "Ошибка При Заполнении!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                var _user = Program.context.Users.FirstOrDefault(u => u.Login == login);
                if (_user != null)
                {
                    MainForm mainForm = new MainForm(_user);
                    mainForm.ShowDialog();
                }
                else 
                {
                    MessageBox.Show("Такого Пользователя Не Существует!", "Ошибка При Заполнении!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBoxLogin.Clear();
                    return;
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message, "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            textBoxLogin.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.ShowDialog();
        }
    }
}
