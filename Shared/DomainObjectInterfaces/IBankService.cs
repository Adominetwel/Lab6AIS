namespace Shared.DomainObjects
{
    public interface IBankService
    {
        string Name { get; }
        /// <summary>
        /// Вычисляет итоговую сумму к перечислению сотруднику после вычета комиссии банка
        /// </summary>
        /// <param name="grossSalary">Начисленная зарплата до вычета комиссии банка</param>
        /// <returns>Сумма к выплате</returns>
        double CalculateSalary(double grossSalary);
    }
}
