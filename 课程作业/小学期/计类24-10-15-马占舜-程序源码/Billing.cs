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
    public partial class Billing : Form
    {
        public Billing()
        {
            InitializeComponent();
            populate();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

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
        //更新超市的库存含量
        private void UpdateBook()
        {
            int newQty=stock-Convert.ToInt32(QtyTb.Text);
            try
            {
                Con.Open();
                string query = "update BookTb1 set BQty=" + newQty + " where BId=" + key + "";
                SqlCommand cmd = new SqlCommand(query, Con);//用数据库发送增删改查操作的sql语句
                cmd.ExecuteNonQuery();
               // MessageBox.Show("货物信息更新完成！！！");
                Con.Close();
                populate();
                //Reset();
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }




        int n = 0;
        int GrdTotal = 0;//总额
        private void AddtoBillBtn_Click(object sender, EventArgs e)
        {
           
            if(QtyTb.Text==""||Convert.ToInt32(QtyTb.Text)>stock)
            {
                MessageBox.Show("您还未选择心仪的宝贝哦！！！");
            }
            else
            {
                //int total =Convert.ToInt32(QtyTb.Text)* Convert.ToInt32(PriceTb.Text);
                //DataGridView newRow = new DataGridView();
                // 计算总价
                int total = Convert.ToInt32(QtyTb.Text) * Convert.ToInt32(PriceTb.Text);

                // 创建一个新的 DataGridViewRow 实例
                DataGridViewRow newRow = new DataGridViewRow();

                // 为新行创建单元格（与 BillDGV 的列数相匹配）
                newRow.CreateCells(BillDGV);

                // 设置新行各单元格的值
                newRow.Cells[0].Value = n + 1;           // 第一列设置为 n+1
                newRow.Cells[1].Value = BTitleTb.Text;   // 第二列设置为 BTitleTb 的文本值
                newRow.Cells[2].Value = PriceTb.Text;      // 第三列设置为 QtyTb 的文本值
                newRow.Cells[3].Value = QtyTb.Text;    // 第四列设置为 PriceTb 的文本值
                newRow.Cells[4].Value = total;           // 第五列设置为计算出的总价

                // 将新行添加到 BillDGV 中
                BillDGV.Rows.Add(newRow);
                n++;
                UpdateBook();
                GrdTotal = GrdTotal + total;
                TotalLbl.Text = GrdTotal + "元";
            }

        }
        int key = 0;//定义函数变量（表格事件）
        int stock = 0;//库存变量

        private void BookDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            BTitleTb.Text = BookDGV.SelectedRows[0].Cells[1].Value.ToString();
            //BautTb.Text = BookDGV.SelectedRows[0].Cells[2].Value.ToString();
            //BCatCb.SelectedItem = BookDGV.SelectedRows[0].Cells[3].Value.ToString();//点击名字实现数据传入各各框
            // QtyTb.Text = BookDGV.SelectedRows[0].Cells[4].Value.ToString();
            QtyTb.Text = "";
            PriceTb.Text = BookDGV.SelectedRows[0].Cells[5].Value.ToString();
            if (BTitleTb.Text == "")
            {
                key = 0;
                stock = 0;
            }
            else
            {
                key = Convert.ToInt32(BookDGV.SelectedRows[0].Cells[0].Value.ToString());
                stock= Convert.ToInt32(BookDGV.SelectedRows[0].Cells[4].Value.ToString());
            }
        }
        private void Reset()
        {
            BTitleTb.Text = "";
            QtyTb.Text = "";
            PriceTb.Text = "";

        }
        private void ResetBtn_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void PrintBtn_Click(object sender, EventArgs e)//打印
        {
            
            if (BillDGV.Rows[0].Cells[0].Value==null)
            {
                MessageBox.Show("您还未选择宝贝哦!");

            }
            else
            {
                
                try
                {
                    Con.Open();
                    string query = "insert into BillTb1 values('" + UserNameLbl.Text+ "'," + GrdTotal+ ")";
                    SqlCommand cmd = new SqlCommand(query, Con);//用数据库发送增删改查操作的sql语句
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("订单信息保存成功！！！");
                    Con.Close();
                
                //populate();
                   // Reset();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
                printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("pprnm", 285, 600);
                if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
                {
                    printDocument1.Print();
                }
            }
        }
        int prodid, prodqty, prodprice, tottal, pos = 60;

        private void label8_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Upublic obj = new Upublic();
            obj.Show();
            this.Hide();
        }
        private void ClearCart()//清空函数
        {
            // 清空 DataGridView 中的所有行
            BillDGV.Rows.Clear();

            // 重置计数器 n
            n = 0;

            // 重置总金额 GrdTotal
            GrdTotal = 0;

            // 更新显示总金额的标签
            TotalLbl.Text = "0元";

            // 清空其他可能关联的商品信息输入框
            BTitleTb.Clear();
            PriceTb.Clear();
            QtyTb.Clear();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ClearCart();
            MessageBox.Show("购物车已清空！");

        }

        private void UserNameLbl_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            obj.Show();
            this.Hide();
        }

        private void Billing_Load(object sender, EventArgs e)
        {
            UserNameLbl.Text = Login.UserName;
        }

        string prodname;
        //打印订单
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString("小白超市", new Font("幼圆", 8, FontStyle.Bold), Brushes.Red, new Point(80));
            e.Graphics.DrawString("编号 产品 价格 数量 总计", new Font("幼圆", 10, FontStyle.Bold), Brushes.Red, new Point(26, 40));
            foreach (DataGridViewRow row in BillDGV.Rows) 
            {
                prodid = Convert.ToInt32(row.Cells["Column7"].Value);//对应表格的每一列
                    prodname=""+row.Cells["Column8"].Value;
                prodprice = Convert.ToInt32(row.Cells["Column9"].Value);
                prodqty = Convert.ToInt32(row.Cells["Column10"].Value);
                tottal= Convert.ToInt32(row.Cells["Column11"].Value);
                e.Graphics.DrawString(""+prodid,new Font("幼圆",8,FontStyle.Bold),Brushes.Blue,new Point(26, pos));
                e.Graphics.DrawString("" +prodname, new Font("幼圆", 8, FontStyle.Bold), Brushes.Blue, new Point(45, pos));
                e.Graphics.DrawString("" +prodprice, new Font("幼圆", 8, FontStyle.Bold), Brushes.Blue, new Point(120, pos));
                e.Graphics.DrawString("" +prodqty, new Font("幼圆", 8, FontStyle.Bold), Brushes.Blue, new Point(170, pos));
                e.Graphics.DrawString("" +tottal, new Font("幼圆", 8, FontStyle.Bold), Brushes.Blue, new Point(170, pos));
                pos = pos + 20;
            }
            e.Graphics.DrawString("订单总额:$"+ GrdTotal, new Font("幼圆", 12, FontStyle.Bold), Brushes.Crimson, new Point(60, pos+50));
            e.Graphics.DrawString("********小白超市********", new Font("幼圆", 10, FontStyle.Bold), Brushes.Crimson, new Point(40, pos + 85));
          BillDGV.Rows.Clear();
    BillDGV.Refresh();
    pos = 100;
    GrdTotal = 0;

        }
        


    }
}
