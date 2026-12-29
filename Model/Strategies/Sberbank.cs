using Shared.DomainObjects;

namespace Model.Strategies
{
    public class Sberbank : IBankService
    {
        public string Name => "Спёрбанк (комиссия 1%)";

        /// <summary>
        /// Вычисляет итоговую сумму к выплате за вычетом 1% комиссии
        /// </summary>
        /// <param name="baseSalary">Базовый оклад сотрудника</param>
        /// <returns>Сумма после удержания комиссии</returns>
        public double CalculateSalary(double baseSalary) => Math.Round(baseSalary * 0.99, 2);
    }
}
