using PayersPointPOS.BusinessLogic;
using PayersPointPOS.DataAccessLayer;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PayersPointPOS
{
    public partial class frmManufacturers : Form
    {
        private bool NewRecord = true;
        private int RefId = 0;
        private string Query = "SELECT Id, Name, Address FROM Manufacturers";
        private string TableName = "Manufacturers";

        private bool drawColumnHeaders = false;

        public frmManufacturers(Form parentForm)
        {
            Owner = parentForm;
            InitializeComponent();
        }

        private void GbtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmManufacturers_Load(object sender, EventArgs e)
        {
            pnlList.Visible = false;
            lstvwListing.Columns.Add("Id", 50, HorizontalAlignment.Center);
            lstvwListing.Columns.Add("Manufacturers", 300, HorizontalAlignment.Left);
            lstvwListing.Columns.Add("Address", 350, HorizontalAlignment.Left);
            lstvwListing.View = View.Details;

            // Set the desired font properties for the column headers
            Font headerFont = new Font("Century Gothic", 11, FontStyle.Bold);

            //lstvwListing.HeaderFont = headerFont;
            //lstvwListing.HeaderStyle = headerFont;
            //lstvwListing.DrawColumnHeader += new DrawListViewColumnHeaderEventHandler(LstvwListing_DrawColumnHeader);
        }

        private void ClearControls()
        {
            txtName.Text = string.Empty;
            txtAddress.Text = string.Empty;
        }

        private void GbtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (EntryValid())
                {
                    if (NewRecord)
                    {
                        string iQuery = "INSERT INTO " + TableName + " (Name, Address) VALUES ('" +
                                txtName.Text.Trim().ToUpper() + "', '" +
                                txtAddress.Text.Trim().ToUpper() + "')";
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
                                txtName.Text.Trim().ToUpper() + "', Address = '" +
                                txtAddress.Text.Trim().ToUpper() +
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
                    //DBAccess.LoadLVRecord(Query, TableName, lstvwListing, 2);
                    RefId = 0;


                    // Enable owner drawing for the ListView control
                    //lstvwListing.OwnerDraw = true;

                    // Subscribe to the DrawColumnHeader event
                    //lstvwListing.DrawColumnHeader += lstvwListing_DrawColumnHeader;
                    //lstvwListing.DrawColumnHeader += new DrawListViewColumnHeaderEventHandler(lstvwListing_DrawColumnHeader);
                    //lstvwListing.OwnerDraw = false;
                    DBAccess.LoadLVRecord(Query, TableName, lstvwListing, 2);

                    drawColumnHeaders = true;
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
                    txtAddress.Text = lstvwListing.SelectedItems[0].SubItems[2].Text;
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
                            DBAccess.LoadLVRecord(Query, TableName, lstvwListing, 2);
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
                if (!Utilities.ValidString(txtName.Text, "Manufacturer's name", true)) return false;
                if (!Utilities.ValidString(txtAddress.Text, "Manufacturer's address")) return false;

                txtName.Text = Utilities.RemoveApostrophe(txtName.Text);
                txtAddress.Text = Utilities.RemoveApostrophe(txtAddress.Text);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Record update unsuccessfully. Please contact App Administrator.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        /*
        private void lstvwListing_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                e.DrawBackground();
                using (Font headerFont = new Font("Century Gothic", 11, FontStyle.Bold)) //Font size!!!!
                {
                    e.Graphics.DrawString(e.Header.Text, headerFont, Brushes.Black, e.Bounds, sf);
                }
            }
            return;
        }
        */

        private void lstvwListing_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            if (drawColumnHeaders)
            {
                // Set the desired font properties for the column header
                Font headerFont = new Font("Century Gothic", 11, FontStyle.Bold);
                Brush headerBrush = Brushes.DarkCyan; // You can customize the color here

                // Draw the column header with the specified font properties
                e.Graphics.FillRectangle(headerBrush, e.Bounds);
                e.Graphics.DrawString(e.Header.Text, headerFont, Brushes.White, e.Bounds);
            }
        }

        /*
        private void lstvwListing_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            // Set the desired font properties for the column header
            Font headerFont = new Font("Arial", 10, FontStyle.Bold);
            Brush headerBrush = Brushes.Red; // You can customize the color here

            // Draw the column header with the specified font properties
            e.Graphics.FillRectangle(headerBrush, e.Bounds);
            e.Graphics.DrawString(e.Header.Text, headerFont, Brushes.White, e.Bounds);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Enable owner drawing for the ListView control
            lstvwListing.OwnerDraw = true;

            // Subscribe to the DrawColumnHeader event
            lstvwListing.DrawColumnHeader += lstvwListing_DrawColumnHeader;

            // Add columns to the ListView control
            lstvwListing.Columns.Add("Column 1");
            lstvwListing.Columns.Add("Column 2");
            // Add more columns as needed

            // Populate the ListView control with data
            // Add items and sub-items to display the desired data
            ListViewItem item1 = new ListViewItem("Item 1");
            item1.SubItems.Add("Sub-item 1");
            lstvwListing.Items.Add(item1);

            ListViewItem item2 = new ListViewItem("Item 2");
            item2.SubItems.Add("Sub-item 2");
            lstvwListing.Items.Add(item2);

            // Add more items and sub-items as needed
        }
        */
    }
}
