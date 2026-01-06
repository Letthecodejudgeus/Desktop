using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperMarket111
{
    public partial class Upublic : Form
    {
        public Upublic()
        {
            InitializeComponent();
            populate();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\mzs\Documents\WhiteBookShopDb.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");
        //函数：用来把从数据库中查询到的信息显示在数据网格中
        private void populate()
        {
            Con.Open();
            string query = "select*from BookTb1";//从货物表（以书库做代表）
            //数据的批量抓取
            SqlDataAdapter sda = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            BookDGV.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void BookDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {
            Billing obj = new Billing();
            obj.Show();
            this.Hide();
        }

        private void BookDGV_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
