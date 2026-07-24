using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace StudentManagementSystem
{
    // A static class cannot be instantiated and remains active for the app life
    public static  class Globals
    {
        public static BindingList<Students> StudentList { get; set; } = [];
        public static readonly string ConnectionString = @"Data Source=C:\Users\tsw09817\source\repos\StudentManagementSystem\StudentManagement.db;";
    }
}
