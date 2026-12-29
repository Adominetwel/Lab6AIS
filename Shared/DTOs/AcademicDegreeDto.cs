using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public record AcademicDegreeDto(Guid EmployeeId, string ScienceArea, string DissertationTitle, int Year);
}
