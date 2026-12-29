namespace DAL.Records
{
    internal class DecoratorRecord
    {
        public string Type { get; set; } = string.Empty;
        public string? ScienceArea { get; set; }
        public string? DissertationTitle { get; set; }
        public int? Year { get; set; }
        public string? ExaminationTitle { get; set; }
        public int? YearOfCertificate { get; set; }
    }
}
