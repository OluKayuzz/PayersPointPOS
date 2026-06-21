using PayersPointPOS.BusinessLogic;
using PayersPointPOS.DataAccessLayer;
using System;
using System.Windows.Forms;

namespace PayersPointPOS
{
    public partial class frmTax : Form
    {
        private bool NewRecord = true;
        private int RefId = 0;
        private string Query = "SELECT Id, Name, ShtName, Rate, Inclusive FROM Tax";
        private string TableName = "Tax";

        public frmTax(Form parentForm)
        {
            Owner = parentForm;
            InitializeComponent();
        }

        private void GbtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void FrmTax_Load(object sender, EventArgs e)
        {
            pnlList.Visible = false;
            lstvwListing.Columns.Add("Id", 50, HorizontalAlignment.Left);
            lstvwListing.Columns.Add("Tax", 150, HorizontalAlignment.Left);
            lstvwListing.Columns.Add("ShtName", 70, HorizontalAlignment.Left);
            lstvwListing.Columns.Add("Rate", 50, HorizontalAlignment.Right);
            lstvwListing.Columns.Add("Inclusive", 80, HorizontalAlignment.Left);
            lstvwListing.View = View.Details;
        }

        private void ClearControls()
        {
            txtTax.Clear();
            txtShortName.Clear();
            txtRate.Clear();
            chkInclusive.Checked = false;
        }

        private void GbtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (EntryValid())
                {
                    if (NewRecord)
                    {
                        string iQuery = "INSERT INTO " + TableName + " (Name, ShtName, Rate, Inclusive) VALUES ('" +
                                txtTax.Text.Trim().ToUpper() + "', '" +
                                txtShortName.Text.Trim().ToUpper() + "', " +
                                decimal.Parse(txtRate.Text.Trim()) + ", " +
                                Convert.ToInt32(chkInclusive.Checked) + ")";
                        if (DBAccess.ExecuteQuery(iQuery))
                        {
                            MessageBox.Show("Record creation successfully", "New Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearControls();
                        }
                        else
                        {
                            MessageBox.Show("Record creation unsuccessfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        string iQuery = "UPDATE " + TableName + " SET Name = '" +
                                txtTax.Text.Trim().ToUpper() + "', ShtName = '" +
                                txtShortName.Text.Trim().ToUpper() + "', Rate = " +
                                decimal.Parse(txtRate.Text.Trim()) + ", Inclusive = " +
                                Convert.ToInt32(chkInclusive.Checked) +
                                " WHERE Id = " + RefId;
                        if (DBAccess.ExecuteQuery(iQuery))
                        {
                            MessageBox.Show("Record update successfully", "Update Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearControls();
                            NewRecord = true;
                        }
                        else
                        {
                            MessageBox.Show("Record update unsuccessfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GbtnList_Click(object sender, EventArgs e)
        {
            try
            {
                if (!pnlList.Visible)
                {
                    pnlList.Location = pnlDefualt.Location;
                    gbtnList.Text = "Close List";
                    DBAccess.LoadLVRecord(Query, TableName, lstvwListing, 4);
                    RefId = 0;
                    pnlList.Visible = true;
                }
                else
                {
                    gbtnList.Text = "Show List";
                    pnlList.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LstvwListing_Click(object sender, EventArgs e)
        {
            if (lstvwListing.SelectedItems.Count > 0)
            {
                RefId = Convert.ToInt32(lstvwListing.SelectedItems[0].SubItems[0].Text);
            }
        }

        private void LstvwListing_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (lstvwListing.SelectedItems.Count > 0)
                {
                    RefId = Convert.ToInt32(lstvwListing.SelectedItems[0].SubItems[0].Text);
                    GbtnEdit_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GbtnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(RefId == 0))
                {
                    txtTax.Text = lstvwListing.SelectedItems[0].SubItems[1].Text;
                    txtShortName.Text = lstvwListing.SelectedItems[0].SubItems[2].Text;
                    txtRate.Text = lstvwListing.SelectedItems[0].SubItems[3].Text;
                    chkInclusive.Checked = bool.Parse(lstvwListing.SelectedItems[0].SubItems[4].Text);
                    NewRecord = false;

                    GbtnList_Click(sender, e);
                }
                else
                {
                    //MessageBox.Show("No record selected", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GbtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(RefId == 0))
                {
                    if (MessageBox.Show("Confirm record deletion", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (DBAccess.ExecuteQuery("DELETE FROM " + TableName + " WHERE Id = " + RefId))
                        {
                            MessageBox.Show("Record delete successful", "Delete Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DBAccess.LoadLVRecord(Query, TableName, lstvwListing, 4);
                            RefId = 0;
                        }
                        else
                        {
                            MessageBox.Show("Record delete unsuccessful", "Delete Record", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    //MessageBox.Show("No record selected", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool EntryValid()
        {
            try
            {
                if (!Utilities.ValidString(txtTax.Text, "Tax name", true)) return false;
                if (!Utilities.ValidString(txtShortName.Text, "Tax short name", true)) return false;
                if (!Utilities.ValidDecimal(txtRate.Text, "Tax rate", true)) return false;

                txtTax.Text = Utilities.RemoveApostrophe(txtTax.Text);
                txtShortName.Text = Utilities.RemoveApostrophe(txtShortName.Text);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Record update unsuccessfully. Please contact App Administrator.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        /*
        if (char.IsLetter(e.KeyChar) && char.IsControl(e.KKeyChar) && char.IsWhiteSpace(e.KeyChar))
            e.Handled = true;

        if (char.IsDigit(e.KeyChar) && char.IsControl(e.KKeyChar))
            e.Handled = true;

        if (char.IsDigit(e.KeyChar) && char.IsControl(e.KKeyChar) e.KeyChar != ".")
            e.Handled = true;

        private const int CS_DROPSHADOW = 0x00020000;
        private string numberRole = "MONEY";
        private void MakeAmount (string amountTxt)
        {
            decimal Change;
            txtAmount.Text = txtAmount.Text + amountTxt;
            if (txtAmount.Text.Lenght == 1)
            {
                txtAmount.Text = "0.0" + txtAmount.Text;
            }
            if (txtAmount.Text > 4)
            {
                Change = Convert.ToDecimal(txtAmount.Text) * 10;
                txtAmount.Text = Change.ToString("G29");
            }
        }

        private void gbtn1_Click(object sender, EventArgs e)
        {
            if (numberRole == "DIGIT")
            {
                txtAmount.Text = txtAmount.Text + "1";
            }
            else
                MakeAmount(gbtn1.Text);
        }
        */
    }
}
