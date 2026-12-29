using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public record EmployeeViewDto(Guid Id, string Name, string Info, double BaseSalary, double FinalSalary, string BankName);
}
