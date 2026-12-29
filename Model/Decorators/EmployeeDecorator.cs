using Model.Entities;
using Shared.DomainObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model.Decorators
{
    public abstract class EmployeeDecorator : Employee
    {
        protected readonly Employee _employee;
        public IEmployee InnerEmployee => _employee;
        protected EmployeeDecorator(IEmployee employee)
        {
            _employee = employee as Employee ?? throw new ArgumentException("Декорируемый объект должен быть наследником Employee.", nameof(employee));
        }
        public override Guid Id => _employee.Id;
        public override string Name
        {
            get => _employee.Name;
            set => _employee.Name = value;
        }
        public override double BaseSalary
        {
            get => _employee.BaseSalary;
            set => _employee.BaseSalary = value;
        }
        public override IBankService BankService
        {
            get => _employee.BankService;
            set => _employee.BankService = value;
        }
        public override double CalculateSalary() => _employee.CalculateSalary();
        public override string GetInfo() => _employee.GetInfo();
    }

}
