using DAL.Records;
using Shared.DomainObjectInterfaces;
using Shared.DomainObjects;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL
{
    internal static class EmployeeChainMapper
    {
        /// <summary>
        /// Разбирает доменного сотрудника и цепочку его декораторов в плоскую запись для хранения
        /// </summary>
        /// <param name="employee">Доменный объект сотрудника</param>
        /// <returns>Запись о рабочем</returns>
        public static EmployeeRecord ToRecord(IEmployee employee)
        {
            var decorators = new List<DecoratorRecord>();
            IEmployee current = employee;
            while (current.GetType().GetProperty("InnerEmployee")?.GetValue(current) is IEmployee inner)
            {
                decorators.Add(ExtractDecorator(current));
                current = inner;
            }
            decorators.Reverse();
            return new EmployeeRecord
            {
                Id = current.Id,
                Name = current.Name,
                BaseSalary = current.BaseSalary,
                Role = Enum.Parse<EmployeeRole>(current.GetType().Name),
                Bank = Enum.Parse<BankType>(current.BankService.GetType().Name),
                Decorators = decorators
            };
        }
        /// <summary>
        /// Воссоздаёт доменного сотрудника с банковской стратегией и цепочкой декораторов из записи хранилища
        /// </summary>
        /// <param name="record">Запись о рабочем</param>
        /// <param name="factory">Фабрика доменных объектов</param>
        /// <returns>Восстановленный объект сотрудника</returns>
        public static IEmployee ToDomain(EmployeeRecord record, IDomainFactory factory)
        {
            var bank = factory.CreateBank(record.Bank);
            IEmployee employee = factory.CreateEmployee(record.Id, record.Name, record.BaseSalary, record.Role, bank);
            foreach (var d in record.Decorators)
            {
                employee = d.Type switch
                {
                    "Degree" => factory.WrapAcademicDegree(employee, d.ScienceArea!, d.DissertationTitle!, d.Year!.Value),
                    "English" => factory.WrapEnglishCertificate(employee, d.ExaminationTitle!, d.YearOfCertificate!.Value),
                    _ => throw new InvalidOperationException($"Неизвестный декоратор: {d.Type}")
                };
            }
            return employee;
        }
        private static DecoratorRecord ExtractDecorator(IEmployee decorator)
        {
            var type = decorator.GetType();
            return type.Name switch
            {
                "AcademicDegree" => new DecoratorRecord
                {
                    Type = "Degree",
                    ScienceArea = (string)type.GetProperty("ScienceArea")!.GetValue(decorator)!,
                    DissertationTitle = (string)type.GetProperty("DissertationTitle")!.GetValue(decorator)!,
                    Year = (int)type.GetProperty("Year")!.GetValue(decorator)!
                },
                "IntermediateEnglishSertificate" => new DecoratorRecord
                {
                    Type = "English",
                    ExaminationTitle = (string)type.GetProperty("ExaminationTitle")!.GetValue(decorator)!,
                    YearOfCertificate = (int)type.GetProperty("YearOfCertificate")!.GetValue(decorator)!
                },
                _ => throw new InvalidOperationException($"Неподдерживаемый декоратор: {type.Name}")
            };
        }
    }
}
