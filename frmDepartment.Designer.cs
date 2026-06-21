namespace PayersPointPOS
{
    partial class frmDepartment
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
            this.txtDescription = new System.Windows.Forms.TextBox();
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
            this.lblFromTitle = new System.Windows.Forms.Label();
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
            this.guna2GradientPanel1.BorderRadius = 25;
            this.guna2GradientPanel1.Controls.Add(this.pnlMainBody);
            this.guna2GradientPanel1.Controls.Add(this.pnlMainTop);
            this.guna2GradientPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2GradientPanel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.guna2GradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.guna2GradientPanel1.Location = new System.Drawing.Point(8, 8);
            this.guna2GradientPanel1.Name = "guna2GradientPanel1";
            this.guna2GradientPanel1.Size = new System.Drawing.Size(599, 341);
            this.guna2GradientPanel1.TabIndex = 0;
            // 
            // pnlMainBody
            // 
            this.pnlMainBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.pnlMainBody.Controls.Add(this.pnlDefualt);
            this.pnlMainBody.Controls.Add(this.gbtnList);
            this.pnlMainBody.Controls.Add(this.gbtnSave);
            this.pnlMainBody.Controls.Add(this.gbtnClose);
            this.pnlMainBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainBody.Location = new System.Drawing.Point(0, 35);
            this.pnlMainBody.Name = "pnlMainBody";
            this.pnlMainBody.Size = new System.Drawing.Size(599, 306);
            this.pnlMainBody.TabIndex = 1;
            // 
            // pnlList
            // 
            this.pnlList.Controls.Add(this.lstvwListing);
            this.pnlList.Controls.Add(this.gbtnDelete);
            this.pnlList.Controls.Add(this.gbtnEdit);
            this.pnlList.Location = new System.Drawing.Point(12, 185);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(388, 280);
            this.pnlList.TabIndex = 17;
            this.pnlList.Visible = false;
            // 
            // lstvwListing
            // 
            this.lstvwListing.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstvwListing.FullRowSelect = true;
            this.lstvwListing.GridLines = true;
            this.lstvwListing.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lstvwListing.HideSelection = false;
            this.lstvwListing.Location = new System.Drawing.Point(5, 9);
            this.lstvwListing.MultiSelect = false;
            this.lstvwListing.Name = "lstvwListing";
            this.lstvwListing.Size = new System.Drawing.Size(375, 193);
            this.lstvwListing.TabIndex = 21;
            this.lstvwListing.UseCompatibleStateImageBehavior = false;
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
            this.gbtnDelete.Location = new System.Drawing.Point(197, 212);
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
            this.gbtnEdit.Location = new System.Drawing.Point(4, 210);
            this.gbtnEdit.Name = "gbtnEdit";
            this.gbtnEdit.Size = new System.Drawing.Size(187, 60);
            this.gbtnEdit.TabIndex = 19;
            this.gbtnEdit.Text = "Edit";
            this.gbtnEdit.Click += new System.EventHandler(this.GbtnEdit_Click);
            // 
            // pnlDefualt
            // 
            this.pnlDefualt.Controls.Add(this.pnlList);
            this.pnlDefualt.Controls.Add(this.lblUsernameAsteric);
            this.pnlDefualt.Controls.Add(this.label14);
            this.pnlDefualt.Controls.Add(this.txtDescription);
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
            // txtDescription
            // 
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDescription.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescription.Location = new System.Drawing.Point(12, 99);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(350, 100);
            this.txtDescription.TabIndex = 17;
            // 
            // txtName
            // 
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(12, 33);
            this.txtName.MaxLength = 50;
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
            this.label3.Size = new System.Drawing.Size(88, 21);
            this.label3.TabIndex = 15;
            this.label3.Text = "Username";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(8, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 21);
            this.label2.TabIndex = 16;
            this.label2.Text = "Description";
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
            this.gbtnList.Location = new System.Drawing.Point(403, 119);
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
            this.gbtnSave.Location = new System.Drawing.Point(403, 53);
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
            this.gbtnClose.Location = new System.Drawing.Point(403, 228);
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
            this.pnlMainTop.Controls.Add(this.lblFromTitle);
            this.pnlMainTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMainTop.Location = new System.Drawing.Point(0, 0);
            this.pnlMainTop.Name = "pnlMainTop";
            this.pnlMainTop.Size = new System.Drawing.Size(599, 35);
            this.pnlMainTop.TabIndex = 0;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(44)))));
            this.label11.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(468, 6);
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
            this.lblAsteric.Location = new System.Drawing.Point(340, 8);
            this.lblAsteric.Name = "lblAsteric";
            this.lblAsteric.Size = new System.Drawing.Size(256, 16);
            this.lblAsteric.TabIndex = 33;
            this.lblAsteric.Text = "*  ... a required entry. ";
            this.lblAsteric.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox1.Image = global::PayersPointPOS.Properties.Resources.department2;
            this.pictureBox1.Location = new System.Drawing.Point(182, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(50, 35);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // lblFromTitle
            // 
            this.lblFromTitle.AutoSize = true;
            this.lblFromTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblFromTitle.Font = new System.Drawing.Font("Century Gothic", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFromTitle.ForeColor = System.Drawing.Color.SandyBrown;
            this.lblFromTitle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFromTitle.Location = new System.Drawing.Point(0, 0);
            this.lblFromTitle.Name = "lblFromTitle";
            this.lblFromTitle.Size = new System.Drawing.Size(182, 32);
            this.lblFromTitle.TabIndex = 9;
            this.lblFromTitle.Text = "Departments";
            // 
            // frmDepartment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(87)))), ((int)(((byte)(99)))), ((int)(((byte)(134)))));
            this.ClientSize = new System.Drawing.Size(615, 357);
            this.Controls.Add(this.guna2GradientPanel1);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "frmDepartment";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmDepartment";
            this.Load += new System.EventHandler(this.FrmDepartment_Load);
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
        private System.Windows.Forms.Panel pnlMainTop;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblFromTitle;
        private Guna.UI2.WinForms.Guna2Button gbtnSave;
        private Guna.UI2.WinForms.Guna2Button gbtnClose;
        private Guna.UI2.WinForms.Guna2Button gbtnList;
        private System.Windows.Forms.Panel pnlList;
        private Guna.UI2.WinForms.Guna2Button gbtnEdit;
        private System.Windows.Forms.Panel pnlDefualt;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2Button gbtnDelete;
        private System.Windows.Forms.ListView lstvwListing;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblAsteric;
        private System.Windows.Forms.Label lblUsernameAsteric;
        private System.Windows.Forms.Label label14;
    }
}