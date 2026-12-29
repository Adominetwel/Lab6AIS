using Shared.DALInterfaces.UnitOfWork;
using Shared.DTOs;
using Shared.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace Presentation
{
    public class MainViewModel : ObservableObject
    {
        private readonly IEmployeeService _service;
        public ObservableCollection<EmployeeViewDto> Employees { get; } = new();
        public IReadOnlyList<IStorageProvider> AvailableStorages => _service.AvailableStorages;
        public IReadOnlyList<EmployeeRole> Roles { get; } = Enum.GetValues<EmployeeRole>();
        public IReadOnlyList<BankType> Banks { get; } = Enum.GetValues<BankType>();
        private IStorageProvider _selectedStorage;
        public IStorageProvider SelectedStorage
        {
            get => _selectedStorage;
            set { if (SetProperty(ref _selectedStorage, value)) _ = SwitchStorageInternalAsync(value); }
        }
        private EmployeeViewDto? _selectedEmployee;
        public EmployeeViewDto? SelectedEmployee
        {
            get => _selectedEmployee;
            set => SetProperty(ref _selectedEmployee, value);
        }
        private string _newName = string.Empty;
        public string NewName { get => _newName; set => SetProperty(ref _newName, value); }
        private double _newSalary = 50000;
        public double NewSalary { get => _newSalary; set => SetProperty(ref _newSalary, value); }
        private EmployeeRole _newRole = EmployeeRole.Engineer;
        public EmployeeRole NewRole { get => _newRole; set => SetProperty(ref _newRole, value); }
        private BankType _newBank = BankType.Sberbank;
        public BankType NewBank { get => _newBank; set => SetProperty(ref _newBank, value); }
        private BankType _targetBank = BankType.Gazprombank;
        public BankType TargetBank { get => _targetBank; set => SetProperty(ref _targetBank, value); }
        private string _scienceArea = string.Empty;
        public string ScienceArea { get => _scienceArea; set => SetProperty(ref _scienceArea, value); }
        private string _dissertationTitle = string.Empty;
        public string DissertationTitle { get => _dissertationTitle; set => SetProperty(ref _dissertationTitle, value); }
        private int _degreeYear = 2024;
        public int DegreeYear { get => _degreeYear; set => SetProperty(ref _degreeYear, value); }
        private string _examTitle = string.Empty;
        public string ExamTitle { get => _examTitle; set => SetProperty(ref _examTitle, value); }
        private int _certificateYear = 2024;
        public int CertificateYear { get => _certificateYear; set => SetProperty(ref _certificateYear, value); }
        private string _statusMessage = "Готово к работе";
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }
        public ICommand LoadCommand { get; }
        public ICommand CreateEmployeeCommand { get; }
        public ICommand DeleteEmployeeCommand { get; }
        public ICommand ChangeBankCommand { get; }
        public ICommand AddDegreeCommand { get; }
        public ICommand AddEnglishCommand { get; }
        public MainViewModel(IEmployeeService service)
        {
            _service = service;
            _selectedStorage = _service.CurrentStorage;
            LoadCommand = new AsyncRelayCommand(LoadEmployeesAsync);
            CreateEmployeeCommand = new AsyncRelayCommand(CreateEmployeeAsync, () => !string.IsNullOrWhiteSpace(NewName) && NewSalary >= 0);
            DeleteEmployeeCommand = new AsyncRelayCommand(DeleteEmployeeAsync, () => SelectedEmployee != null);
            ChangeBankCommand = new AsyncRelayCommand(ChangeBankAsync, () => SelectedEmployee != null);
            AddDegreeCommand = new AsyncRelayCommand(AddDegreeAsync, () => SelectedEmployee != null && !string.IsNullOrWhiteSpace(ScienceArea) && !string.IsNullOrWhiteSpace(DissertationTitle));
            AddEnglishCommand = new AsyncRelayCommand(AddEnglishAsync, () => SelectedEmployee != null && !string.IsNullOrWhiteSpace(ExamTitle));
        }
        public async Task LoadEmployeesAsync()
        {
            try
            {
                var list = await _service.GetAllEmployeesAsync();
                Employees.Clear();
                foreach (var item in list) Employees.Add(item);
                StatusMessage = $"Загружено записей: {Employees.Count} ({CurrentStorageName})";
            }
            catch (Exception ex) { StatusMessage = $"Ошибка загрузки: {ex.Message}"; }
        }
        private string CurrentStorageName => _service.CurrentStorage.Name;
        private async Task SwitchStorageInternalAsync(IStorageProvider storage)
        {
            try { await _service.SwitchStorageAsync(storage); await LoadEmployeesAsync(); }
            catch (Exception ex) { StatusMessage = $"Ошибка переключения БД: {ex.Message}"; }
        }
        private async Task CreateEmployeeAsync()
        {
            try
            {
                await _service.CreateEmployeeAsync(new EmployeeDto(NewName, NewSalary, NewRole, NewBank));
                NewName = string.Empty;
                await LoadEmployeesAsync();
                StatusMessage = "Сотрудник успешно добавлен.";
            }
            catch (Exception ex) { StatusMessage = $"Ошибка: {ex.Message}"; }
        }

        private async Task DeleteEmployeeAsync()
        {
            if (SelectedEmployee == null) return;
            try { await _service.DeleteEmployeeAsync(SelectedEmployee.Id); await LoadEmployeesAsync(); StatusMessage = "Сотрудник удалён."; }
            catch (Exception ex) { StatusMessage = $"Ошибка: {ex.Message}"; }
        }

        private async Task ChangeBankAsync()
        {
            if (SelectedEmployee == null) return;
            try
            {
                await _service.ChangeBankStrategyAsync(SelectedEmployee.Id, TargetBank);
                await LoadEmployeesAsync();
                StatusMessage = $"Банк изменён на {TargetBank}.";
            }
            catch (Exception ex) { StatusMessage = $"Ошибка: {ex.Message}"; }
        }

        private async Task AddDegreeAsync()
        {
            if (SelectedEmployee == null) return;
            try
            {
                await _service.AddAcademicDegreeAsync(new AcademicDegreeDto(SelectedEmployee.Id, ScienceArea, DissertationTitle, DegreeYear));
                ScienceArea = string.Empty;
                DissertationTitle = string.Empty;
                await LoadEmployeesAsync();
                StatusMessage = "Декоратор «Учёная степень» применён.";
            }
            catch (Exception ex) { StatusMessage = $"Ошибка: {ex.Message}"; }
        }

        private async Task AddEnglishAsync()
        {
            if (SelectedEmployee == null) return;
            try
            {
                await _service.AddEnglishCertificateAsync(new EnglishCertificateDto(SelectedEmployee.Id, ExamTitle, CertificateYear));
                ExamTitle = string.Empty;
                await LoadEmployeesAsync();
                StatusMessage = "Декоратор «Английский Intermediate» применён.";
            }
            catch (Exception ex) { StatusMessage = $"Ошибка: {ex.Message}"; }
        }
    }
}
