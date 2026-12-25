using CodeBreaker;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace VPProject
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using Form4 register = new Form4();
            register.ShowDialog();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            int? userId = Database.LoginUser(username, password);

            if (userId == null)
            {
                MessageBox.Show("Invalid username or password.");
                return;
            }

            MessageBox.Show($"Welcome, {username}!");

            txtPassword.Clear();

            using Form2 menu = new Form2();
            menu.UserId = userId.Value;
            menu.ShowDialog();
        }
    }
}
