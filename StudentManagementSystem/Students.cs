using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace StudentManagementSystem
{
    public class Students
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Surname { get; set; }
        [Required]
        [Range(0,100)]
        public int Age { get; set; }
        public string? Address { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        [Phone]
        public int ?PhoneNumber { get; set; } = 0;
        public int? NumberOfSubjects { get; set; } = 0;

        public Students()
        {
            this.Id = 0;
            this.Name = String.Empty;
            this.Surname = String.Empty;
            this.Age = 0;
            this.Address = String.Empty;
            this.Email = String.Empty;
            this.PhoneNumber = 0;
            this.NumberOfSubjects = 0;
        }

        public Students(int id, string name, string surname, int age, string? address, string? email, int phoneNumber, int numberOfSubjects)
        {
            Id = id;
            Name = name;
            Surname = surname;
            Age = age;
            Address = address;
            Email = email;
            PhoneNumber = phoneNumber;
            NumberOfSubjects = numberOfSubjects;
        }
    }
}
