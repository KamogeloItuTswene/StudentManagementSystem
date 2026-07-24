namespace StudentManagementSystem
{
    partial class Form2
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
            txtName = new TextBox();
            txtSurname = new TextBox();
            txtAge = new TextBox();
            txtAddress = new TextBox();
            txtEmail = new TextBox();
            lblName = new Label();
            btnSave = new Button();
            groupBox1 = new GroupBox();
            btnCancel = new Button();
            lblPhoneNo = new Label();
            lblEmail = new Label();
            lblAddress = new Label();
            lblAge = new Label();
            lblSurname = new Label();
            txtPhoneNo = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(75, 30);
            txtName.Name = "txtName";
            txtName.Size = new Size(272, 26);
            txtName.TabIndex = 0;
            // 
            // txtSurname
            // 
            txtSurname.Location = new Point(75, 62);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(272, 26);
            txtSurname.TabIndex = 1;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(77, 94);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(272, 26);
            txtAge.TabIndex = 2;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(77, 126);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(272, 61);
            txtAddress.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(77, 193);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(272, 26);
            txtEmail.TabIndex = 5;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(24, 30);
            lblName.Name = "lblName";
            lblName.Size = new Size(45, 19);
            lblName.TabIndex = 6;
            lblName.Text = "Name";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(196, 257);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += BtnSave_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnCancel);
            groupBox1.Controls.Add(lblPhoneNo);
            groupBox1.Controls.Add(lblEmail);
            groupBox1.Controls.Add(lblAddress);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(txtSurname);
            groupBox1.Controls.Add(txtAge);
            groupBox1.Controls.Add(txtAddress);
            groupBox1.Controls.Add(lblName);
            groupBox1.Controls.Add(lblAge);
            groupBox1.Controls.Add(lblSurname);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(txtPhoneNo);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(377, 294);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Add Student Details";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(277, 257);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += BtnCancel_Click;
            // 
            // lblPhoneNo
            // 
            lblPhoneNo.AutoSize = true;
            lblPhoneNo.Location = new Point(0, 225);
            lblPhoneNo.Name = "lblPhoneNo";
            lblPhoneNo.Size = new Size(70, 19);
            lblPhoneNo.TabIndex = 12;
            lblPhoneNo.Text = "Phone No";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(28, 193);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(41, 19);
            lblEmail.TabIndex = 11;
            lblEmail.Text = "Email";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(11, 126);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(58, 19);
            lblAddress.TabIndex = 10;
            lblAddress.Text = "Address";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(36, 94);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(33, 19);
            lblAge.TabIndex = 6;
            lblAge.Text = "Age";
            // 
            // lblSurname
            // 
            lblSurname.AutoSize = true;
            lblSurname.Location = new Point(6, 62);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(63, 19);
            lblSurname.TabIndex = 5;
            lblSurname.Text = "Surname";
            // 
            // txtPhoneNo
            // 
            txtPhoneNo.Location = new Point(77, 225);
            txtPhoneNo.Name = "txtPhoneNo";
            txtPhoneNo.Size = new Size(272, 26);
            txtPhoneNo.TabIndex = 9;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(408, 307);
            Controls.Add(groupBox1);
            Name = "Form2";
            Text = "Form2";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtName;
        private TextBox txtSurname;
        private TextBox txtAge;
        private TextBox txtAddress;
        private TextBox txtEmail;
        private Button btnSave;
        private GroupBox groupBox1;
        private Label lblName;
        private Label lblSurname;
        private Label lblAge;
        private TextBox txtPhoneNo;
        private Label lblAddress;
        private Label lblPhoneNo;
        private Label lblEmail;
        private Button btnCancel;
    }
}