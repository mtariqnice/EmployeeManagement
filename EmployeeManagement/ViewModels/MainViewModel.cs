using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using EmployeeManagement.Models;
using EmployeeManagement.Services;

namespace EmployeeManagement.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly CsvService _csvService;
        private ObservableCollection<Employee> _employees;
        private Employee _currentEmployee;
        private string _selectedGender;
        private string _selectedDepartment;
        private DateTime _selectedDateOfBirth;
        private string _totalManagerCount;
        private string _totalNonManagerCount;
        private string _totalCount;
        private Employee _selectedEmployee;

        public MainViewModel()
        {
            _csvService = new CsvService();
            _employees = new ObservableCollection<Employee>();
            _currentEmployee = new Employee();
            _selectedDateOfBirth = DateTime.Now.AddYears(-30);

            // Initialize commands
            SaveCommand = new RelayCommand(_ => SaveEmployee(), _ => CanSaveEmployee());
            DisplayAllCommand = new RelayCommand(_ => LoadAllEmployees());
            DeleteCommand = new RelayCommand(_ => DeleteEmployee(), _ => CanDeleteEmployee());

            // Set default values
            GenderList = new ObservableCollection<string> { "Male", "Female", "Other" };
            DepartmentList = new ObservableCollection<string> { "R&D", "QA", "Production", "Accounts", "Admin" };

            LoadAllEmployees();
        }

        public ObservableCollection<Employee> Employees
        {
            get => _employees;
            set
            {
                _employees = value;
                OnPropertyChanged();
                UpdateTotals();
            }
        }

        public Employee CurrentEmployee
        {
            get => _currentEmployee;
            set
            {
                _currentEmployee = value;
                OnPropertyChanged();
            }
        }

        public Employee SelectedEmployee
        {
            get => _selectedEmployee;
            set
            {
                _selectedEmployee = value;
                OnPropertyChanged();
                ((RelayCommand)DeleteCommand).RaiseCanExecuteChanged();
            }
        }

        public string SelectedGender
        {
            get => _selectedGender;
            set
            {
                _selectedGender = value;
                if (CurrentEmployee != null)
                    CurrentEmployee.Gender = value;
                OnPropertyChanged();
                ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
            }
        }

        public string SelectedDepartment
        {
            get => _selectedDepartment;
            set
            {
                _selectedDepartment = value;
                if (CurrentEmployee != null)
                    CurrentEmployee.Department = value;
                OnPropertyChanged();
                ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
            }
        }

        public DateTime SelectedDateOfBirth
        {
            get => _selectedDateOfBirth;
            set
            {
                _selectedDateOfBirth = value;
                if (CurrentEmployee != null)
                    CurrentEmployee.DateOfBirth = value;
                OnPropertyChanged();
            }
        }

        public string TotalManagerCount
        {
            get => _totalManagerCount;
            set
            {
                _totalManagerCount = value;
                OnPropertyChanged();
            }
        }

        public string TotalNonManagerCount
        {
            get => _totalNonManagerCount;
            set
            {
                _totalNonManagerCount = value;
                OnPropertyChanged();
            }
        }

        public string TotalCount
        {
            get => _totalCount;
            set
            {
                _totalCount = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<string> GenderList { get; }
        public ObservableCollection<string> DepartmentList { get; }

        public ICommand SaveCommand { get; }
        public ICommand DisplayAllCommand { get; }
        public ICommand DeleteCommand { get; }

        private bool CanSaveEmployee()
        {
            return !string.IsNullOrWhiteSpace(CurrentEmployee?.Name) &&
                   !string.IsNullOrWhiteSpace(CurrentEmployee?.FatherName) &&
                   !string.IsNullOrWhiteSpace(CurrentEmployee?.CNIC) &&
                   !string.IsNullOrWhiteSpace(CurrentEmployee?.Designation) &&
                   !string.IsNullOrWhiteSpace(SelectedGender) &&
                   !string.IsNullOrWhiteSpace(SelectedDepartment);
        }

        private void SaveEmployee()
        {
            // Create new employee from current data
            var employee = new Employee
            {
                Name = CurrentEmployee.Name,
                FatherName = CurrentEmployee.FatherName,
                CNIC = CurrentEmployee.CNIC,
                Designation = CurrentEmployee.Designation,
                DateOfBirth = SelectedDateOfBirth,
                Gender = SelectedGender,
                Department = SelectedDepartment,
                IsManager = CurrentEmployee.IsManager
            };

            _employees.Add(employee);
            SaveToCsv();

            // Clear form
            CurrentEmployee = new Employee();
            SelectedGender = null;
            SelectedDepartment = null;
            SelectedDateOfBirth = DateTime.Now.AddYears(-30);

            UpdateTotals();
            ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
        }

        private void LoadAllEmployees()
        {
            var employees = _csvService.LoadEmployees();
            Employees.Clear();
            foreach (var emp in employees)
            {
                Employees.Add(emp);
            }
            UpdateTotals();
        }

        private void DeleteEmployee()
        {
            if (SelectedEmployee != null)
            {
                Employees.Remove(SelectedEmployee);
                SaveToCsv();
                UpdateTotals();
                SelectedEmployee = null;
            }
        }

        private bool CanDeleteEmployee()
        {
            return SelectedEmployee != null;
        }

        private void SaveToCsv()
        {
            _csvService.SaveEmployees(Employees.ToList());
        }

        private void UpdateTotals()
        {
            var managers = Employees.Count(e => e.IsManager);
            var nonManagers = Employees.Count(e => !e.IsManager);

            TotalManagerCount = $"Total Managers: {managers}";
            TotalNonManagerCount = $"Total Non-Managers: {nonManagers}";
            TotalCount = $"Total Employees: {Employees.Count}";
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}