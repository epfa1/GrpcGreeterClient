using System.ComponentModel;

namespace GprcGreeterClientView.ViewModels
{
    public class EmployeeViewModel : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string? firstName;
        public string? FirstName
        {
            get => firstName;
            set
            {
                if (firstName != value)
                {
                    firstName = value;
                    NotifyPropertyChanged(nameof(FirstName));
                }
            }
        }

        private string? lastName;
        public string? LastName
        {
            get => lastName;
            set
            {
                if (lastName != value)
                {
                    lastName = value;
                    NotifyPropertyChanged(nameof(LastName));
                }
            }
        }

        private string? email;
        public string? Email
        {
            get => email;
            set
            {
                if (email != value)
                {
                    email = value;
                    NotifyPropertyChanged(nameof(Email));
                }
            }
        }
        private string? phoneNumber;
        public string? PhoneNumber
        {
            get => phoneNumber;
            set
            {
                if (phoneNumber != value)
                {
                    phoneNumber = value;
                    NotifyPropertyChanged(nameof(PhoneNumber));
                }
            }
        }

        private DateTime hireDate;
        public DateTime HireDate
        {
            get => hireDate;
            set
            {
                if (hireDate != value)
                {
                    hireDate = value;
                    NotifyPropertyChanged(nameof(HireDate));
                }
            }
        }

        private decimal salary;
        public decimal Salary
        {
            get => salary;
            set
            {
                if (salary != value)
                {
                    salary = value;
                    NotifyPropertyChanged(nameof(Salary));
                }
            }
        }

        private bool isActive;
        public bool IsActive
        {
            get => isActive;
            set
            {
                if (isActive != value)
                {
                    isActive = value;
                    NotifyPropertyChanged(nameof(IsActive));
                }
            }
        }

        [Browsable(false)]
        public List<DepartementViewModel> DepartementViewModels { get; set; } = [];

        [DisplayName("Departments")]
        public string DepartmentNames => string.Join(", ", DepartementViewModels.Select(department => department.Name));

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void NotifyPropertyChanged(string info)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(info));
        }
    }
}
