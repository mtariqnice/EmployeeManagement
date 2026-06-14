using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public class CsvService
    {
        private readonly string _filePath = "Employees.csv";

        public void SaveEmployees(List<Employee> employees)
        {
            var csv = new StringBuilder();

            // Add header
            csv.AppendLine("Name,FatherName,CNIC,Designation,DateOfBirth,Gender,Department,IsManager");

            // Add data
            foreach (var emp in employees)
            {
                csv.AppendLine($"{EscapeCsv(emp.Name)},{EscapeCsv(emp.FatherName)},{EscapeCsv(emp.CNIC)},{EscapeCsv(emp.Designation)},{emp.DateOfBirth:yyyy-MM-dd},{emp.Gender},{emp.Department},{emp.IsManager}");
            }

            File.WriteAllText(_filePath, csv.ToString(), Encoding.UTF8);
        }

        public List<Employee> LoadEmployees()
        {
            var employees = new List<Employee>();

            if (!File.Exists(_filePath))
                return employees;

            var lines = File.ReadAllLines(_filePath, Encoding.UTF8);

            if (lines.Length <= 1) // Only header or empty
                return employees;

            // Skip header
            for (int i = 1; i < lines.Length; i++)
            {
                var values = ParseCsvLine(lines[i]);

                if (values.Length >= 8)
                {
                    var employee = new Employee
                    {
                        Name = values[0],
                        FatherName = values[1],
                        CNIC = values[2],
                        Designation = values[3],
                        DateOfBirth = DateTime.Parse(values[4]),
                        Gender = values[5],
                        Department = values[6],
                        IsManager = bool.Parse(values[7])
                    };
                    employees.Add(employee);
                }
            }

            return employees;
        }

        private string EscapeCsv(string value)
        {
            if (value.Contains(",") || value.Contains("\""))
                return $"\"{value.Replace("\"", "\"\"")}\"";
            return value;
        }

        private string[] ParseCsvLine(string line)
        {
            var result = new List<string>();
            var inQuotes = false;
            var currentField = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        currentField.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (line[i] == ',' && !inQuotes)
                {
                    result.Add(currentField.ToString());
                    currentField.Clear();
                }
                else
                {
                    currentField.Append(line[i]);
                }
            }

            result.Add(currentField.ToString());
            return result.ToArray();
        }
    }
}