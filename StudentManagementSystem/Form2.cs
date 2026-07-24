using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace StudentManagementSystem
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void GroupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            Debug.WriteLine("["+txtName.Text+"]["+txtSurname.Text+"]["+txtAge.Text+"]["+txtAddress.Text+"]["+txtEmail.Text+"]["+txtPhoneNo.Text+"]");
            
            if (ValidateForm())
            {
                Students student = new()
                {
                    Name = txtName.Text,
                    Surname = txtSurname.Text,
                    Age = int.Parse(txtAge.Text),
                    Address = txtAddress.Text ?? "",
                    Email = txtEmail.Text,
                    PhoneNumber = int.Parse((txtPhoneNo.Text.Trim() == "" ? "0" : txtPhoneNo.Text))
                };
                if (AddStudent(student))
                {
                    Globals.StudentList.Add(student);
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Could not add student. Check error in log files");
                }
            }
            else
            {
                MessageBox.Show("There is one or more errors in the form (See boxes with red). Please fix then try again");
            }
        }

        private bool ValidateForm()
        {
            bool isValid = true;
            //Reset
            txtName.BackColor = Color.White;
            txtSurname.BackColor = Color.White;
            txtAge.BackColor = Color.White;
            txtAddress.BackColor = Color.White;
            txtEmail.BackColor = Color.White;
            txtPhoneNo.BackColor = Color.White;

            if(txtName.Text.Trim() == "" || txtName.Text is null)
            {
                isValid = false;
                txtName.BackColor = Color.Red;
            }
            if (txtSurname.Text.Trim() == "" || txtSurname.Text is null)
            {
                isValid = false;
                txtSurname.BackColor = Color.Red;
            }

            if (txtAge.Text.Trim() == "")
            {
                isValid = false;
                txtAge.BackColor = Color.Red;
            }
            else
            {
                if (!int.TryParse(txtAge.Text, out int result))
                {
                    isValid = false;
                    txtAge.BackColor = Color.Red;
                }
                else if (int.Parse(txtAge.Text) < 0 || int.Parse(txtAge.Text) > 100)
                {
                    isValid = false;
                    txtAge.BackColor = Color.Red;
                }
            }
           

            if((!Regex.IsMatch(txtEmail.Text, "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$")) && txtEmail.Text.Trim() != "")
            {
                isValid=false;
                txtEmail.BackColor = Color.Red;
            }

            if(txtPhoneNo.Text.Length > 10 || (txtPhoneNo.Text.Length < 10 && txtPhoneNo.Text.Trim() != "" ))
            {
                isValid = false;
                txtPhoneNo.BackColor = Color.Red;
            }

            return isValid;
        }

        public static bool UpdateStudent(int rowId)
        {
            Students? student = Globals.StudentList.FirstOrDefault(x => x.Id == rowId);
            bool updatedStatus = false;

            if (student is not null)
            {
                string query = "update StudentAdmin set";
                string updateQuery = string.Empty;
                updateQuery += student!.Name != string.Empty ? "Name = @p1 " : string.Empty;
                updateQuery += student!.Surname != string.Empty ? (updateQuery == string.Empty ? string.Empty : ",") + "Surname = @p2 " : string.Empty;
                updateQuery += student!.Age != 0 ? (updateQuery == string.Empty ? string.Empty : ",") + "Age = @p3 " : string.Empty;
                updateQuery += student!.Address != string.Empty ? (updateQuery == string.Empty ? string.Empty : ",") + "Address = @p4 " : string.Empty;
                updateQuery += student!.Email != string.Empty ? (updateQuery == string.Empty ? string.Empty : ",") + "Email = @p5 " : string.Empty;
                updateQuery += student!.PhoneNumber != 0 ? (updateQuery == string.Empty ? string.Empty : ",") + "Phone No = @p6 " : string.Empty;



                using (SqliteConnection conn = new(Globals.ConnectionString))
                {
                    try
                    {

                        using (SqliteCommand cmd = new(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@p1", student!.Name);
                            cmd.Parameters.AddWithValue("@p2", student!.Surname);
                            cmd.Parameters.AddWithValue("@p3", student!.Age);
                            cmd.Parameters.AddWithValue("@p4", student!.Address);
                            cmd.Parameters.AddWithValue("@p5", student!.Email);
                            cmd.Parameters.AddWithValue("@p6", student!.PhoneNumber);
                            cmd.Parameters.AddWithValue("@Id", rowId);


                            conn.Open();

                            if (cmd.ExecuteNonQuery() > 0)
                            {
                                updatedStatus = true;
                            }
                            

                        }
                    }
                    catch (Exception e)
                    {
                        MessageBox.Show(e.Message);
                    }
                }
            }
            return updatedStatus;
        }

        public static bool AddStudent(Students student)
        {
            bool addedStatus = false;

            if (student is not null)
            {
                string query = "INSERT INTO [StudentAdmin]([Name],[Surname],[Age],[Address],[Email],[Phone No],[NoOfSubjects])" +
                    "VALUES(@p1,@p2,@p3,@p4,@p5,@p6,0)";

                using (SqliteConnection conn = new(Globals.ConnectionString))
                {
                    try
                    {

                        using (SqliteCommand cmd = new(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@p1", student!.Name);
                            cmd.Parameters.AddWithValue("@p2", student!.Surname);
                            cmd.Parameters.AddWithValue("@p3", student!.Age);
                            cmd.Parameters.AddWithValue("@p4", student!.Address);
                            cmd.Parameters.AddWithValue("@p5", student!.Email);
                            cmd.Parameters.AddWithValue("@p6", student!.PhoneNumber);

                            conn.Open();

                            if (cmd.ExecuteNonQuery() > 0)
                            {
                                addedStatus = true;
                            }

                        }
                    }
                    catch (Exception e)
                    {
                        MessageBox.Show(e.Message);
                    }
                }
            }
            return addedStatus;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
