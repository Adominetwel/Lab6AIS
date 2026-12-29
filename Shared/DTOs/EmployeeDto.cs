using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public record EmployeeDto(string Name, double BaseSalary, EmployeeRole Role, BankType Bank);
}
