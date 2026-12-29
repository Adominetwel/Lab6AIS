using Shared.DomainObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model.Decorators
{
    public class AcademicDegree : EmployeeDecorator
    {
        public string ScienceArea { get; }
        public string DissertationTitle { get; }
        public int Year { get; }
        public AcademicDegree(IEmployee employee, string scienceArea, string dissertationTitle, int year) : base(employee)
        {
            ScienceArea = scienceArea;
            DissertationTitle = dissertationTitle;
            Year = year;
        }
        public override string GetInfo() => $"{_employee.GetInfo()} | Учёная степень: {ScienceArea}, тема {DissertationTitle} ({Year} г.)";
    }
}
