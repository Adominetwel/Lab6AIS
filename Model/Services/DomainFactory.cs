using Model.Decorators;
using Model.Entities;
using Model.Strategies;
using Shared.DomainObjectInterfaces;
using Shared.DomainObjects;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model.Services
{
    public class DomainFactory : IDomainFactory
    {
        public IBankService CreateBank(BankType bankType) => bankType switch
        {
            BankType.Sberbank => new Sberbank(),
            BankType.Gazprombank => new Gazprombank(),
            _ => throw new ArgumentOutOfRangeException(nameof(bankType))
        };
        public IEmployee CreateEmployee(Guid id, string name, double baseSalary, EmployeeRole role, IBankService bank) =>
            role switch
            {
                EmployeeRole.Engineer => new Engineer(name, baseSalary, bank, id),
                EmployeeRole.Manager => new Manager(name, baseSalary, bank, id),
                EmployeeRole.Scientist => new Scientist(name, baseSalary, bank, id),
                _ => throw new ArgumentOutOfRangeException(nameof(role))
            };
        public IEmployee WrapAcademicDegree(IEmployee inner, string scienceArea, string dissertationTitle, int year) => new AcademicDegree(inner, scienceArea, dissertationTitle, year);
        public IEmployee WrapEnglishCertificate(IEmployee inner, string examinationTitle, int yearOfCertificate) => new IntermediateEnglishSertificate(inner, examinationTitle, yearOfCertificate);
    }
}
