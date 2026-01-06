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
    public partial class Login : Form
    {
        private string checkcode; // 存储验证码
        private Random random = new Random(); // 随机数生成器
        public Login()
        {
            InitializeComponent();
            // 初始加载时生成验证码
            captcha();
        }
        /// <summary>
        /// 生成验证码字符串
        /// </summary>
        /// <param name="codeLen">验证码字符长度</param>
        /// <returns>返回验证码字符串</returns>
        /// <summary>
        /// 生成验证码字符串
        /// </summary>
        /// <param name="codeLen">验证码字符长度</param>
        /// <returns>返回验证码字符串</returns>
        private static string MakeCode(int codeLen)
        {
            if (codeLen < 1)
            {
                return string.Empty;
            }

            StringBuilder sbCheckCode = new StringBuilder();
            Random random = new Random(); // 在方法内部创建 Random 实例

            for (int index = 0; index < codeLen; index++)
            {
                if (random.Next(0, 2) == 0)
                {
                    // 数字
                    sbCheckCode.Append((char)('0' + random.Next(0, 10)));
                }
                else
                {
                    // 大写字母 A-Z
                    sbCheckCode.Append((char)('A' + random.Next(0, 26)));
                }
            }

            return sbCheckCode.ToString();
        }
        private void captcha()//生成验证码图片
        {
            int width = 120;
            int height = 50;

            Bitmap bmp = new Bitmap(width, height);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White); // 背景颜色

            // 字体与颜色数组
            string[] myfont = { "Arial", "Verdana", "Times New Roman" };
            Color[] mycolor = {
            Color.Red, Color.Blue, Color.Green,
            Color.Purple, Color.Orange, Color.Brown, Color.Black
        };
            // 生成4位验证码
            checkcode = MakeCode(4);

            // 绘制每个字符
            for (int i = 0; i < checkcode.Length; i++)
            {
                Point p = new Point(15 * i + random.Next(-3, 3), random.Next(-2, 2));
                Font font = new Font(myfont[random.Next(0, myfont.Length)], 16, FontStyle.Bold);
                Brush brush = new SolidBrush(mycolor[random.Next(0, mycolor.Length)]);
                g.DrawString(checkcode[i].ToString(), font, brush, p);
            }

            // 添加干扰线
            for (int i = 0; i < 20; i++)
            {
                Pen pen = new Pen(mycolor[random.Next(0, mycolor.Length)]);
                Point p1 = new Point(random.Next(0, width), random.Next(0, height));
                Point p2 = new Point(random.Next(0, width), random.Next(0, height));
                g.DrawLine(pen, p1, p2);
            }

            // 添加噪点
            for (int i = 0; i < 100; i++)
            {
                int x = random.Next(0, width);
                int y = random.Next(0, height);
                bmp.SetPixel(x, y, mycolor[random.Next(0, mycolor.Length)]);
            }

            // 更新 PictureBox 和 TextBox
            captchaPictureBox.Image = bmp;//改了
            yanzhen.Text = ""; // 清空输入框内容
        }
        //SqlConnection Con = new SqlConnection(@"");
        // 刷新验证码按钮的点击事件
        private void btnRefreshCaptcha_Click(object sender, EventArgs e)
        {
            captcha(); // 重新生成验证码
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\mzs\Documents\WhiteBookShopDb.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");
        private void label8_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        public static string UserName = "";//为显示用户名




        private void button1_Click(object sender, EventArgs e)
        {
            // 1. 验证码校验
            string userInput = yanzhen.Text.Trim().ToLower();
            if (userInput != checkcode.ToLower()) // checkcode 是全局变量，存储验证码
            {
                MessageBox.Show("验证码错误！");
                captcha(); // 刷新验证码
                return;
            }

            // 2. 用户名密码校验（使用参数化查询）
            try
            {
                Con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM UserTb1 WHERE UName = @username AND Upassword = @password", Con))
                {
                    cmd.Parameters.AddWithValue("@username", UNameTb.Text);
                    cmd.Parameters.AddWithValue("@password", UpassTb.Text);
                    int result = (int)cmd.ExecuteScalar();

                    if (result == 1)
                    {
                        UserName=UNameTb.Text;
                        Billing obj = new Billing();
                        obj.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("用户名或密码错误！！！");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("数据库错误：" + ex.Message);
            }
            finally
            {
                Con.Close();
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            AdminLogin obj= new AdminLogin();
            obj.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            captcha();
        }

        private void UNameTb_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
