using Presentation;
using Shared.DTOs;

namespace ConsoleView
{
    public class ConsoleView
    {
        private readonly MainViewModel _vm;
        public ConsoleView(MainViewModel vm) => _vm = vm;
        /// <summary>
        /// Запускает интерактивный консольный цикл
        /// </summary>
        public async Task RunAsync()
        {
            await _vm.LoadEmployeesAsync();
            while (true)
            {
                Console.WriteLine($"\n=== Сотрудники [{_vm.SelectedStorage.Name}] ===");
                for (int i = 0; i < _vm.Employees.Count; i++)
                {
                    var e = _vm.Employees[i];
                    Console.WriteLine($"{i + 1}. {e.Name} | {e.Info} | Оклад: {e.BaseSalary} -> К выплате: {e.FinalSalary} ({e.BankName})");
                }
                Console.WriteLine("\n1. Добавить сотрудника  \n2. Учёная степень  \n3. Сертификат English  \n4. Сменить банк  \n5. Переключить БД  \n6. Удалить  \n0. Выход");
                Console.Write("Выбор: ");
                var choice = Console.ReadLine();
                if (choice == "0") break;
                switch (choice)
                {
                    case "1": CreateEmployee(); break;
                    case "2": AddDegree(); break;
                    case "3": AddEnglish(); break;
                    case "4": ChangeBank(); break;
                    case "5": SwitchDb(); break;
                    case "6": DeleteEmployee(); break;
                }
                await Task.Delay(100);
                Console.WriteLine($"[Статус]: {_vm.StatusMessage}");
            }
        }
        private void CreateEmployee()
        {
            Console.Write("Имя: "); 
            _vm.NewName = Console.ReadLine() ?? "";
            Console.Write("Оклад: "); 
            if (double.TryParse(Console.ReadLine(), out var sal))
                _vm.NewSalary = sal;
            Console.Write("Должность (0-Engineer, 1-Manager, 2-Scientist): ");
            if (int.TryParse(Console.ReadLine(), out var r) && Enum.IsDefined(typeof(EmployeeRole), r)) 
                _vm.NewRole = (EmployeeRole)r;
            Console.Write("Банк (0-Sberbank, 1-Gazprombank): ");
            if (int.TryParse(Console.ReadLine(), out var b) && Enum.IsDefined(typeof(BankType), b))
                _vm.NewBank = (BankType)b;
            if (_vm.CreateEmployeeCommand.CanExecute(null))
                _vm.CreateEmployeeCommand.Execute(null);
        }
        private bool SelectEmployee()
        {
            Console.Write("Номер сотрудника из списка: ");
            if (int.TryParse(Console.ReadLine(), out var idx) && idx >= 1 && idx <= _vm.Employees.Count)
            {
                _vm.SelectedEmployee = _vm.Employees[idx - 1];
                return true;
            }
            Console.WriteLine("Неверный номер.");
            return false;
        }
        private void AddDegree()
        {
            if (!SelectEmployee()) return;
            Console.Write("Область наук: "); 
            _vm.ScienceArea = Console.ReadLine() ?? "";
            Console.Write("Тема диссертации: "); 
            _vm.DissertationTitle = Console.ReadLine() ?? "";
            Console.Write("Год защиты: "); 
            if (int.TryParse(Console.ReadLine(), out var y)) 
                _vm.DegreeYear = y;
            if (_vm.AddDegreeCommand.CanExecute(null))
                _vm.AddDegreeCommand.Execute(null);
        }
        private void AddEnglish()
        {
            if (!SelectEmployee()) return;
            Console.Write("Название сертификата: "); _vm.ExamTitle = Console.ReadLine() ?? "";
            Console.Write("Год сертификата: "); if (int.TryParse(Console.ReadLine(), out var y)) _vm.CertificateYear = y;
            if (_vm.AddEnglishCommand.CanExecute(null))
                _vm.AddEnglishCommand.Execute(null);
        }
        private void ChangeBank()
        {
            if (!SelectEmployee()) return;
            Console.Write("Новый банк (0-Sberbank, 1-Gazprombank): ");
            if (int.TryParse(Console.ReadLine(), out var b) && Enum.IsDefined(typeof(BankType), b)) 
                _vm.TargetBank = (BankType)b;
            if (_vm.ChangeBankCommand.CanExecute(null)) 
                _vm.ChangeBankCommand.Execute(null);
        }
        private void SwitchDb()
        {
            for (int i = 0; i < _vm.AvailableStorages.Count; i++)
                Console.WriteLine($"{i + 1}. {_vm.AvailableStorages[i].Name}");
            Console.Write("Выберите хранилище: ");
            if (int.TryParse(Console.ReadLine(), out var idx) && idx >= 1 && idx <= _vm.AvailableStorages.Count)
                _vm.SelectedStorage = _vm.AvailableStorages[idx - 1];
        }

        private void DeleteEmployee()
        {
            if (!SelectEmployee()) return;
            if (_vm.DeleteEmployeeCommand.CanExecute(null))
                _vm.DeleteEmployeeCommand.Execute(null);
        }
    }
}