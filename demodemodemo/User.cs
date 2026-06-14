using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace demodemodemo
{
    public partial class User : Form
    {
        public User(string username, string role)
        {
            InitializeComponent();
            label1.Text = username;
        }

        private void productsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.productsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.demoDBDataSet);

        }

        private void productsBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.productsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.demoDBDataSet);

        }

        private void User_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "demoDBDataSet.Products". При необходимости она может быть перемещена или удалена.
            this.productsTableAdapter.Fill(this.demoDBDataSet.Products);

        }

        private void productsBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            DataRowView row = productsBindingSource.Current as DataRowView;
            if (row != null)
            {
                string filename = row["Photo"].ToString();
                if (File.Exists(filename))
                pictureBox1.Image = Image.FromFile(filename);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            productsBindingSource.MoveFirst();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            productsBindingSource.MovePrevious();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            productsBindingSource.MoveNext();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            productsBindingSource.MoveLast();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
