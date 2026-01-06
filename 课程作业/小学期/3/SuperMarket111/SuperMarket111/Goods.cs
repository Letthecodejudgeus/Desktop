using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace SuperMarket111
{
    public partial class Goods : Form
    {
        public Goods()
        {
            InitializeComponent();
            //自动初始化
            populate();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\mzs\Documents\WhiteBookShopDb.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");
       //函数：用来把从数据库中查询到的信息显示在数据网格中
       private void populate()
        {
            Con.Open();
            string query = "select*from BookTb1";//从货物表（以书库做代表）
            //数据的批量抓取
            SqlDataAdapter sda = new SqlDataAdapter(query,Con);
            SqlCommandBuilder builder= new SqlCommandBuilder(sda); 
            var ds=new DataSet();
            sda.Fill(ds);
            BookDGV.DataSource = ds.Tables[0];
            Con.Close();
        }

        private void Filter()
        {
            Con.Open();
            string query = "select*from BookTb1 where BCat='"+CatCbSearchCb.SelectedItem.ToString()+"'";
            //数据的批量抓取
            SqlDataAdapter sda = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            BookDGV.DataSource = ds.Tables[0];
            Con.Close();
        }


        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void SaveBtn_Click(object sender, EventArgs e)//保存功能
        {
            
            if (BTitleTb.Text == "" || BautTb.Text == "" || QtyTb.Text == "" || PriceTb.Text == "" || BCatCb.SelectedIndex == -1)
            {
                MessageBox.Show("信息缺失!");

            }
            else
            {
                try
                {
                    Con.Open();
                    string query = "insert into BookTb1 values('" + BTitleTb.Text + "','" + BautTb.Text + "','" + BCatCb.SelectedItem.ToString() + "'," + QtyTb.Text + "," + PriceTb.Text + ")";
                    SqlCommand cmd = new SqlCommand(query,Con);//用数据库发送增删改查操作的sql语句
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("货物信息保存成功！！！");
                    Con.Close();
                    populate();
                    Reset();
                }
                catch(Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }

        }

        private void CatCbSearchCb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Filter();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            populate();
            CatCbSearchCb.SelectedIndex = -1;
        }
        private void Reset()//已有的内容全部设定为空
        {
            BTitleTb.Text = "";
            BautTb.Text = "";
            BCatCb.SelectedIndex = -1;
            QtyTb.Text = "";
            PriceTb.Text = "";
        }
        private void ResetBtn_Click(object sender, EventArgs e)
        {
            Reset();
            
        }
        //文本填入上方（单击文字将信息输入上方文本框）
        int key = 0;
        private void BookDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            BTitleTb.Text = BookDGV.SelectedRows[0].Cells[1].Value.ToString();
            BautTb.Text = BookDGV.SelectedRows[0].Cells[2].Value.ToString();
           BCatCb.SelectedItem=BookDGV.SelectedRows[0].Cells[3].Value.ToString();//点击名字实现数据传入各各框
            QtyTb.Text=BookDGV.SelectedRows[0].Cells[4].Value.ToString();
            PriceTb.Text=BookDGV.SelectedRows[0].Cells[5].Value.ToString();
            if (BTitleTb.Text == "")
            {
                key = 0;

            }
            else
            {
                key = Convert.ToInt32(BookDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)//删除功能
        {
            if (key==0)
            {
                MessageBox.Show("信息缺失!");

            }
            else
            {
                try
                {
                    Con.Open();
                    //" BookTb1 where BId='" + key + "'";
                    string query = " delete from BookTb1 where BId='" + key + "'";
                    SqlCommand cmd = new SqlCommand(query, Con);//用数据库发送增删改查操作的sql语句
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("货物信息删除成功！！！");
                    Con.Close();
                    populate();
                    Reset();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void EditBtn_Click(object sender, EventArgs e)//编辑功能类似于删除
        {
            if (BTitleTb.Text == "" || BautTb.Text == "" || QtyTb.Text == "" || PriceTb.Text == "" || BCatCb.SelectedIndex == -1)
            {
                MessageBox.Show("信息缺失!");

            }
            else
            {
                try
                {
                    Con.Open();
                    string query = "update BookTb1 set BTitle ='" + BTitleTb.Text + "',BAuthor='" + BautTb.Text + "',BCat='" + BCatCb.SelectedItem.ToString() + "',BQty=" + QtyTb.Text + ",BPrice=" + PriceTb.Text + "where BId=" + key + "";
                    SqlCommand cmd = new SqlCommand(query, Con);//用数据库发送增删改查操作的sql语句
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("货物信息更新完成！！！");
                    Con.Close();
                    populate();
                    Reset();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            obj.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
          
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Users obj = new Users();
            obj.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            DashBoard obj = new DashBoard();
            obj.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Goods_Load(object sender, EventArgs e)
        {

        }

        private void CatCbSearchCb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {
            @public obj = new @public();
            obj.Show();
            this.Hide();
        }
    }
}
