using PayersPointPOS.BusinessLogic;
using PayersPointPOS.DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace PayersPointPOS
{
    public partial class frmPrivileges : Form
    {
        private bool NewRecord = true;
        private int PKId = 0;
        private readonly string RolePrivilegeQuery = "SELECT Role_Privilege.RoleId, Roles.Name FROM Role_Privilege " +
                "INNER JOIN Roles ON Role_Privilege.RoleId = Roles.Id";
        string RolesQuery = "SELECT Roles.Id AS RoleId, Roles.Name AS Role, Roles.Description, " +
             "Roles.IsActive, Roles.AppComponentId, AppComponent.Name AS AppComponent, AppComponent.Id AS AppComponentId " +
             "FROM Roles INNER JOIN AppComponent ON Roles.AppComponentId = AppComponent.Id";
        private string TableName = "Privileges";
        private string AsignedRolesTableName = "Role_Privilege";

        public frmPrivileges(Form parentForm)
        {
            Owner = parentForm;
            InitializeComponent();
        }

        private void GbtnClose_Click(object sender, System.EventArgs e)
        {
            Close();
        }

        private void FrmPrivileges_Load(object sender, System.EventArgs e)
        {
            DBAccess.FillComboBox("Select Id, Name From Privileges Order By Name", "Name", "Id", cboPrivileges);
            DBAccess.LoadTreeView(tvwRoles, RolesQuery);

            ClearControls();
            ClearRoleList();
        }

        private void ClearRoleList()
        {
            lvwAssignedRoles.Clear();
            lvwAssignedRoles.Columns.Add("Id", 40, HorizontalAlignment.Left);
            lvwAssignedRoles.Columns.Add("Roles", 220, HorizontalAlignment.Left);
            lvwAssignedRoles.View = View.Details;
        }

        private void ClearControls()
        {
            txtName.Clear();
            txtDescription.Clear();
            chkActive.Checked = false;
            cboPrivileges.SelectedIndex = 0;
            PKId = 0;
        }

        private void CboPrivileges_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            try
            {

                if (cboPrivileges.SelectedValue.ToString() != null && cboPrivileges.SelectedIndex > 0)
                {
                    PKId = Convert.ToInt32(cboPrivileges.SelectedValue.ToString());
                    if (PKId > 0)
                    {
                        DBAccess.LoadLVRecord(RolePrivilegeQuery + " WHERE Role_Privilege.PrivilegeId = " + PKId, AsignedRolesTableName, lvwAssignedRoles, 1);
                        FillUpControls();
                        NewRecord = false;
                    }
                }
                else if (cboPrivileges.SelectedValue.ToString() == null)
                {

                }
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.Message, "Privileges selected idex changed.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillUpControls()
        {
            DataTable dt = new DataTable();
            dt = DBAccess.FillDataTable("Select Name, Description, IsActive From Privileges Where Id = " + PKId, dt);
            if (dt.Rows.Count > 0)
            {
                txtName.Text = dt.Rows[0][0].ToString();
                txtDescription.Text = dt.Rows[0][1].ToString();
                chkActive.Checked = Convert.ToBoolean(dt.Rows[0][2].ToString());
            }
        }

        private void LvwAssignedRoles_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (lvwAssignedRoles.SelectedItems.Count > 0)
                {
                    lvwAssignedRoles.SelectedItems[0].Remove();
                }
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GbtnAssignRole_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if a child node is selected
                if (tvwRoles.SelectedNode != null && tvwRoles.SelectedNode.Parent != null)
                {
                    // Get the selected child node
                    TreeNode selectedChildNode = tvwRoles.SelectedNode;

                    // Check if this child node has already been added to the list view
                    bool isDuplicate = false;
                    foreach (ListViewItem item in lvwAssignedRoles.Items)
                    {
                        if (item.Text == selectedChildNode.Tag.ToString() && item.SubItems[1].Text == selectedChildNode.Text)
                        {
                            isDuplicate = true;
                            break;
                        }
                    }

                    // If this child node has not already been added to the list view, add it now
                    if (!isDuplicate)
                    {
                        ListViewItem item = new ListViewItem();
                        item.Text = selectedChildNode.Tag.ToString();
                        item.SubItems.Add(selectedChildNode.Text);
                        lvwAssignedRoles.Items.Add(item);
                    }
                    tvwRoles.SelectedNode = null;
                }
            }
            catch
            {
                tvwRoles.SelectedNode = null;
            }
        }
        private void GbtnAssignAll_Click(object sender, EventArgs e)
        {
            try
            {
                if (tvwRoles.SelectedNode != null)
                {
                    // Get the selected node
                    TreeNode selectedNode = tvwRoles.SelectedNode;

                    // Call the recursive function to get all the child nodes
                    List<string> tags = new List<string>();
                    GetChildNodeTags(selectedNode, tags);

                    // Call the recursive function to get and load children node
                    tvwRoles.SelectedNode = null;
                }
            }
            catch
            {
                tvwRoles.SelectedNode = null;
            }
        }

        // The recursive function to get and load children node
        private void GetChildNodeTags(TreeNode node, List<string> tags)
        {
            // Add each child node to the list view
            foreach (TreeNode childNode in node.Nodes)
            {
                // Check if this child node has already been added to the list view
                bool isDuplicate = false;
                foreach (ListViewItem item in lvwAssignedRoles.Items)
                {
                    if (item.Text == childNode.Tag.ToString() && item.SubItems[1].Text == childNode.Text)
                    {
                        isDuplicate = true;
                        break;
                    }
                }

                // If this child node has not already been added to the list view, add it now
                if (!isDuplicate)
                {
                    ListViewItem item = new ListViewItem();
                    item.Text = childNode.Tag.ToString();
                    item.SubItems.Add(childNode.Text);
                    lvwAssignedRoles.Items.Add(item);
                }

                // Recursively call this function for each child node
                GetChildNodeTags(childNode, tags);
            }
        }

        private void GbtnClearRoles_Click(object sender, EventArgs e)
        {
            ClearRoleList();
        }

        private void TvwRoles_DoubleClick(object sender, EventArgs e)
        {
            GbtnAssignRole_Click(sender, e);
            GbtnAssignAll_Click(sender, e);
        }

        private void GbtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (EntryValid())
                {
                    if (NewRecord)
                    {
                        string iQuery = "INSERT INTO " + TableName + " (Name, Description, IsActive) VALUES ('" +
                                txtName.Text.Trim().ToUpper() + "', '" +
                                txtDescription.Text.Trim().ToUpper() + "', 1); SELECT SCOPE_IDENTITY()";
                        PKId = DBAccess.ExecuteQueryPKId(iQuery);
                        if (PKId > 0)
                        {
                            if (DBAccess.ExecuteQueryLvwArray(AsignedRolesTableName, PKId, lvwAssignedRoles))
                            {
                                MessageBox.Show("Record creation successfully", "New Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                ClearControls();
                                ClearRoleList();
                                DBAccess.FillComboBox("Select Id, Name From Privileges Order By Name", "Name", "Id", cboPrivileges);
                            }
                            else
                            {
                                MessageBox.Show("Roles record creation unsuccessfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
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
                                txtDescription.Text.Trim().ToUpper() + "', IsActive = " +
                                Convert.ToInt32(chkActive.Checked) + " WHERE RefId = " + PKId;
                        if (DBAccess.ExecuteQuery(iQuery) && PKId > 0)
                        {
                            if (DBAccess.ExecuteQueryLvwArray(AsignedRolesTableName, PKId, lvwAssignedRoles))
                            {
                                MessageBox.Show("Record update successfully", "Update Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                //ClearControls();
                                //NewRecord = true;
                            }
                            else
                            {
                                MessageBox.Show("Roles record update unsuccessfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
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

        private bool EntryValid()
        {
            try
            {
                if (!Utilities.ValidString(txtName.Text, "Privilege name", true)) return false;
                if (!Utilities.ValidString(txtDescription.Text, "Privilege description")) return false;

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

        private void GunaNew_Click(object sender, EventArgs e)
        {
            NewRecord = true;
            ClearControls();
            ClearRoleList();
            PKId = 0;
        }

        private void GbtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!NewRecord && PKId > 0)
                {
                    if (MessageBox.Show("Confirm record deletion", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (DBAccess.ExecuteQuery("DELETE FROM " + AsignedRolesTableName + " WHERE PrivilegeId = " + PKId))
                        {
                            if (DBAccess.ExecuteQuery("DELETE FROM " + TableName + " WHERE Id = " + PKId))
                            {
                                MessageBox.Show("Record delete successful", "Delete Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                ClearControls();
                                ClearRoleList();
                                DBAccess.FillComboBox("Select Id, Name From Privileges Order By Name", "Name", "Id", cboPrivileges);
                            }
                            else
                            {
                                MessageBox.Show("Privilege delete unsuccessful", "Delete Record", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Record delete unsuccessful", "Delete Record", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
