using Shared.DomainObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model.Entities
{
    public class Engineer : Employee
    {
        public Engineer(string name, double baseSalary, IBankService bankService, Guid? id = null) : base(name, baseSalary, bankService, id) { }
        public override string GetInfo() => "Инженер";
    }
}
