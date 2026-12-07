using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repository;

    public Menu() : this(AppContextInitializer.CreateRepository())
    {
    }

    public Menu(Repository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public void Run()
    {
        try
        {
            bool exit = false;
            while (!exit)
            {
                ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
                Console.WriteLine("1. Управление компаниями");
                Console.WriteLine("2. Управление сотрудниками");
                Console.WriteLine("3. Просмотр данных");
                Console.WriteLine("4. Очистка всех данных");
                Console.WriteLine("5. Выход");

                switch (ConsoleInput.ReadInt("Выберите пункт: "))
                {
                    case 1: CompaniesMenu(); break;
                    case 2: EmployeesMenu(); break;
                    case 3: ShowData(); break;
                    case 4: ClearAll(); break;
                    case 5: exit = true; break;
                    default:
                        ViewUtils.PrintError("Нет такого пункта меню.");
                        ConsoleInput.Pause();
                        break;
                }
            }
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine();
            ViewUtils.PrintMessage("Ввод завершён. Выход из приложения.");
        }
        finally
        {
            _repository.Context.Dispose();
        }
    }


    private void CompaniesMenu()
    {
        bool back = false;
        while (!back)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");

            switch (ConsoleInput.ReadInt("Выберите пункт: "))
            {
                case 1: AddCompany(); break;
                case 2: ShowCompanies(); break;
                case 3: UpdateCompany(); break;
                case 4: RemoveCompany(); break;
                case 5: back = true; break;
                default:
                    ViewUtils.PrintError("Нет такого пункта меню.");
                    ConsoleInput.Pause();
                    break;
            }
        }
    }

    private void AddCompany()
    {
        var name = ConsoleInput.ReadString("Название компании: ");
        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Название не может быть пустым.");
        }
        else
        {
            var company = _repository.AddCompany(name.Trim());
            if (company is null)
                ViewUtils.PrintError("Не удалось создать компанию.");
            else
                ViewUtils.PrintMessage($"Компания создана: [ID: {company.Id}] {company.Name}");
        }
        ConsoleInput.Pause();
    }

    private void ShowCompanies()
    {
        var companies = _repository.GetCompanies().ToList();
        if (companies.Count == 0)
            ViewUtils.PrintMessage("Компаний пока нет.");
        foreach (var company in companies)
            ViewUtils.PrintCompanyInfo(company);
        ConsoleInput.Pause();
    }

    private void UpdateCompany()
    {
        int id = ConsoleInput.ReadPositiveInt("ID компании: ");
        var company = _repository.GetCompany(id);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            ConsoleInput.Pause();
            return;
        }

        var newName = ConsoleInput.ReadString($"Новое название (сейчас «{company.Name}»): ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            ViewUtils.PrintError("Название не может быть пустым. Действие отменено.");
        }
        else
        {
            var updated = _repository.UpdateCompany(new Company(newName.Trim(), company.Id));
            if (updated is null)
                ViewUtils.PrintError("Компания не найдена.");
            else
                ViewUtils.PrintMessage($"Компания обновлена: [ID: {updated.Id}] {updated.Name}");
        }
        ConsoleInput.Pause();
    }

    private void RemoveCompany()
    {
        int id = ConsoleInput.ReadPositiveInt("ID компании: ");
        var company = _repository.GetCompany(id);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
        }
        else if (ConsoleInput.Confirm($"Удалить компанию «{company.Name}» вместе с сотрудниками? Подтвердите удаление: y/n"))
        {
            _repository.RemoveCompany(company);
            ViewUtils.PrintMessage("Компания удалена.");
        }
        else
        {
            ViewUtils.PrintMessage("Действие отменено.");
        }
        ConsoleInput.Pause();
    }


    private void EmployeesMenu()
    {
        bool back = false;
        while (!back)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");

            switch (ConsoleInput.ReadInt("Выберите пункт: "))
            {
                case 1: AddEmployee(); break;
                case 2: ShowEmployees(); break;
                case 3: UpdateEmployee(); break;
                case 4: RemoveEmployee(); break;
                case 5: back = true; break;
                default:
                    ViewUtils.PrintError("Нет такого пункта меню.");
                    ConsoleInput.Pause();
                    break;
            }
        }
    }

    private void AddEmployee()
    {
        int companyId = ConsoleInput.ReadPositiveInt("ID компании: ");
        var company = _repository.GetCompany(companyId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            ConsoleInput.Pause();
            return;
        }

        var name = ConsoleInput.ReadString("Имя сотрудника: ");
        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Имя не может быть пустым.");
        }
        else
        {
            var employee = _repository.AddEmployee(name.Trim(), company.Id);
            if (employee is null)
                ViewUtils.PrintError("Не удалось создать сотрудника.");
            else
                ViewUtils.PrintMessage($"Сотрудник создан: [Emp.ID: {employee.Id}] {employee.Name} (компания «{company.Name}»)");
        }
        ConsoleInput.Pause();
    }

    private void ShowEmployees()
    {
        int companyId = ConsoleInput.ReadPositiveInt("ID компании: ");
        var company = _repository.GetCompany(companyId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
        }
        else
        {
            ViewUtils.PrintCompanyInfo(company);
            var employees = _repository.GetEmployees(company).ToList();
            if (employees.Count == 0)
                ViewUtils.PrintMessage("  Сотрудников нет.");
            foreach (var employee in employees)
                ViewUtils.PrintEmployeeInfo(employee);
        }
        ConsoleInput.Pause();
    }

    private void UpdateEmployee()
    {
        if (!TryFindEmployee(out var company, out var employee))
        {
            ConsoleInput.Pause();
            return;
        }

        var newName = ConsoleInput.ReadString($"Новое имя (сейчас «{employee.Name}»): ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            ViewUtils.PrintError("Имя не может быть пустым. Действие отменено.");
        }
        else
        {
            var updated = _repository.UpdateEmployee(new Employee(newName.Trim(), employee.Id, company), company);
            if (updated is null)
                ViewUtils.PrintError("Сотрудник не найден.");
            else
                ViewUtils.PrintMessage($"Сотрудник обновлён: [Emp.ID: {updated.Id}] {updated.Name}");
        }
        ConsoleInput.Pause();
    }

    private void RemoveEmployee()
    {
        if (!TryFindEmployee(out var company, out var employee))
        {
            ConsoleInput.Pause();
            return;
        }

        if (ConsoleInput.Confirm($"Удалить сотрудника «{employee.Name}»? Подтвердите удаление: y/n"))
        {
            _repository.RemoveEmployee(employee, company);
            ViewUtils.PrintMessage("Сотрудник удалён.");
        }
        else
        {
            ViewUtils.PrintMessage("Действие отменено.");
        }
        ConsoleInput.Pause();
    }

    private bool TryFindEmployee(
        out Company company,
        out Employee employee)
    {
        company = null!;
        employee = null!;

        int companyId = ConsoleInput.ReadPositiveInt("ID компании: ");
        var foundCompany = _repository.GetCompany(companyId);
        if (foundCompany is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return false;
        }

        int employeeId = ConsoleInput.ReadPositiveInt("ID сотрудника в компании: ");
        var foundEmployee = _repository.GetEmployee(employeeId, companyId);
        if (foundEmployee is null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            return false;
        }

        company = foundCompany;
        employee = foundEmployee;
        return true;
    }


    private void ShowData()
    {
        ViewUtils.PrintHeader("Просмотр данных");
        var companies = _repository.GetCompanies().ToList();
        Console.WriteLine($"Всего компаний: {companies.Count}");

        foreach (var company in companies)
        {
            ViewUtils.PrintCompanyInfo(company);
            foreach (var employee in _repository.GetEmployees(company))
                ViewUtils.PrintEmployeeInfo(employee);
        }
        ConsoleInput.Pause();
    }

    private void ClearAll()
    {
        if (ConsoleInput.Confirm("Удалить ВСЕ данные? Подтвердите: y/n"))
        {
            foreach (var company in _repository.GetCompanies())
                _repository.RemoveCompany(company);

            _repository.Context.Companies.Clear();
            ViewUtils.PrintMessage("Все данные удалены.");
        }
        else
        {
            ViewUtils.PrintMessage("Действие отменено.");
        }
        ConsoleInput.Pause();
    }
}
