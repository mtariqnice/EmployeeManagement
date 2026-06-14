using System;

namespace EmployeeManagement.Models
{
    public class Employee
    {
        public string Name { get; set; }
        public string FatherName { get; set; }
        public string CNIC { get; set; }
        public string Designation { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Department { get; set; }
        public bool IsManager { get; set; }
    }
}