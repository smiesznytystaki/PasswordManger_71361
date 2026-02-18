namespace PasswordManager
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.CheckBox chkShowPassword;

        private void InitializeComponent()
        {
            this.txtUser = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();

            this.txtUser.Location = new System.Drawing.Point(20, 20);
            this.txtUser.Size = new System.Drawing.Size(200, 22);

            this.txtPassword.Location = new System.Drawing.Point(20, 50);
            this.txtPassword.Size = new System.Drawing.Size(200, 22);

            this.listBox1.Location = new System.Drawing.Point(20, 90);
            this.listBox1.Size = new System.Drawing.Size(330, 120);
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);

            this.btnAdd.Location = new System.Drawing.Point(370, 20);
            this.btnAdd.Size = new System.Drawing.Size(75, 25);
            this.btnAdd.Text = "Dodaj";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnDelete.Location = new System.Drawing.Point(370, 50);
            this.btnDelete.Size = new System.Drawing.Size(75, 25);
            this.btnDelete.Text = "Usuń";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnUpdate.Location = new System.Drawing.Point(370, 80);
            this.btnUpdate.Size = new System.Drawing.Size(75, 25);
            this.btnUpdate.Text = "Edytuj";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.chkShowPassword.Location = new System.Drawing.Point(20, 220);
            this.chkShowPassword.Size = new System.Drawing.Size(120, 22);
            this.chkShowPassword.Text = "Pokaż hasło";
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);

            this.ClientSize = new System.Drawing.Size(470, 260);
            this.Controls.Add(this.txtUser);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.chkShowPassword);
            this.Name = "Form1";
            this.Text = "Menedżer haseł";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
