using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

using System.Security.Cryptography;

namespace StudentScore
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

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
            int number;
            StringBuilder sbCheckCode = new StringBuilder();
            Random random = new Random();

            for (int index = 0; index < codeLen; index++)
            {
                number = random.Next();

                if (number % 2 == 0)
                {
                    sbCheckCode.Append((char)('0' + (char)(number % 10))); //生成数字
                }
                else
                {
                    sbCheckCode.Append((char)('A' + (char)(number % 26))); //生成字母
                }
            }
            return sbCheckCode.ToString();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            label6.Text = MakeCode(5);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (label6.Text.ToLower() != txtCode.Text.ToLower())
            {
                MessageBox.Show("验证码错误！");
            }
            else
            {
                try
                {
                    DataSet ds = new DataSet();
                    DataBase db = new DataBase();
                    string sqlStr = "Select userPassword,userPurview from tbl_User where UserName = '" + txtUserName.Text.Trim() + "'";
                    ds = db.GetDataFromDB(sqlStr);                  
                   
                    if (ds.Tables[0].Rows[0].ItemArray[0].ToString() == txtUserPwd.Text.Trim())
                 
                    {
                        //Form1 ob_FrmMain = new Form1();
                        //ClassShared.userInfo[0] = txtUserName.Text.Trim();
                        //ClassShared.userInfo[1] = ds.Tables[0].Rows[0].ItemArray[1].ToString();
                        //ob_FrmMain.Show();
                        //this.Hide();
                        MessageBox.Show("登录成功！");
                    }
                    else
                    {
                        MessageBox.Show("用户名或密码错误，请重新输入！");
                        txtUserName.Text = "";
                        txtUserPwd.Text = "";
                        txtUserName.Focus();
                    }
                }
                catch
                {
                    MessageBox.Show("用户名或者密码错误", "错误");
                }
            }

        }
        //忘记密码
        private void label7_Click(object sender, EventArgs e)
        {
            
        }
        //登录注册按钮
        private void label8_Click(object sender, EventArgs e)
        {
          
        }
        //刷新验证码
        private void label6_Click(object sender, EventArgs e)
        {
            label6.Text = MakeCode(5);
        }
    }


}
