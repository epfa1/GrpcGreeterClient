using GprcGreeterClientView.ViewModels;
using Google.Protobuf.WellKnownTypes;
using GrpcGreeter;
using Riok.Mapperly.Abstractions;

namespace GprcGreeterClientView.Mappers
{
    [Mapper]
    public partial class Mapper
    {
        [MapProperty(nameof(Employee.HireDate), nameof(EmployeeViewModel.HireDate), Use = nameof(ToDateTime))]
        [MapProperty(nameof(Employee.Departements), nameof(EmployeeViewModel.DepartementViewModels))]
        public partial EmployeeViewModel ToEmployeeViewModel(Employee source);

        [MapProperty(nameof(EmployeeViewModel.HireDate), nameof(Employee.HireDate), Use = nameof(ToTimestamp))]
        [MapProperty(nameof(EmployeeViewModel.DepartementViewModels), nameof(Employee.Departements))]
        public partial Employee ToEmployee(EmployeeViewModel source);

        public partial DepartementViewModel ToDepartementViewModel(Departement source);

        public partial Departement ToDepartement(DepartementViewModel source);

        private static DateTime ToDateTime(Timestamp? source) =>
            source?.ToDateTime() ?? DateTime.MinValue;

        private static Timestamp ToTimestamp(DateTime source) =>
            Timestamp.FromDateTime(source.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(source, DateTimeKind.Utc)
                : source.ToUniversalTime());
    }
}
