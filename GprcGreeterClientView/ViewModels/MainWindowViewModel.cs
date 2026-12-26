using GprcGreeterClientView.Command;
using GprcGreeterClientView.Mappers;
using Grpc.Net.Client;
using GrpcGreeter;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace GprcGreeterClientView.ViewModels
{

    public partial class MainWindowViewModel
    {
        public static bool CanExecute => true;

        private readonly EmployeeService.EmployeeServiceClient employeeClient;
        private readonly GrpcChannel grpcChannel;
        private readonly Mapper mapper = new();

        public ObservableCollection<EmployeeViewModel> EmployeViewModels { get; set; } = [];

        private ICommand? getEmployeesCommand;
        public ICommand? GetEmployeesCommand
        {
            get
            {
                return getEmployeesCommand ??= new CommandHandler(async () => await GetEmployees(), () => CanExecute);
            }
        }


        private async Task GetEmployees()
        {
            var employeeListReply = await employeeClient.GetEmployeeListAsync(new Empty());
            foreach (var employee in employeeListReply.Employees)
            {
                EmployeViewModels.Add(mapper.ToEmployeeViewModel(employee));
            }
        }


        public MainWindowViewModel()   
        {
            // Create a gRPC channel to the server
            grpcChannel = GrpcChannel.ForAddress("https://localhost:7058");

            // Create a gRPC client for the EmployeeService
            employeeClient = new EmployeeService.EmployeeServiceClient(grpcChannel);
        }
    }
}
