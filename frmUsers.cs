using PayersPointPOS.BusinessLogic;
using PayersPointPOS.DataAccessLayer;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PayersPointPOS
{
    public partial class frmUsers : Form
    {
        private bool NewRecord = true;
        private string RefId = "";
        private readonly string Query = "SELECT Users.Id, " +
                        "Users.FullName, Users.RegDate, Gender.Name AS Gender, " +
                        "Users.ContactNumber, Department.Name " +
                        "AS Department, [Privileges].Name AS Privilege, Users.IsActive FROM " +
                        "Users INNER JOIN Gender ON Users.GenderId = Gender.Id " +
                        "INNER JOIN Department ON Users.DepartmentId = Department.Id INNER JOIN " +
                        "[Privileges] ON Users.PrivilegeId = [Privileges].Id";
        private string TableName = "Users";
        private bool DOBValueChanged = false;
        //private DataTable dataTable = new DataTable();

        public frmUsers(Form parentForm)
        {
            Owner = parentForm;
            InitializeComponent();
        }

        private void GbtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void FrmUsers_Load(object sender, EventArgs e)
        {
            try
            {
                pnlList.Visible = false;
                if (!DBAccess.DataGridBinding(Query, dgvListing))
                {
                    MessageBox.Show("There's an error with data listing", "Contact system administrator", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    dgvListing.RowHeadersVisible = false;
                    dgvListing.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    //dgvListing.RowsAdded += (s, args) => { dgvListing.Rows[args.RowIndex].HeaderCell.Value = (args.RowIndex + 1).ToString(); };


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

                /*
                cboGender.DisplayMember = "DisplayMemberProperty";
                cboGender.ValueMember = "ValueMemberProperty";

                cboGender.Items.Add(new { DisplayMemberProperty = "--Select--", ValueMemberProperty = 0 });
                cboGender.Items.Add(new { DisplayMemberProperty = "Male", ValueMemberProperty = 1 });
                cboGender.Items.Add(new { DisplayMemberProperty = "Female", ValueMemberProperty = 2 });
                */

                DBAccess.FillComboBox("Select Id, Name From Gender", "Name", "Id", cboGender);
                DBAccess.FillComboBox("Select Code, State From State Order By State", "State", "Code", cboStateOrigin);
                DBAccess.FillComboBox("Select Id, Name From Department Order By Name", "Name", "Id", cboDepartment);
                DBAccess.FillComboBox("Select Id, Name From Privileges Order By Name", "Name", "Id", cboPrivileges);
                ClearControls();
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Loading error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearControls()
        {
            try
            {
                lblFullname.Text = "";
                txtUsername.Clear();
                txtSurname.Clear();
                txtFirstName.Clear();
                txtOthername.Clear();
                cboGender.SelectedIndex = 0;
                dtpDOB.Text = "";
                DOBValueChanged = false;
                txtContactNumber.Clear();
                txtResidentialAddress.Clear();
                txtEmail.Clear();
                cboStateOrigin.SelectedIndex = 0;
                cboLGAx.SelectedIndex = 0;
                cboDepartment.SelectedIndex = 0;
                cboPrivileges.SelectedIndex = 0;

                chkSuspendAccount.Checked = false;

                /*////////Useful script to put picture into db from a picturebox/////////////
                string strQry = "Update SysOptions Set EmptyFrame  = (@Data)";

                //Convert picPhotgraph and picFingerPrint images to array of bytes 
                //A stream will be used to contain the picturebox images bytes
                MemoryStream streamPic = new MemoryStream();

                //Save the images to byte in the object's "streams"
                if (ptbUserPicture.Image != null) ptbUserPicture.Image.Save(streamPic, System.Drawing.Imaging.ImageFormat.Jpeg);

                //Transfer the bytes of the array to the pic which is also kind of bytes[]
                byte[] pic = streamPic.ToArray();

                if (DBAccess.ExecuteQueryPic(strQry, pic))
                {

                }
                *////////////////////////////////////////////////////////////////////////////

                string strQry = "Select BlankPerson From SysOptions";
                DataTable dt = new DataTable();
                dt = DBAccess.FillDataTable(strQry, dt);

                if (dt.Rows.Count > 0)
                {
                    byte[] imageData = (byte[])dt.Rows[0]["BlankPerson"];
                    MemoryStream ms = new MemoryStream(imageData);
                    ptbUserPicture.Image = null;
                    ptbUserPicture.Image = Image.FromStream(ms);
                }
            }catch(Exception ex)
            {
                MessageBox.Show("Exception: " + ex.Message);
            }
        }

        private void GbtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (EntryValid())
                {
                    if (NewRecord)
                    {
                        if (DBAccess.IsDuplicate("SELECT * FROM USERS WHERE Username = '" + txtUsername.Text.Trim().ToUpper() + "'"))
                        {
                            MessageBox.Show("Username already exist.", "Duplication", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        string iQuery = "INSERT INTO " + TableName + " (StaffId, Surname, Firstname, Othername, " +
                                "GenderId, DOB, ContactNumber, ResidentialAddress, Email, StateID, LGAID, " +
                                "DepartmentId, PrivilegeId, Username, Password, IsActive, PictureImg) " +
                                "VALUES ('', '" +
                                txtSurname.Text.Trim().ToUpper() + "', '" +
                                txtFirstName.Text.Trim().ToUpper() + "', '" +
                                txtOthername.Text.Trim() + "', '" +
                                cboGender.SelectedValue.ToString() + "', '" +
                                Utilities.ToSQLDateFormat(dtpDOB.Value.Date) + "', '" +
                                txtContactNumber.Text.Trim() + "', '" +
                                txtResidentialAddress.Text.Trim().ToUpper() + "', '" +
                                txtEmail.Text.Trim().ToLower() + "', " +
                                cboStateOrigin.SelectedValue.ToString() + ", " +
                                cboLGAx.SelectedValue.ToString() + ", " +
                                Convert.ToInt32(cboDepartment.SelectedValue) + ", " +
                                Convert.ToInt32(cboPrivileges.SelectedValue) + ", '" +
                                txtUsername.Text.Trim().ToUpper() + "', '" +
                                txtSurname.Text.Trim().ToUpper() + "', " +
                                Convert.ToInt32(chkSuspendAccount.Checked) + ", (@Data))";

                        //Convert picPhotgraph and picFingerPrint images to array of bytes 
                        //A stream will be used to contain the picturebox images bytes
                        MemoryStream streamPic = new MemoryStream();

                        //Save the images to byte in the object's "streams"
                        if (ptbUserPicture.Image != null) ptbUserPicture.Image.Save(streamPic, System.Drawing.Imaging.ImageFormat.Jpeg);

                        //Transfer the bytes of the array to the pic which is also kind of bytes[]
                        byte[] pic = streamPic.ToArray();

                        if (DBAccess.ExecuteQueryPic(iQuery, pic))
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
                                " SET Surname = '" + txtSurname.Text.Trim().ToUpper() + "', " +
                                "Firstname = '" + txtFirstName.Text.Trim().ToUpper() + "', " +
                                "Othername = '" + txtOthername.Text.Trim() + "', " +
                                "GenderId = '" + cboGender.SelectedValue.ToString() + "', " +
                                "DOB = '" + Utilities.ToSQLDateFormat(dtpDOB.Value.Date) + "', " +
                                "ContactNumber = '" + txtContactNumber.Text.Trim() + "', " +
                                "ResidentialAddress = '" + txtResidentialAddress.Text.Trim().ToUpper() + "', " +
                                "Email = '" + txtEmail.Text.Trim().ToLower() + "', " +
                                "StateID = '" + cboStateOrigin.SelectedValue.ToString() + "', " +
                                "LGAID = '" + cboLGAx.SelectedValue.ToString() + "', " +
                                "DepartmentId = " + cboDepartment.SelectedValue + ", " +
                                "PrivilegeId = " + cboPrivileges.SelectedValue + ", " +
                                "IsActive = " + Convert.ToInt32(chkSuspendAccount.Checked) + ", " +
                                "PictureImg  = (@Data) WHERE Id = '" + RefId + "'";

                        //Convert picPhotgraph and picFingerPrint images to array of bytes 
                        //A stream will be used to contain the picturebox images bytes
                        MemoryStream streamPic = new MemoryStream();

                        //Save the images to byte in the object's "streams"
                        if (ptbUserPicture.Image != null) ptbUserPicture.Image.Save(streamPic, System.Drawing.Imaging.ImageFormat.Jpeg);

                        //Transfer the bytes of the array to the pic which is also kind of bytes[]
                        byte[] pic = streamPic.ToArray();

                        if (DBAccess.ExecuteQueryPic(uQuery, pic))
                        {
                            MessageBox.Show("Record update successfully", "Update Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearControls();
                            NewRecord = true;
                            DOBValueChanged = false;
                            txtUsername.Visible = true;
                            lblUsername.Visible = true;
                            lblUsernameAsteric.Visible = true;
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
                    pnlList.Location = new Point(0, 2);
                    gbtnList.Text = "Close List";
                    DBAccess.DataGridBinding(Query, dgvListing);

                    RefId = string.Empty;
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

        private void dgvListing_Click(object sender, EventArgs e)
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

        private void dgvListing_DoubleClick(object sender, EventArgs e)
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
                if (!pnlList.Visible) return;

                if (!(RefId == string.Empty))
                {
                    string strQry = "SELECT " + 
                                  " Id, " +
                                  " RegDate, " +
                                  " PictureImg, " +
                                  " StaffId, " +
                                  " Title, " +
                                  " Surname, " +
                                  " Firstname, " +
                                  " Othername, " +
                                  " FullName, " +
                                  " DOB, " +
                                  " GenderId, " +
                                  " ContactNumber, " +
                                  " Email, " +
                                  " ResidentialAddress, " +
                                  " DepartmentId, " +
                                  " StateID, " +
                                  " LGAID, " +
                                  " Username, " +
                                  " Password, " +
                                  " IsActive, " +
                                  " PrivilegeId " +
                                  "FROM " + TableName + " WHERE Id = '" + RefId + "'";
                    DataTable dt = new DataTable();
                    dt = DBAccess.FillDataTable(strQry, dt);

                    if (dt.Rows.Count > 0)
                    {
                        // Retrieve data to TextBoxes
                        lblFullname.Text = dt.Rows[0]["Fullname"].ToString();
                        txtSurname.Text = dt.Rows[0]["Surname"].ToString();
                        txtFirstName.Text = dt.Rows[0]["Firstname"].ToString();
                        txtOthername.Text = dt.Rows[0]["Othername"].ToString();
                        cboGender.SelectedValue = int.Parse(dt.Rows[0]["GenderId"].ToString());
                        dtpDOB.Value = Convert.ToDateTime(Utilities.ToAppDateFormat(Convert.ToDateTime(dt.Rows[0]["DOB"].ToString())));
                        txtContactNumber.Text = dt.Rows[0]["ContactNumber"].ToString();
                        txtResidentialAddress.Text = dt.Rows[0]["ResidentialAddress"].ToString();
                        txtEmail.Text = dt.Rows[0]["Email"].ToString();
                        cboStateOrigin.SelectedValue = dt.Rows[0]["StateID"].ToString();
                        cboLGAx.SelectedValue = dt.Rows[0]["LGAID"].ToString();
                        cboDepartment.SelectedValue = int.Parse(dt.Rows[0]["DepartmentId"].ToString());
                        cboPrivileges.SelectedValue = int.Parse(dt.Rows[0]["PrivilegeId"].ToString());

                        chkSuspendAccount.Checked = bool.Parse(dt.Rows[0]["IsActive"].ToString());

                        // Retrieve data to PictureBox
                        byte[] imageData = (byte[])dt.Rows[0]["PictureImg"];
                        MemoryStream ms = new MemoryStream(imageData);
                        ptbUserPicture.Image = Image.FromStream(ms);

                        NewRecord = false;
                        txtUsername.Visible = false;
                        lblUsername.Visible = false;
                        lblUsernameAsteric.Visible = false;

                        GbtnList_Click(sender, e);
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

        private void GbtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(RefId == string.Empty))
                {
                    if (MessageBox.Show("Confirm record deletion", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (DBAccess.ExecuteQuery("DELETE FROM " + TableName + " WHERE Id = '" + RefId + "'"))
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
                if (NewRecord && !Utilities.ValidString(txtUsername.Text, "User name", true)) return false;
                if (!Utilities.ValidString(txtSurname.Text, "Surname", true)) return false;
                if (!Utilities.ValidString(txtFirstName.Text, "Firstname", true)) return false;
                if (!Utilities.ValidString(txtOthername.Text, "Othername", false)) return false;
                if (!Utilities.ValidCombo(cboGender, "Gender", true)) return false;
                if (NewRecord && !DOBValueChanged)
                {
                    MessageBox.Show("A specific date of birth is required.", "Date of birth validation", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                if (!Utilities.ValidInteger(txtContactNumber.Text, "Contact number", true)) return false;
                if (!Utilities.ValidString(txtResidentialAddress.Text, "Residential address", true)) return false;
                if (!Utilities.ValidString(txtEmail.Text, "Email", true)) return false;
                if (!Utilities.IsValidEmail(txtEmail.Text)) return false;
                if (!Utilities.ValidCombo(cboStateOrigin, "State of origin", true)) return false;
                if (!Utilities.ValidCombo(cboLGAx, "Local Government Area", true)) return false;
                if (!Utilities.ValidCombo(cboDepartment, "Department", true)) return false;
                if (!Utilities.ValidCombo(cboPrivileges, "Privilege", true)) return false;

                txtUsername.Text = Utilities.RemoveApostrophe(txtUsername.Text);
                txtSurname.Text = Utilities.RemoveApostrophe(txtSurname.Text);
                txtFirstName.Text = Utilities.RemoveApostrophe(txtFirstName.Text);
                txtOthername.Text = Utilities.RemoveApostrophe(txtOthername.Text);
                txtResidentialAddress.Text = Utilities.RemoveApostrophe(txtResidentialAddress.Text);
                txtEmail.Text = Utilities.RemoveApostrophe(txtEmail.Text);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Record update unsuccessfully. Please contact App Administrator.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
        //                var emailPat = /^ (([^<> ()[\]\\.,;:\s@\"]+(\.[^<>()[\]\\.,;:\s@\"]+)*)|(\".+\"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;

        private void PtbUserPicture_DoubleClick(object sender, EventArgs e)
        {
            ofdUserPicture.Filter = "Image Files (*.bmp;*.jpg;*.jpeg,*.png)|*.bmp;*.jpg;*.jpeg;*.png";
            if (ofdUserPicture.ShowDialog() == DialogResult.OK)
            {
                ptbUserPicture.Image = new Bitmap(ofdUserPicture.FileName);
            }
        }

        private void DtpDOB_ValueChanged(object sender, EventArgs e)
        {
            DOBValueChanged = true;
        }

        private void CboStateOrigin_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cboStateOrigin.SelectedValue.ToString() != null)
                {
                    string value = cboStateOrigin.SelectedValue.ToString();
                    if (value != string.Empty)
                    {
                        DBAccess.FillComboBox("Select Code, LGA From LGA Where StateId = '" + value + "' Order By LGA", "LGA", "Code", cboLGAx);
                    }
                }
                else if (cboStateOrigin.SelectedValue.ToString() == null)
                {
                    //cboLGAx.Dispose();
                }
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.Message, "Contact administrator", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //var emailPat = / ^(([^<> ()[\]\\.,;:\s@\"]+(\.[^<>()[\]\\.,;:\s@\"]+)*)|(\".+\"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;
    }
}
