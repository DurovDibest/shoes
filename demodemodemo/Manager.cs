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
    public partial class Manager : Form
    {
        public Manager(string username, string role)
        {
            InitializeComponent();
            label3.Text = username;
            if (role == "Менеджер")
            {
                label2.Text = "Панель менеджера";
                button4.Visible = false;
            }
            if (role == "Администратор")
            {
                label2.Text = "Панель администратора";
            }
        }
        private DataTable originaldata;
        private string currentsort = "";
        private void productsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.productsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.demoDBDataSet);

        }

        private void Manager_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "demoDBDataSet.Products". При необходимости она может быть перемещена или удалена.
            this.productsTableAdapter.Fill(this.demoDBDataSet.Products);
            originaldata = productsTableAdapter.GetData();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            new Form1().Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            currentsort = "Count ASC";
            UpdateGridView();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            currentsort = "Count DESC";
            UpdateGridView();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void UpdateGridView()
        {
            DataView view = originaldata.DefaultView;
            string searchText = textBox1.Text.Trim();
            string filter = "";
            if (!string.IsNullOrEmpty(currentsort))
            {
                view.Sort = currentsort;
            }
            if (!string.IsNullOrEmpty(searchText))
            {
                filter = $"NameProducte LIKE '%{searchText}%'";
            }
            view.RowFilter = filter;
            productsDataGridView.DataSource = view;
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            UpdateGridView();
        }
    }
}
