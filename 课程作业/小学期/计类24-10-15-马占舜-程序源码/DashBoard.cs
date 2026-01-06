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
    public partial class DashBoard : Form
    {
        public DashBoard()
        {
            InitializeComponent();
        }

        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\mzs\Documents\WhiteBookShopDb.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");

        private void label10_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            obj.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Goods obj = new Goods();
            obj.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
           
        }

        private void DashBoard_Load(object sender, EventArgs e)
        {
            Con.Open();
            SqlDataAdapter sda= new SqlDataAdapter("select sum(BQty)from BookTb1",Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            BookStockLbl.Text = dt.Rows[0][0].ToString();//库存量

            SqlDataAdapter sdal = new SqlDataAdapter("select sum(Amount)from BillTb1", Con);
            DataTable dtl = new DataTable();
            sdal.Fill(dtl);
            AmountLbl.Text = dtl.Rows[0][0].ToString();//金额

            SqlDataAdapter sda2 = new SqlDataAdapter("select Count(*)from UserTb1", Con);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
           UserTotalLbl.Text = dt2.Rows[0][0].ToString();//总用户数


            Con.Close();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void AmountLbl_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            End obj = new End();
            obj.Show();
            this.Hide();
        }
    }
}
