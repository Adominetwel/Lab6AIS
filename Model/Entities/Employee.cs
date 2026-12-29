using Shared.DomainObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model.Entities
{
    public abstract class Employee : IEmployee
    {
        public virtual Guid Id { get; protected set; }
        public virtual string Name { get; set; }
        public virtual double BaseSalary { get; set; }
        public virtual IBankService BankService { get; set; }
        protected Employee()
        {
            Name = string.Empty;
            BankService = null!;
        }
        protected Employee(string name, double baseSalary, IBankService bankService, Guid? id = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя сотрудника не может быть пустым.", nameof(name));
            if (baseSalary < 0)
                throw new ArgumentException("Оклад не может быть отрицательным.", nameof(baseSalary));

            Id = id ?? Guid.NewGuid();
            Name = name;
            BaseSalary = baseSalary;
            BankService = bankService ?? throw new ArgumentNullException(nameof(bankService));
        }
        public abstract string GetInfo();
        public virtual double CalculateSalary() => BankService.CalculateSalary(BaseSalary);
    }
}
