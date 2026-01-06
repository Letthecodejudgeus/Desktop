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
            LoadData();

        }
        private const string ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\mzs\Documents\WhiteBookShopDb.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        private void LoadData()
        {
            string query = "SELECT * FROM [End]"; // 从 End 表中读取数据
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                viewDGV.DataSource = dt; // 将 DataTable 绑定到 DataGridView
            }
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

        private void AnnDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
