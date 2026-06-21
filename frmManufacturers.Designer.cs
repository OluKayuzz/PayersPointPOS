namespace PayersPointPOS
{
    partial class frmManufacturers
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.guna2GradientPanel1 = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.pnlMainBody = new System.Windows.Forms.Panel();
            this.pnlList = new System.Windows.Forms.Panel();
            this.lstvwListing = new System.Windows.Forms.ListView();
            this.gbtnDelete = new Guna.UI2.WinForms.Guna2Button();
            this.gbtnEdit = new Guna.UI2.WinForms.Guna2Button();
            this.pnlDefualt = new System.Windows.Forms.Panel();
            this.lblUsernameAsteric = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbtnList = new Guna.UI2.WinForms.Guna2Button();
            this.gbtnSave = new Guna.UI2.WinForms.Guna2Button();
            this.gbtnClose = new Guna.UI2.WinForms.Guna2Button();
            this.pnlMainTop = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.lblAsteric = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.guna2GradientPanel1.SuspendLayout();
            this.pnlMainBody.SuspendLayout();
            this.pnlList.SuspendLayout();
            this.pnlDefualt.SuspendLayout();
            this.pnlMainTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2GradientPanel1
            // 
            this.guna2GradientPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(87)))), ((int)(((byte)(99)))), ((int)(((byte)(134)))));
            this.guna2GradientPanel1.BorderRadius = 15;
            this.guna2GradientPanel1.Controls.Add(this.pnlMainBody);
            this.guna2GradientPanel1.Controls.Add(this.pnlMainTop);
            this.guna2GradientPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2GradientPanel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.guna2GradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.guna2GradientPanel1.Location = new System.Drawing.Point(8, 8);
            this.guna2GradientPanel1.Name = "guna2GradientPanel1";
            this.guna2GradientPanel1.Size = new System.Drawing.Size(744, 341);
            this.guna2GradientPanel1.TabIndex = 1;
            // 
            // pnlMainBody
            // 
            this.pnlMainBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.pnlMainBody.Controls.Add(this.pnlList);
            this.pnlMainBody.Controls.Add(this.pnlDefualt);
            this.pnlMainBody.Controls.Add(this.gbtnList);
            this.pnlMainBody.Controls.Add(this.gbtnSave);
            this.pnlMainBody.Controls.Add(this.gbtnClose);
            this.pnlMainBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainBody.Location = new System.Drawing.Point(0, 35);
            this.pnlMainBody.Name = "pnlMainBody";
            this.pnlMainBody.Size = new System.Drawing.Size(744, 306);
            this.pnlMainBody.TabIndex = 1;
            // 
            // pnlList
            // 
            this.pnlList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.pnlList.Controls.Add(this.lstvwListing);
            this.pnlList.Controls.Add(this.gbtnDelete);
            this.pnlList.Controls.Add(this.gbtnEdit);
            this.pnlList.Location = new System.Drawing.Point(3, 185);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(534, 280);
            this.pnlList.TabIndex = 18;
            // 
            // lstvwListing
            // 
            this.lstvwListing.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstvwListing.FullRowSelect = true;
            this.lstvwListing.GridLines = true;
            this.lstvwListing.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lstvwListing.HideSelection = false;
            this.lstvwListing.Location = new System.Drawing.Point(7, 9);
            this.lstvwListing.MultiSelect = false;
            this.lstvwListing.Name = "lstvwListing";
            this.lstvwListing.Size = new System.Drawing.Size(518, 193);
            this.lstvwListing.TabIndex = 23;
            this.lstvwListing.UseCompatibleStateImageBehavior = false;
            this.lstvwListing.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.lstvwListing_DrawColumnHeader);
            this.lstvwListing.Click += new System.EventHandler(this.LstvwListing_Click);
            this.lstvwListing.DoubleClick += new System.EventHandler(this.LstvwListing_DoubleClick);
            // 
            // gbtnDelete
            // 
            this.gbtnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.gbtnDelete.BorderRadius = 5;
            this.gbtnDelete.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.gbtnDelete.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.gbtnDelete.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.gbtnDelete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.gbtnDelete.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(63)))), ((int)(((byte)(88)))));
            this.gbtnDelete.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbtnDelete.ForeColor = System.Drawing.Color.White;
            this.gbtnDelete.ImageSize = new System.Drawing.Size(50, 50);
            this.gbtnDelete.Location = new System.Drawing.Point(338, 212);
            this.gbtnDelete.Name = "gbtnDelete";
            this.gbtnDelete.Size = new System.Drawing.Size(187, 60);
            this.gbtnDelete.TabIndex = 20;
            this.gbtnDelete.Text = "Delete";
            this.gbtnDelete.Click += new System.EventHandler(this.GbtnDelete_Click);
            // 
            // gbtnEdit
            // 
            this.gbtnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.gbtnEdit.BorderRadius = 5;
            this.gbtnEdit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.gbtnEdit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.gbtnEdit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.gbtnEdit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.gbtnEdit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(63)))), ((int)(((byte)(88)))));
            this.gbtnEdit.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbtnEdit.ForeColor = System.Drawing.Color.White;
            this.gbtnEdit.ImageSize = new System.Drawing.Size(50, 50);
            this.gbtnEdit.Location = new System.Drawing.Point(7, 210);
            this.gbtnEdit.Name = "gbtnEdit";
            this.gbtnEdit.Size = new System.Drawing.Size(187, 60);
            this.gbtnEdit.TabIndex = 19;
            this.gbtnEdit.Text = "Edit";
            this.gbtnEdit.Click += new System.EventHandler(this.GbtnEdit_Click);
            // 
            // pnlDefualt
            // 
            this.pnlDefualt.Controls.Add(this.lblUsernameAsteric);
            this.pnlDefualt.Controls.Add(this.label14);
            this.pnlDefualt.Controls.Add(this.txtAddress);
            this.pnlDefualt.Controls.Add(this.txtName);
            this.pnlDefualt.Controls.Add(this.label3);
            this.pnlDefualt.Controls.Add(this.label2);
            this.pnlDefualt.Location = new System.Drawing.Point(6, 18);
            this.pnlDefualt.Name = "pnlDefualt";
            this.pnlDefualt.Size = new System.Drawing.Size(388, 210);
            this.pnlDefualt.TabIndex = 16;
            // 
            // lblUsernameAsteric
            // 
            this.lblUsernameAsteric.AutoSize = true;
            this.lblUsernameAsteric.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.lblUsernameAsteric.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsernameAsteric.ForeColor = System.Drawing.Color.Red;
            this.lblUsernameAsteric.Location = new System.Drawing.Point(367, 33);
            this.lblUsernameAsteric.Name = "lblUsernameAsteric";
            this.lblUsernameAsteric.Size = new System.Drawing.Size(18, 23);
            this.lblUsernameAsteric.TabIndex = 19;
            this.lblUsernameAsteric.Text = "*";
            this.lblUsernameAsteric.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.label14.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.Red;
            this.label14.Location = new System.Drawing.Point(367, 99);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(18, 23);
            this.label14.TabIndex = 20;
            this.label14.Text = "*";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtAddress
            // 
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAddress.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.Location = new System.Drawing.Point(12, 99);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAddress.Size = new System.Drawing.Size(350, 62);
            this.txtAddress.TabIndex = 17;
            // 
            // txtName
            // 
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(12, 33);
            this.txtName.MaxLength = 150;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(350, 20);
            this.txtName.TabIndex = 18;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(8, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 21);
            this.label3.TabIndex = 15;
            this.label3.Text = "Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(8, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 21);
            this.label2.TabIndex = 16;
            this.label2.Text = "Address";
            // 
            // gbtnList
            // 
            this.gbtnList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.gbtnList.BorderRadius = 5;
            this.gbtnList.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.gbtnList.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.gbtnList.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.gbtnList.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.gbtnList.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(63)))), ((int)(((byte)(88)))));
            this.gbtnList.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbtnList.ForeColor = System.Drawing.Color.White;
            this.gbtnList.ImageSize = new System.Drawing.Size(50, 50);
            this.gbtnList.Location = new System.Drawing.Point(547, 119);
            this.gbtnList.Name = "gbtnList";
            this.gbtnList.Size = new System.Drawing.Size(187, 60);
            this.gbtnList.TabIndex = 15;
            this.gbtnList.Text = "Show List";
            this.gbtnList.Click += new System.EventHandler(this.GbtnList_Click);
            // 
            // gbtnSave
            // 
            this.gbtnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.gbtnSave.BorderRadius = 5;
            this.gbtnSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.gbtnSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.gbtnSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.gbtnSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.gbtnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(63)))), ((int)(((byte)(88)))));
            this.gbtnSave.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbtnSave.ForeColor = System.Drawing.Color.White;
            this.gbtnSave.ImageSize = new System.Drawing.Size(50, 50);
            this.gbtnSave.Location = new System.Drawing.Point(547, 53);
            this.gbtnSave.Name = "gbtnSave";
            this.gbtnSave.Size = new System.Drawing.Size(187, 60);
            this.gbtnSave.TabIndex = 10;
            this.gbtnSave.Text = "Save";
            this.gbtnSave.Click += new System.EventHandler(this.GbtnSave_Click);
            // 
            // gbtnClose
            // 
            this.gbtnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.gbtnClose.BorderRadius = 5;
            this.gbtnClose.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.gbtnClose.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.gbtnClose.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.gbtnClose.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.gbtnClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(63)))), ((int)(((byte)(88)))));
            this.gbtnClose.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbtnClose.ForeColor = System.Drawing.Color.White;
            this.gbtnClose.ImageSize = new System.Drawing.Size(50, 50);
            this.gbtnClose.Location = new System.Drawing.Point(547, 228);
            this.gbtnClose.Name = "gbtnClose";
            this.gbtnClose.Size = new System.Drawing.Size(187, 60);
            this.gbtnClose.TabIndex = 9;
            this.gbtnClose.Text = "Close";
            this.gbtnClose.Click += new System.EventHandler(this.GbtnClose_Click);
            // 
            // pnlMainTop
            // 
            this.pnlMainTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.pnlMainTop.Controls.Add(this.label11);
            this.pnlMainTop.Controls.Add(this.lblAsteric);
            this.pnlMainTop.Controls.Add(this.pictureBox1);
            this.pnlMainTop.Controls.Add(this.lblFormTitle);
            this.pnlMainTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMainTop.Location = new System.Drawing.Point(0, 0);
            this.pnlMainTop.Name = "pnlMainTop";
            this.pnlMainTop.Size = new System.Drawing.Size(744, 35);
            this.pnlMainTop.TabIndex = 0;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.label11.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(611, 6);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(18, 23);
            this.label11.TabIndex = 34;
            this.label11.Text = "*";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAsteric
            // 
            this.lblAsteric.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.lblAsteric.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAsteric.ForeColor = System.Drawing.Color.White;
            this.lblAsteric.Location = new System.Drawing.Point(483, 8);
            this.lblAsteric.Name = "lblAsteric";
            this.lblAsteric.Size = new System.Drawing.Size(256, 16);
            this.lblAsteric.TabIndex = 33;
            this.lblAsteric.Text = "*  ... a required entry. ";
            this.lblAsteric.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox1.Image = global::PayersPointPOS.Properties.Resources.Manufacturer;
            this.pictureBox1.Location = new System.Drawing.Point(203, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(50, 35);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblFormTitle.Font = new System.Drawing.Font("Century Gothic", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormTitle.ForeColor = System.Drawing.Color.SandyBrown;
            this.lblFormTitle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFormTitle.Location = new System.Drawing.Point(0, 0);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(203, 32);
            this.lblFormTitle.TabIndex = 9;
            this.lblFormTitle.Text = "Manufacturers";
            // 
            // frmManufacturers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(87)))), ((int)(((byte)(99)))), ((int)(((byte)(134)))));
            this.ClientSize = new System.Drawing.Size(760, 357);
            this.Controls.Add(this.guna2GradientPanel1);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "frmManufacturers";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Manufacturers";
            this.Load += new System.EventHandler(this.frmManufacturers_Load);
            this.guna2GradientPanel1.ResumeLayout(false);
            this.pnlMainBody.ResumeLayout(false);
            this.pnlList.ResumeLayout(false);
            this.pnlDefualt.ResumeLayout(false);
            this.pnlDefualt.PerformLayout();
            this.pnlMainTop.ResumeLayout(false);
            this.pnlMainTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GradientPanel guna2GradientPanel1;
        private System.Windows.Forms.Panel pnlMainBody;
        private System.Windows.Forms.Panel pnlDefualt;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2Button gbtnList;
        private Guna.UI2.WinForms.Guna2Button gbtnSave;
        private Guna.UI2.WinForms.Guna2Button gbtnClose;
        private System.Windows.Forms.Panel pnlMainTop;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.ListView lstvwListing;
        private Guna.UI2.WinForms.Guna2Button gbtnDelete;
        private Guna.UI2.WinForms.Guna2Button gbtnEdit;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblAsteric;
        private System.Windows.Forms.Label lblUsernameAsteric;
        private System.Windows.Forms.Label label14;
    }
}