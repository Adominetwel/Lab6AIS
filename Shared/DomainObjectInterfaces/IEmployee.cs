using Shared.DomainObjectInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DomainObjects
{
    public interface IEmployee : IDomainObject
    {
        /// <summary>
        /// Имя сотрудника.
        /// </summary>
        string Name { get; set; }

        /// <summary>
        /// Базовый месячный оклад сотрудника.
        /// </summary>
        double BaseSalary { get; set; }

        /// <summary>
        /// Текущий банковский сервис для перечисления зарплаты (меняется «на лету»).
        /// </summary>
        IBankService BankService { get; set; }

        /// <summary>
        /// Возвращает название должности и информацию обо всех применённых декораторах.
        /// </summary>
        /// <returns>Строка с информацией о сотруднике.</returns>
        string GetInfo();

        /// <summary>
        /// Вычисляет итоговую зарплату сотрудника с учётом комиссии выбранного банка.
        /// </summary>
        /// <returns>Сумма к перечислению на карту.</returns>
        double CalculateSalary();
    }
}
