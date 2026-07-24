using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.Data.Sqlite;

namespace StudentManagementSystem
{

    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            dgvStudents.CellMouseDown += DgvStudents_CellMouseDown;
            addStudentToolStripMenuItem.Click += AddStudentToolStripMenuItem_Click;
            updateStudentDetailsToolStripMenuItem.Click += UpdateStudentDetailsToolStripMenuItem_Click;
            deleteStudentDetailsToolStripMenuItem.Click += DeleteStudentDetailsToolStripMenuItem_Click;
            Globals.StudentList.RaiseListChangedEvents = true;


        }


        private void LoadData()
        {
            string query = "select * from StudentAdmin";

            using (SqliteConnection conn = new(Globals.ConnectionString))
            {
                try
                {
                    conn.Open();

                    using (SqliteCommand cmd = new(query, conn))
                    {

                        using (SqliteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Students students = new()
                                {
                                    Id = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Surname = reader.GetString(2),
                                    Age = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                                    Address = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                                    Email = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                                    PhoneNumber = reader.IsDBNull(6) ? 0 : reader.GetInt32(6),
                                    NumberOfSubjects = GetTotalSubjects(reader.GetInt32(0))
                                };

                                Globals.StudentList.Add(students);
                            }
                           // dgvStudents.Rows.Clear();
                            dgvStudents.DataSource = Globals.StudentList;
                            dgvStudents.Columns["Id"]!.Visible = false;

                        }

                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message);
                }

            }
        }

        public static int GetTotalSubjects(int Id)
        {
            int numSubjects = 0;
            string query = "select count(b.subjectId) from StudentAdmin a left join StudentRecords b on a.StudentId = b.StudentId where a.StudentId = @Id";

            using (SqliteConnection conn = new(Globals.ConnectionString))
            {
                try
                {

                    using (SqliteCommand cmd = new(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", Id);

                        conn.Open();

                        using (SqliteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                numSubjects = reader.GetInt32(0);
                            }

                        }

                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message);
                }
            }
            return numSubjects;
        }

        private void DgvStudents_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                dgvStudents.ClearSelection();
                dgvStudents.Rows[e.RowIndex].Selected = true;
                dgvStudents.CurrentCell = dgvStudents.Rows[e.RowIndex].Cells[e.ColumnIndex];
                editMenu.Show(Cursor.Position);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void AddStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Form2 form2 = new())
            {
                if(form2.ShowDialog(this) == DialogResult.OK)
                {
                    dgvStudents.ClearSelection();

                    //  LoadData();
                }

            }
        }

        private void UpdateStudentDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                int rowId = int.Parse(dgvStudents.SelectedRows![0].Cells[0]?.Value?.ToString()!);
              //  UpdateStudent(rowId);
            }
        }

        private void DeleteStudentDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Debug.WriteLine("Selected rows: " + dgvStudents.SelectedRows.Count);
            if (dgvStudents.SelectedRows.Count > 0)
            {
                string messageText = "Are you sure you want to delete selected rows?";
                string title = "Delete selected students";
                MessageBoxButtons buttons = MessageBoxButtons.YesNoCancel;
                MessageBoxIcon icon = MessageBoxIcon.Question;
                DialogResult result = MessageBox.Show(messageText, title, buttons, icon);

                if (result == DialogResult.Yes)
                {
                    for (int i = 0; i < dgvStudents.SelectedRows!.Count; i++)
                    {
                        int rowId = int.Parse(dgvStudents.SelectedRows![i].Cells[0]?.Value?.ToString()!);
                        Debug.WriteLine("Selected rowId: " + rowId);


                        DeleteStudent(rowId);

                    }
                    dgvStudents.ClearSelection();
                   // LoadData();
                }
            }
        }

        private void RefreshToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData();
        }
        

        public static void DeleteStudent(int rowId)
        {
            Students? student = Globals.StudentList.FirstOrDefault(x=> x.Id == rowId);

            if (rowId != 0)
            {
                string query = "delete from StudentAdmin where StudentId = @Id";

                using (SqliteConnection conn = new(Globals.ConnectionString))
                {
                    try
                    {

                        using (SqliteCommand cmd = new(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Id", rowId);

                            conn.Open();

                            if(cmd.ExecuteNonQuery() == -1)
                            {
                                Globals.StudentList.Remove(student!);
                                Globals.StudentList.ResetBindings();
                            }

                        }
                    }
                    catch (Exception e)
                    {
                        MessageBox.Show(e.Message);
                    }
                }
            }

        }


    }
}
