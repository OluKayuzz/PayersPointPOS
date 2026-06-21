using PayersPointPOS.BusinessLogic;
using PayersPointPOS.DataAccessLayer;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PayersPointPOS
{
    public partial class frmSupplies : Form
    {
        private bool NewRecord = true;
        private string RefId = string.Empty;
        private int PKId = 0;
        private readonly string Query = "SELECT Role_Privilege.RoleId, Roles.Name FROM Role_Privilege " +
                "INNER JOIN Roles ON Role_Privilege.RoleId = Roles.Id";
        string RolesQuery = "SELECT Roles.Id AS RoleId, Roles.Name AS Role, Roles.Description, " +
             "Roles.IsActive, Roles.AppComponentId, AppComponent.Name AS AppComponent, AppComponent.Id AS AppComponentId " +
             "FROM Roles INNER JOIN AppComponent ON Roles.AppComponentId = AppComponent.Id";
        private string TableName = "Supplies";
        private string AsignedRolesTableName = "Role_Privilege";
        private bool DOMValueChanged = false;
        private bool DOEValueChanged = false;
        
        public frmSupplies(Form parentForm)
        {
        Owner = parentForm;
            InitializeComponent();
        }

        private void GbtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FrmSupplies_Load(object sender, EventArgs e)
        {
            try
            {
                pnlGridView.Dock = DockStyle.Fill;

                pnlListing.Visible = false;
                if (!DBAccess.DataGridBinding(Query, dgvListing))
                {
                    MessageBox.Show("There's an error with data listing", "Contact system administrator", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    dgvListing.RowHeadersVisible = false;
                    dgvListing.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                    dgvListing.DefaultCellStyle.Font = new Font("Century Gothic", 10);
                    dgvListing.ColumnHeadersDefaultCellStyle.Font = new Font("Century Gothic", 10, FontStyle.Bold);
                    dgvListing.Columns[0].Width = 45;
                    dgvListing.Columns[1].Width = 60;
                    dgvListing.Columns[2].Width = 270;
                    dgvListing.Columns[3].Width = 100;
                    dgvListing.Columns[4].Width = 80;
                    dgvListing.Columns[5].Width = 120;
                    dgvListing.Columns[6].Width = 100;
                    dgvListing.Columns[7].Width = 100;
                    dgvListing.Columns[8].Width = 80;
                    //dgvListing.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
                }

                DBAccess.FillComboBox("Select Id, Name From Category Order By Name", "Name", "Id", cboCategory);
                DBAccess.FillComboBox("Select Id, Name From Products Order By State", "Name", "Id", cboProduct);
                DBAccess.FillComboBox("Select Id, Name From Manufacturers Order By Name", "Name", "Id", cboManufacturer);
                DBAccess.FillComboBox("Select Id, Name From Merchants Order By Name", "Name", "Id", cboMerchant);
                DBAccess.FillComboBox("Select Id, Name From Brand Order By Name", "Name", "Id", cboBrand);
                DBAccess.FillComboBox("Select Id, Name From Packaging Order By Name", "Name", "Id", cboPackaging);

                ClearControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Loading error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearControls()
        {
            txtItem.Clear();
            cboCategory.SelectedIndex = 0;
            cboProduct.SelectedIndex = 0;
            cboManufacturer.SelectedIndex = 0;
            cboMerchant.SelectedIndex = 0;
            //chkActive.Checked = false;
            cboBrand.SelectedIndex = 0;
            cboPackaging.SelectedIndex = 0;
            txtWeight.Clear();
            txtVolume.Clear();
            txtNAFDAC.Clear();
            txtCode.Clear();
            dtpDOM.Text = "";
            dtpDOE.Text = "";
        }

        private void gbtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (EntryValid())
                {
                    if (NewRecord)
                    {
                        string iQuery = "INSERT INTO " + TableName + " (ItemName, CategoryId, " +
                                "ProductId, ManufacturerId, MerchantId, BatchId, BrandId, PackagingId, Weight, " +
                                "Volume, NAFDAC_Reg_No, DOM, DOE, Code, ItemCost, ItemPrice, Sold, UserId, IsActive) " +
                                "VALUES ('', '" +
                                txtItem.Text.Trim().ToUpper() + "', '" +
                                Convert.ToInt32(cboCategory.SelectedValue) + "', '" +
                                Convert.ToInt32(cboProduct.SelectedValue) + ", " +
                                Convert.ToInt32(cboManufacturer.SelectedValue) + ", '" +
                                Convert.ToInt32(cboMerchant.SelectedValue) + ", '" +
                                //Convert.ToInt32(cboBatchId.SelectedValue) + ", '" +
                                Convert.ToInt32(cboBrand.SelectedValue) + "', '" +
                                Convert.ToInt32(cboPackaging.SelectedValue) + ", '" +
                                txtWeight.Text.Trim() + "', '" +
                                txtVolume.Text.Trim() + "', '" +
                                txtNAFDAC.Text.Trim().ToLower() + "', '" +
                                Utilities.ToSQLDateFormat(dtpDOM.Value.Date) + "', '" +
                                Utilities.ToSQLDateFormat(dtpDOE.Value.Date) + "', '" +
                                txtCode.Text.Trim().ToUpper() + "', " +
                                Convert.ToDecimal(txtItemCost.Text.Trim()) + ", " +
                                Convert.ToDecimal(txtItemPrice.Text.Trim()) + ", " + 
                                "0, " + 
                                Convert.ToInt32(Utilities.currentUserId) + ", " +
                                "1 " +
                                ")";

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
                        string uQuery = "UPDATE " + TableName +
                                " SET ItemName = '" + txtItem.Text.Trim().ToUpper() + "', " +
                                "CategoryId = " + Convert.ToInt32(cboCategory.SelectedValue) + ", " +
                                "ProductId = " + Convert.ToInt32(cboProduct.SelectedValue) + ", " +
                                "ManufacturerId = " + Convert.ToInt32(cboManufacturer.SelectedValue) + ", " +
                                "MerchantId = " + Convert.ToInt32(cboMerchant.SelectedValue) + ", " +
                                //"BatchId = " + Convert.ToInt32(cboBatch.SelectedValue) + ", " +
                                "BrandId = " + Convert.ToInt32(cboBrand.SelectedValue) + ", " +
                                "PackagingId = " + Convert.ToInt32(cboPackaging.SelectedValue) + ", " +
                                "Weight = '" + txtWeight.Text.Trim().ToUpper() + "', " +
                                "Volume = '" + txtVolume.Text.Trim().ToUpper() + "', " +
                                "NAFDAC_Reg_No = '" + txtNAFDAC.Text.Trim().ToUpper() + "', " +
                                "DOM = '" + Utilities.ToSQLDateFormat(dtpDOM.Value.Date) + "', " +
                                "DOE = '" + Utilities.ToSQLDateFormat(dtpDOE.Value.Date) + "' " +
                                "Code = '" + txtCode.Text.Trim().ToUpper() + "', " +
                                "ItemCost = " + Convert.ToDecimal(txtItemCost.Text.Trim()) + ", " +
                                "ItemPrice = " + Convert.ToDecimal(txtItemPrice.Text.Trim()) + " " +    
                                " WHERE RefId = '" + RefId + "'";

                        if (DBAccess.ExecuteQuery(uQuery))
                        {
                            MessageBox.Show("Record update successfully", "Update Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearControls();
                            NewRecord = true;
                            DOMValueChanged = false;
                            DOEValueChanged = false;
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

        private void gbtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(RefId == string.Empty))
                {
                    if (MessageBox.Show("Confirm record deletion", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (DBAccess.ExecuteQuery("DELETE FROM " + TableName + " WHERE RefId = '" + RefId + "'"))
                        {
                            MessageBox.Show("Record delete successful", "Delete Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //DBAccess.LoadLVRecord(Query, TableName, dgvListing, 4);
                            RefId = string.Empty;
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
                if (!Utilities.ValidString(txtItem.Text, "Item name", true)) return false;
                if (!Utilities.ValidCombo(cboCategory, "Category", true)) return false;
                if (!Utilities.ValidCombo(cboProduct, "Product type", true)) return false;
                if (!Utilities.ValidCombo(cboManufacturer, "Manufacturer", true)) return false;
                if (!Utilities.ValidCombo(cboMerchant, "Merchant", true)) return false;
                if (!Utilities.ValidCombo(cboBrand, "Product Brand", false)) return false;
                if (!Utilities.ValidCombo(cboPackaging, "Packaging type", true)) return false;
                if (!Utilities.ValidString(txtWeight.Text, "Weight", false)) return false;
                if (!Utilities.ValidString(txtVolume.Text, "Volume", false)) return false;
                if (!Utilities.ValidString(txtNAFDAC.Text, "NAFDAC number", true)) return false;
                if (!Utilities.ValidString(txtCode.Text, "Barcode/QR code", true)) return false;
                if (NewRecord && !DOMValueChanged)
                {
                    MessageBox.Show("A specific date of manufacture is required.", "Date validation", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                if (NewRecord && !DOEValueChanged)
                {
                    MessageBox.Show("A specific date of expiry is required.", "Date validation", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                if (!Utilities.ValidDecimal(txtItemCost.Text, "Item Cost", true)) return false;

                txtItem.Text = Utilities.RemoveApostrophe(txtItem.Text);
                txtWeight.Text = Utilities.RemoveApostrophe(txtWeight.Text);
                txtVolume.Text = Utilities.RemoveApostrophe(txtVolume.Text);
                txtNAFDAC.Text = Utilities.RemoveApostrophe(txtNAFDAC.Text);
                txtCode.Text = Utilities.RemoveApostrophe(txtCode.Text);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Record update unsuccessfully. Please contact App Administrator.", "Error: " + ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private void DgvListing_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvListing.SelectedRows.Count != 0)
                {
                    DataGridViewRow row = this.dgvListing.SelectedRows[0];
                    RefId = row.Cells["Id"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvListing_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (dgvListing.SelectedRows.Count != 0)
                {
                    DataGridViewRow row = this.dgvListing.SelectedRows[0];
                    RefId = row.Cells["Id"].Value.ToString();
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
                if (!pnlListing.Visible) return;

                if (!(RefId == string.Empty))
                {
                    string strQry = "SELECT " +
                                  " ItemName, " +
                                  " CategoryId, " +
                                  " ProductId, " +
                                  " ManufacturerId, " +
                                  " MerchantId, " +
                                  " BatchId, " +
                                  " BrandId, " +
                                  " PackagingId, " +
                                  " Weight, " +
                                  " Volume, " +
                                  " NAFDAC_Reg_No, " +
                                  " DOM, " +
                                  " DOE, " +
                                  " BarCode, " +
                                  " ItemCost, " +
                                  " ItemPrice " +
                                  "FROM " + TableName + " WHERE Id = '" + RefId + "'";
                    DataTable dt = new DataTable();
                    dt = DBAccess.FillDataTable(strQry, dt);

                    if (dt.Rows.Count > 0)
                    {
                        // Retrieve data to TextBoxes
                        txtItem.Text = dt.Rows[0]["ItemName"].ToString();
                        cboCategory.SelectedValue = int.Parse(dt.Rows[0]["CategortId"].ToString());
                        cboProduct.SelectedValue = int.Parse(dt.Rows[0]["ProductId"].ToString());
                        cboManufacturer.SelectedValue = int.Parse(dt.Rows[0]["ManufacturerId"].ToString());
                        cboMerchant.SelectedValue = int.Parse(dt.Rows[0]["MerchantId"].ToString());
                        //cboBatch.SelectedValue = int.Parse(dt.Rows[0]["BatchId"].ToString());
                        cboBrand.SelectedValue = int.Parse(dt.Rows[0]["BrandId"].ToString());
                        cboPackaging.SelectedValue = int.Parse(dt.Rows[0]["PackagingId"].ToString());
                        txtWeight.Text = dt.Rows[0]["Weight"].ToString();
                        txtVolume.Text = dt.Rows[0]["Volume"].ToString();
                        txtNAFDAC.Text = dt.Rows[0]["NAFDAC_Reg_No"].ToString();
                        dtpDOM.Value = Convert.ToDateTime(Utilities.ToAppDateFormat(Convert.ToDateTime(dt.Rows[0]["DOM"].ToString())));
                        dtpDOE.Value = Convert.ToDateTime(Utilities.ToAppDateFormat(Convert.ToDateTime(dt.Rows[0]["DOE"].ToString())));
                        txtCode.Text = dt.Rows[0]["BarCode"].ToString();
                        txtItemCost.Text = dt.Rows[0]["ItemCost"].ToString();
                        txtItemPrice.Text = dt.Rows[0]["ItemPrice"].ToString();

                        NewRecord = false;
                        lblUsernameAsteric.Visible = false;

                        //GbtnList_Click(sender, e);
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

    }
}
