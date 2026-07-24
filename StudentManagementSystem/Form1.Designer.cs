namespace StudentManagementSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dgvStudents = new DataGridView();
            editMenu = new ContextMenuStrip(components);
            addStudentToolStripMenuItem = new ToolStripMenuItem();
            updateStudentDetailsToolStripMenuItem = new ToolStripMenuItem();
            deleteStudentDetailsToolStripMenuItem = new ToolStripMenuItem();
            refreshToolStripMenuItem = new ToolStripMenuItem();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            editMenu.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.ContextMenuStrip = editMenu;
            dgvStudents.Location = new Point(6, 25);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(752, 349);
            dgvStudents.TabIndex = 0;
            // 
            // editMenu
            // 
            editMenu.Items.AddRange(new ToolStripItem[] { addStudentToolStripMenuItem, updateStudentDetailsToolStripMenuItem, deleteStudentDetailsToolStripMenuItem, refreshToolStripMenuItem });
            editMenu.Name = "contextMenuStrip1";
            editMenu.Size = new Size(219, 122);
            // 
            // addStudentToolStripMenuItem
            // 
            addStudentToolStripMenuItem.Name = "addStudentToolStripMenuItem";
            addStudentToolStripMenuItem.Size = new Size(218, 24);
            addStudentToolStripMenuItem.Text = "Add Student";
            addStudentToolStripMenuItem.Click += AddStudentToolStripMenuItem_Click;
            // 
            // updateStudentDetailsToolStripMenuItem
            // 
            updateStudentDetailsToolStripMenuItem.Name = "updateStudentDetailsToolStripMenuItem";
            updateStudentDetailsToolStripMenuItem.Size = new Size(218, 24);
            updateStudentDetailsToolStripMenuItem.Text = "Update Student details";
            updateStudentDetailsToolStripMenuItem.Click += UpdateStudentDetailsToolStripMenuItem_Click;
            // 
            // deleteStudentDetailsToolStripMenuItem
            // 
            deleteStudentDetailsToolStripMenuItem.Name = "deleteStudentDetailsToolStripMenuItem";
            deleteStudentDetailsToolStripMenuItem.Size = new Size(218, 24);
            deleteStudentDetailsToolStripMenuItem.Text = "Delete Student Details";
            deleteStudentDetailsToolStripMenuItem.Click += DeleteStudentDetailsToolStripMenuItem_Click;
            // 
            // refreshToolStripMenuItem
            // 
            refreshToolStripMenuItem.Name = "refreshToolStripMenuItem";
            refreshToolStripMenuItem.Size = new Size(218, 24);
            refreshToolStripMenuItem.Text = "Refresh";
            refreshToolStripMenuItem.Click += RefreshToolStripMenuItem_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvStudents);
            groupBox1.Location = new Point(24, 34);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(764, 380);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Student Admin";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            editMenu.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvStudents;
        private GroupBox groupBox1;
        private ContextMenuStrip editMenu;
        private ToolStripMenuItem addStudentToolStripMenuItem;
        private ToolStripMenuItem updateStudentDetailsToolStripMenuItem;
        private ToolStripMenuItem deleteStudentDetailsToolStripMenuItem;
        private ToolStripMenuItem refreshToolStripMenuItem;
    }
}
