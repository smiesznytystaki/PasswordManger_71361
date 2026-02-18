using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PasswordManager
{
    public partial class Form1 : Form
    {
        List<PasswordEntry> data = new List<PasswordEntry>();
        StorageService storage = new FileStorage();
        private int editingIndex = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            data = storage.Load();
            RefreshList();
            SetPlaceholder(txtUser, "Nazwa użytkownika");
            SetPasswordPlaceholder(txtPassword, "Hasło");
            btnUpdate.Enabled = false;
            listBox1.ClearSelected();
        }

        void RefreshList()
        {
            listBox1.Items.Clear();
            foreach (var p in data)
                listBox1.Items.Add(p.Username);
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex < 0) return;

            editingIndex = listBox1.SelectedIndex;
            var p = data[editingIndex];
            txtUser.Text = p.Username;
            txtPassword.Text = CryptoService.Decrypt(p.Password);
            btnAdd.Enabled = false;
            btnUpdate.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (editingIndex != -1) return;
            if (string.IsNullOrWhiteSpace(txtUser.Text) || txtUser.ForeColor == System.Drawing.Color.Gray) return;
            if (string.IsNullOrWhiteSpace(txtPassword.Text) || txtPassword.ForeColor == System.Drawing.Color.Gray) return;

            var entry = new UserEntry
            {
                Username = txtUser.Text,
                Password = CryptoService.Encrypt(txtPassword.Text)
            };

            data.Add(entry);
            storage.Save(data);
            RefreshList();
            ResetFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (editingIndex < 0) return;

            var p = data[editingIndex];
            p.Username = txtUser.Text;
            p.Password = CryptoService.Encrypt(txtPassword.Text);

            storage.Save(data);
            RefreshList();
            ResetFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex < 0) return;

            data.RemoveAt(listBox1.SelectedIndex);
            storage.Save(data);
            RefreshList();
            ResetFields();
        }

        private void ResetFields()
        {
            editingIndex = -1;
            txtUser.Text = "";
            txtPassword.Text = "";
            SetPlaceholder(txtUser, "Nazwa użytkownika");
            SetPasswordPlaceholder(txtPassword, "Hasło");
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            listBox1.ClearSelected();
        }

        private void SetPlaceholder(TextBox box, string text)
        {
            box.Text = text;
            box.ForeColor = System.Drawing.Color.Gray;

            box.Enter += (s, e) =>
            {
                if (box.ForeColor == System.Drawing.Color.Gray)
                {
                    box.Text = "";
                    box.ForeColor = System.Drawing.Color.Black;
                }
            };

            box.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(box.Text))
                {
                    box.Text = text;
                    box.ForeColor = System.Drawing.Color.Gray;
                }
            };
        }

        private void SetPasswordPlaceholder(TextBox box, string placeholder)
        {
            box.Text = placeholder;
            box.ForeColor = System.Drawing.Color.Gray;
            box.UseSystemPasswordChar = false;

            box.Enter += (s, e) =>
            {
                if (box.ForeColor == System.Drawing.Color.Gray)
                {
                    box.Text = "";
                    box.ForeColor = System.Drawing.Color.Black;
                    box.UseSystemPasswordChar = true;
                }
            };

            box.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(box.Text))
                {
                    box.Text = placeholder;
                    box.ForeColor = System.Drawing.Color.Gray;
                    box.UseSystemPasswordChar = false;
                }
            };
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar =
                !chkShowPassword.Checked &&
                txtPassword.ForeColor != System.Drawing.Color.Gray;
        }
    }
}