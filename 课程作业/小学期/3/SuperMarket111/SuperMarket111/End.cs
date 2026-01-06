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
    public partial class End : Form
    {
        SqlConnection connectionString = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\mzs\Documents\WhiteBookShopDb.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");
        SqlConnection Con = new SqlConnection(connectionString);
        //public class YourClassName // 替换为你的类名
        //{
        //    private SqlConnection Con;
        //    private SqlDataAdapter sda;
        //    private DataTable dt;
        //    private int selectedAnnId = -1;

        //    public YourClassName()
        //    {
        //        string connectionString = "Data Source=.;Initial Catalog=WhiteBookShop;Integrated Security=True";
        //        Con = new SqlConnection(connectionString);
        //    }
        //}
        SqlDataAdapter sda;
        DataTable dt;
        int selectedAnnId = -1; // 存储选中的公告ID
        

        public End()
        {
            InitializeComponent();
        }
        // 加载公告到 DataGridView（可带搜索条件）
        private void LoadAnnouncements(string searchKeyword = "")
        {
            string query = "SELECT AnnId AS ID, Title AS 标题, Content AS 内容, PublishDate AS 发布时间 FROM [End]";

            if (!string.IsNullOrEmpty(searchKeyword))
            {
                query += " WHERE Title LIKE '%' + @keyword + '%'";
            }

            using (SqlConnection Con = new SqlConnection(connectionString))
            {
                sda = new SqlDataAdapter(query, Con);
                if (!string.IsNullOrEmpty(searchKeyword))
                {
                    sda.SelectCommand.Parameters.AddWithValue("@keyword", searchKeyword);
                }

                dt = new DataTable();
                sda.Fill(dt);
                AnnDGV.DataSource = dt; // 绑定到 DataGridView 显示
            }
        }
        // 清空所有输入框和重置选中状态
        private void ClearFields()
        {
            TitleTb.Clear();
            ContentTb.Clear();
            PublishDTP.Value = DateTime.Now;
            selectedAnnId = -1;
        }
        private void End_Load(object sender, EventArgs e)
        {
            LoadAnnouncements(); // 加载公告列表
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTb.Text) || string.IsNullOrWhiteSpace(ContentTb.Text))
            {
                MessageBox.Show("请填写完整信息！");
                return;
            }

            string query = "INSERT INTO [End] (Title, Content, PublishDate) VALUES (@title, @content, @publishDate)";

            using (SqlConnection Con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.Parameters.AddWithValue("@title", TitleTb.Text);
                cmd.Parameters.AddWithValue("@content", ContentTb.Text);
                cmd.Parameters.AddWithValue("@publishDate", PublishDTP.Value);

                try
                {
                    Con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("公告添加成功！");
                    LoadAnnouncements(); // 刷新列表
                    ClearFields(); // 清空输入框
                }
                catch (Exception ex)
                {
                    MessageBox.Show("数据库错误：" + ex.Message);
                }
            }
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            if (selectedAnnId == -1)
            {
                MessageBox.Show("请选择要修改的公告！");
                return;
            }

            string query = "UPDATE [End] SET Title = @title, Content = @content, PublishDate = @publishDate WHERE AnnId = @id";

            using (SqlConnection Con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.Parameters.AddWithValue("@title", TitleTb.Text);
                cmd.Parameters.AddWithValue("@content", ContentTb.Text);
                cmd.Parameters.AddWithValue("@publishDate", PublishDTP.Value);
                cmd.Parameters.AddWithValue("@id", selectedAnnId);

                try
                {
                    Con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("公告更新成功！");
                    LoadAnnouncements(); // 刷新列表
                    ClearFields(); // 清空输入框
                }
                catch (Exception ex)
                {
                    MessageBox.Show("数据库错误：" + ex.Message);
                }
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (selectedAnnId == -1)
            {
                MessageBox.Show("请选择要删除的公告！");
                return;
            }

            DialogResult result = MessageBox.Show("确定要删除该公告吗？", "确认删除", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM [End] WHERE AnnId = @id";

                using (SqlConnection Con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.Parameters.AddWithValue("@id", selectedAnnId);

                    try
                    {
                        Con.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("公告删除成功！");
                        LoadAnnouncements(); // 刷新列表
                        ClearFields(); // 清空输入框
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("数据库错误：" + ex.Message);
                    }
                }
            }
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            LoadAnnouncements(SearchTb.Text.Trim()); // 带关键词搜索加载公告
        }

        private void AnnDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = AnnDGV.Rows[e.RowIndex];

                selectedAnnId = Convert.ToInt32(row.Cells["ID"].Value);
                TitleTb.Text = row.Cells["标题"].Value.ToString();
                ContentTb.Text = row.Cells["内容"].Value.ToString();
                PublishDTP.Value = Convert.ToDateTime(row.Cells["发布时间"].Value);
            }
        }
    }
}
