using Shared.DomainObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model.Decorators
{
    public class IntermediateEnglishSertificate : EmployeeDecorator
    {
        public string ExaminationTitle { get; }
        public int YearOfCertificate { get; }
        public IntermediateEnglishSertificate(IEmployee employee, string examinationTitle, int yearOfCertificate) : base(employee)
        {
            ExaminationTitle = examinationTitle;
            YearOfCertificate = yearOfCertificate;
        }
        public override string GetInfo() => $"{_employee.GetInfo()} | Английский Intermediate: сертификат «{ExaminationTitle}» ({YearOfCertificate} г.)";
    }
}
