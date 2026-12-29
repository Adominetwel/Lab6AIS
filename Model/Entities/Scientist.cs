using Shared.DomainObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model.Entities
{
    public class Scientist : Employee
    {
        public Scientist(string name, double baseSalary, IBankService bankService, Guid? id = null) : base(name, baseSalary, bankService, id) { }
        public override string GetInfo() => "Научный сотрудник";
    }
}
