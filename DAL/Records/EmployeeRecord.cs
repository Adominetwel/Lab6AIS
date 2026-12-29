using System;
using System.Collections.Generic;
using Shared.DTOs;

namespace DAL.Records
{
    internal class EmployeeRecord
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double BaseSalary { get; set; }
        public EmployeeRole Role { get; set; }
        public BankType Bank { get; set; }
        public List<DecoratorRecord> Decorators { get; set; } = new();
    }
}
