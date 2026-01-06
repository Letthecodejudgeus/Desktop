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
    public partial class Users : Form
    {
        public Users()
        {
            InitializeComponent();
            populate();//加载界面
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\mzs\Documents\WhiteBookShopDb.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");
        private void populate()
        {
            Con.Open();
            string query = "select*from UserTb1";//从货物表（以书库做代表）
            //数据的批量抓取
            SqlDataAdapter sda = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            UserDGV.DataSource = ds.Tables[0];
            Con.Close();
        }


        private void button1_Click(object sender, EventArgs e)
        {
          
            if (UnameTb.Text == "" || PhoneTb.Text == "" || AddTb.Text == "" || PassTb.Text == "" )
            {
                MessageBox.Show("信息缺失!");

            }
            else
            {
                try
                {
                    if (Con.State == ConnectionState.Closed)
                    {
                        Con.Open();
                    }
                    //Con.Open();
                    // string query = "insert into UserTb1 values('" + UnameTb.Text + "','" + PhoneTb.Text + "','" + AddTb.Text + "’,"+PassTb.Text +")";
                    string query = "insert into UserTb1(Uname,Uphone,UAdd,UPassword) values('" + UnameTb.Text + "','" + PhoneTb.Text + "','"+AddTb.Text+"','"+PassTb.Text+"')";
                    SqlCommand cmd = new SqlCommand(query, Con);//用数据库发送增删改查操作的sql语句
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("用户信息保存成功！！！");
                    Con.Close();
                    populate();//保存后刷新显示数据到数据网络
                    Reset();//重置文本输入框
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }
        private void Reset()
        {
            UnameTb.Text = "";
            PhoneTb.Text = "";
            AddTb.Text = "";
            PassTb.Text = "";
        }
        private void button5_Click(object sender, EventArgs e)//已经删除
        {
            Reset();
        }

        private void button4_Click(object sender, EventArgs e)//重置
        {
            Reset();
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("信息缺失!");

            }
            else
            {
                try
                {
                    Con.Open();
                   
                    string query = " delete from UserTb1 where UId='" + key + "'";
                    SqlCommand cmd = new SqlCommand(query, Con);//用数据库发送增删改查操作的sql语句
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("用户信息删除成功！！！");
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
        int key = 0;
        private void UserDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           UnameTb.Text = UserDGV.SelectedRows[0].Cells[1].Value.ToString();
            PhoneTb.Text =UserDGV.SelectedRows[0].Cells[2].Value.ToString();
            AddTb.Text= UserDGV.SelectedRows[0].Cells[3].Value.ToString();//点击名字实现数据传入各各框
            PassTb.Text = UserDGV.SelectedRows[0].Cells[4].Value.ToString();
            
            if (UnameTb.Text == "")
            {
                key = 0;

            }
            else
            {
                key = Convert.ToInt32(UserDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {

            if (UnameTb.Text == "" || PhoneTb.Text == "" || AddTb.Text == "" || PassTb.Text == "" )
            {
                MessageBox.Show("信息缺失!");

            }
            else
            {
                try
                {
                    Con.Open();
                    string query = "update UserTb1 set Uname ='" + UnameTb.Text + "',Uphone='" + PhoneTb.Text + "',UAdd='" +AddTb.Text + "',UPassword='" + PassTb.Text + "'where UId=" + key + "";
                    SqlCommand cmd = new SqlCommand(query, Con);//用数据库发送增删改查操作的sql语句
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("用户信息更新完成！！！");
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
            Goods obj = new Goods();
            obj.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
           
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

        private void label11_Click(object sender, EventArgs e)
        {
            @public obj = new @public();
            obj.Show();
            this.Hide();
        }
    }
}
