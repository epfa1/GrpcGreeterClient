using Grpc.Net.Client;
using GrpcGreeter;
using GrpcGreeterClient;

// Create a gRPC channel to the server
using var channel = GrpcChannel.ForAddress("https://localhost:7058");

// Create a gRPC client for the Greeter service
var client = new Greeter.GreeterClient(channel);

// Call the SayHello method
var reply = await client.SayHelloAsync(new HelloRequest { Name = "GreeterClient" });
Console.WriteLine($"Greeting: {reply.Message}");

// Create a gRPC client for the EmployeeService
var employeeClient = new EmployeeService.EmployeeServiceClient(channel);

// List of departments to be used for employees
List<Departement> departements = [
    new Departement { Id = 1, Name = "Engineering" },
    new Departement { Id = 2, Name = "Human Resources" },
    new Departement { Id = 3, Name = "Marketing" }
];

// Add first employee and read it back
var employeeToAdd = new Employee
{
    Id = 1,
    FirstName = "Ada",
    LastName = "Lovelace",
    Email = "ada@example.com",
    PhoneNumber = "555-0100",
    Salary = 75000,
    IsActive = true,
    Departements = { departements[0], departements[1] }
};
Employee? addedEmployee = null;
Employee? employeeReply = null;

try
{
    addedEmployee = await employeeClient.AddEmployeeAsync(employeeToAdd);
    Console.WriteLine($"Added employee: {addedEmployee.FirstName} {addedEmployee.LastName}");
}
catch (Grpc.Core.RpcException ex) when (ex.StatusCode == Grpc.Core.StatusCode.AlreadyExists)
{
    Console.WriteLine($"Employee with ID {employeeToAdd.Id} already exists. Skipping addition.");
}
if (addedEmployee != null)
{
    employeeReply = await employeeClient.GetEmployeeAsync(new Employee { Id = addedEmployee.Id });
    Console.WriteLine($"Read employee: {employeeReply.FirstName} {employeeReply.LastName}");
}

// Add the second employee and read it back
employeeToAdd = new Employee
{
    Id = 2,
    FirstName = "Edith",
    LastName = "Lovelace",
    Email = "edith@example.com",
    PhoneNumber = "555-0120",
    Salary = 85000,
    IsActive = false,
    Departements = { departements[1], departements[2] }
};

try
{
    addedEmployee = await employeeClient.AddEmployeeAsync(employeeToAdd);
    Console.WriteLine($"Added employee: {addedEmployee.FirstName} {addedEmployee.LastName}");
}
catch (Grpc.Core.RpcException ex) when (ex.StatusCode == Grpc.Core.StatusCode.AlreadyExists)
{
    Console.WriteLine($"Employee with ID {employeeToAdd.Id} already exists. Skipping addition.");
}
if (addedEmployee != null)
{
    employeeReply = await employeeClient.GetEmployeeAsync(new Employee { Id = addedEmployee.Id });
    Console.WriteLine($"Read employee: {employeeReply.FirstName} {employeeReply.LastName}");
}


// List all employees and their departments
Console.WriteLine("List of Employees and their departments:");
var employeeListReply = await employeeClient.GetEmployeeListAsync(new Empty());
employeeListReply.Employees.ToList().ForEach(e =>
{
    Console.WriteLine($" Employee: {e.FirstName} {e.LastName}, Email: {e.Email}, Phone: {e.PhoneNumber}, Salary: {e.Salary}, Active: {e.IsActive}");
    e.Departements.ToList().ForEach(d =>
    {
        Console.WriteLine($"  Departement: {d.Name}");
    });
});

// change employee salary and read it back
employeeToAdd.Salary = 90000;
Console.WriteLine($"Updating employee salary from {employeeToAdd.FirstName} to {employeeToAdd.Salary}");
var updatedEmployee = await employeeClient.UpdateEmployeeAsync(employeeToAdd);
Console.WriteLine($"Read employee: {updatedEmployee.FirstName} {updatedEmployee.LastName} {updatedEmployee.Salary}");

// delete employee
await employeeClient.DeleteEmployeeAsync(new Employee { Id = updatedEmployee.Id });
Console.WriteLine($"Deleted employee: {updatedEmployee.FirstName} {updatedEmployee.LastName}");

// List all employees and their departments
Console.WriteLine("List of Employees and their departments:");
employeeListReply = await employeeClient.GetEmployeeListAsync(new Empty());
employeeListReply.Employees.ToList().ForEach(e =>
{
    Console.WriteLine($" Employee: {e.FirstName} {e.LastName}, Email: {e.Email}, Phone: {e.PhoneNumber}, Salary: {e.Salary}, Active: {e.IsActive}");
    e.Departements.ToList().ForEach(d =>
    {
        Console.WriteLine($"  Departement: {d.Name}");
    });
});

// clear all employees
Console.WriteLine("Clearing all employees...");
var clearResponse = await employeeClient.ClearEmployeeListAsync(new Empty());

if(clearResponse.Value)
{
    Console.WriteLine("All employees deleted successfully.");
}
else
{
    Console.WriteLine("Failed to delete all employees.");
}


Console.WriteLine("Press any key to exit...");
Console.ReadKey();

