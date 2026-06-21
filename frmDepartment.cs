using PayersPointPOS.BusinessLogic;
using PayersPointPOS.DataAccessLayer;
using System;
using System.Windows.Forms;

namespace PayersPointPOS
{
    public partial class frmDepartment : Form
    {
        private bool NewRecord = true;
        private int RefId = 0;
        private string Query = "SELECT Id, Name, Description FROM Department";
        private string TableName = "Department";

        public frmDepartment(Form parentForm)
        {
            Owner = parentForm;
            InitializeComponent();
        }

        private void GbtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FrmDepartment_Load(object sender, EventArgs e)
        {
            pnlList.Visible = false;
            lstvwListing.Columns.Add("Id", 50, HorizontalAlignment.Center);
            lstvwListing.Columns.Add("Department", 120, HorizontalAlignment.Left);
            lstvwListing.Columns.Add("Description", 250, HorizontalAlignment.Left);
            lstvwListing.View = View.Details;
        }

        private void ClearControls()
        {
            txtName.Clear();
            txtDescription.Clear();
        }

        private void GbtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (EntryValid())
                {
                    if (NewRecord)
                    {
                        string iQuery = "INSERT INTO " + TableName + " (Name, Description) VALUES ('" +
                                txtName.Text.Trim().ToUpper() + "', '" +
                                txtDescription.Text.Trim().ToUpper() + "')";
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
                                txtName.Text.Trim().ToUpper() + "', Description = '" +
                                txtDescription.Text.Trim().ToUpper() + 
                                "' WHERE Id = " + RefId;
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
                    DBAccess.LoadLVRecord(Query, TableName, lstvwListing, 2);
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
                    txtName.Text = lstvwListing.SelectedItems[0].SubItems[1].Text;
                    txtDescription.Text = lstvwListing.SelectedItems[0].SubItems[2].Text;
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
                if (!Utilities.ValidString(txtName.Text, "Depatment's name", true)) return false;
                if (!Utilities.ValidString(txtDescription.Text, "DDepartment description")) return false;

                txtName.Text = Utilities.RemoveApostrophe(txtName.Text);
                txtDescription.Text = Utilities.RemoveApostrophe(txtDescription.Text);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Record update unsuccessfully. Please contact App Administrator.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
    }
}
