using PayersPointPOS.BusinessLogic;
using PayersPointPOS.DataAccessLayer;
using System;
using System.Data;
using System.Windows.Forms;

namespace PayersPointPOS
{
    public partial class frmLogin : Form
    {
        public bool Success { get; set; }
        public string User { get; set; }

        public frmLogin(Form parentForm)
        {
            Owner = parentForm;
            InitializeComponent();
        }

        private void GbtnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if(txtUsername.Text.Trim() != string.Empty && txtPassword.Text.Trim() != string.Empty)
                {
                    string Query = "SELECT * FROM [USER] WHERE [USERNAME] = '" + txtUsername.Text.Trim().ToUpper() + "' AND [PASSWORD] = '" + txtPassword.Text.Trim() + "' AND [ISACTIVE] = 1";
                    DataTable dt = new DataTable();
                    dt = DBAccess.FillDataTable(Query, dt);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        Success = true;
                        //MessageBox.Show("Login Successful.", "PayersPoint", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Username or password incorrect.", "PayersPoint", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Enter username or password.", "PayersPoint", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } catch (Exception ex)
            {
                MessageBox.Show("Exception " + ex);
            }
        }

        private void GbtnSubmit_Enter(object sender, EventArgs e)
        {
            GbtnSubmit_Click(sender, e);
        }

        private void TxtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GbtnSubmit_Click(sender, e);
            }
        }

        private void TxtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPassword.Focus();
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            lblProductName.Text = Utilities.ProductName;
        }
    }
}
