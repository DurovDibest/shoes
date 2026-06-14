using demodemodemo.DemoDBDataSetTableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demodemodemo
{
    public partial class Form1 : Form
    {

        public static class UserData
        {
            public static string Username { get; set; }
            public static string Role { get; set; }
            public static string IdUser { get; set; }
        }

        public Form1()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string login = loginTextBox.Text.Trim();

            string password = passwordTextBox.Text.Trim();

            var usertab = usersTableAdapter.GetData();

            for (int i = 0; i < usertab.Count; i++)
            {
                if (login == usertab.Rows[i]["Login"].ToString())
                {
                    if (password == usertab.Rows[i]["Password"].ToString())
                    {
                        string role = usertab.Rows[i]["Role"].ToString();
                        string username = usertab.Rows[i]["Username"].ToString();
                        UserData.IdUser = usertab.Rows[i]["IdUser"].ToString();
                        UserData.Username = username;
                        UserData.Role = role;
                        switch (role)
                        {
                            case "Администратор":
                                new Manager(username, "Администратор").Show();
                                this.Visible = false;
                                break;
                            case "Авторизированный клиент":
                                new User(username, "Авторизированный клиент").Show();
                                this.Visible = false;
                                break;
                            case "Менеджер":
                                new Manager(username, "Менеджер").Show();
                                this.Visible = false;
                                break;
                        }
                        return;
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Guest().Show();
            this.Visible = false;
        }

        private void usersBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.usersBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.demoDBDataSet);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "demoDBDataSet.Users". При необходимости она может быть перемещена или удалена.
            this.usersTableAdapter.Fill(this.demoDBDataSet.Users);

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked == true)
            {
                passwordTextBox.UseSystemPasswordChar = false;
            }
            else
            {
                passwordTextBox.UseSystemPasswordChar = true;
            }
        }
    }
}
