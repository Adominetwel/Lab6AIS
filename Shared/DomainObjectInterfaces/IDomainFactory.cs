using Shared.DomainObjects;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DomainObjectInterfaces
{
    public interface IDomainFactory
    {
        /// <summary>
        /// Создаёт стратегию банковского сервиса по её типу
        /// </summary>
        /// <param name="bankType">Тип банковского сервиса</param>
        /// <returns>Экземпляр банка</returns>
        IBankService CreateBank(BankType bankType);

        /// <summary>
        /// Создаёт базовый объект сотрудника выбранной должности
        /// </summary>
        /// <param name="id">Уникальный идентификатор сотрудника</param>
        /// <param name="name">Имя сотрудника</param>
        /// <param name="baseSalary">Базовый оклад</param>
        /// <param name="role">Должность сотрудника</param>
        /// <param name="bank">Банковский сервис</param>
        /// <returns>Экземпляр сотрудника</returns>
        IEmployee CreateEmployee(Guid id, string name, double baseSalary, EmployeeRole role, IBankService bank);

        /// <summary>
        /// Оборачивает сотрудника в декоратор учёной степени
        /// </summary>
        /// <param name="inner">Оборачиваемый сотрудник</param>
        /// <param name="scienceArea">Область наук</param>
        /// <param name="dissertationTitle">Тема диссертационной работы</param>
        /// <param name="year">Год защиты диссертации</param>
        /// <returns>Декорированный объект сотрудника</returns>
        IEmployee WrapAcademicDegree(IEmployee inner, string scienceArea, string dissertationTitle, int year);

        /// <summary>
        /// Оборачивает сотрудника в декоратор сертификата английского языка уровня Intermediate
        /// </summary>
        /// <param name="inner">Оборачиваемый сотрудник</param>
        /// <param name="examinationTitle">Наименование сертификата</param>
        /// <param name="yearOfCertificate">Год получения сертификата</param>
        /// <returns>Декорированный объект сотрудника </returns>
        IEmployee WrapEnglishCertificate(IEmployee inner, string examinationTitle, int yearOfCertificate);
    }
}
