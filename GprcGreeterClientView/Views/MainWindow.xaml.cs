using GprcGreeterClientView.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace GprcGreeterClientView
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(MainWindowViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private void EmployeesDataGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == nameof(EmployeeViewModel.DepartementViewModels))
            {
                e.Cancel = true;
            }
            else if (e.PropertyName == nameof(EmployeeViewModel.DepartmentNames))
            {
                e.Column.Header = "Departments";
            }
        }
    }
}