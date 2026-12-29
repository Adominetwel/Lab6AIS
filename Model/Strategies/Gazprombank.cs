using Shared.DomainObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model.Strategies
{
    public class Gazprombank : IBankService
    {
        public string Name => "Газпромбанк (комиссия 1.5%)";

        /// <summary>
        /// Вычисляет итоговую сумму к выплате за вычетом 1.5% комиссии
        /// </summary>
        /// <param name="baseSalary">Базовый оклад сотрудника</param>
        /// <returns>Сумма после удержания комиссии</returns>
        public double CalculateSalary(double baseSalary) => Math.Round(baseSalary * 0.985, 2);
    }
}
