using libCompEmp;

namespace libCompEmp.Tests;

public class EmployeeTests
{
    // 1
    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        // Arrange
        var repo = TestHelper.CreateRepositoryWithoutFactory();
        var company = new Company("A", 1);
        repo.Context.Companies.Add(company);

        // Act
        var byObject = repo.AddEmployee("Ivan", company);
        var byId = repo.AddEmployee("Ivan", company.Id);

        // Assert
        Assert.Null(byObject);
        Assert.Null(byId);
        Assert.Empty(company.Employees);
    }

    // 2
    [Fact]
    public void AddEmployee_ByCompanyObject_CreatesAndLinksEmployee()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;

        // Act
        var employee = repo.AddEmployee("Ivan", company);

        // Assert
        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee!.CompanyId);
        Assert.Same(company, employee.Company);
        Assert.Contains(employee, company.Employees);
    }

    // 3
    [Fact]
    public void AddEmployee_ByCompanyId_CreatesAndLinksEmployee()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;

        // Act
        var employee = repo.AddEmployee("Petrov", company.Id);

        // Assert
        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee!.CompanyId);
        Assert.Same(company, employee.Company);
        Assert.Contains(employee, company.Employees);
    }

    [Fact]
    public void AddEmployee_CompanyNotFound_ReturnsNull()
    {
        var repo = TestHelper.CreateRepository();

        Assert.Null(repo.AddEmployee("Ivan", 777));
        Assert.Null(repo.AddEmployee("Ivan", new Company("Ghost", 5)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AddEmployee_InvalidName_ReturnsNull(string name)
    {
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;

        Assert.Null(repo.AddEmployee(name, company));
        Assert.Null(repo.AddEmployee(name, company.Id));
        Assert.Empty(company.Employees);
    }

    // 4
    [Fact]
    public void AddEmployee_Multiple_AssignsSequentialIdsInsideCompany()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;

        // Act
        var e1 = repo.AddEmployee("Ivan", company)!;
        var e2 = repo.AddEmployee("Maria", company)!;

        // Assert
        Assert.Equal(1, e1.Id);
        Assert.Equal(2, e2.Id);
    }

    [Fact]
    public void AddEmployee_DifferentCompanies_IdsAreIndependent()
    {
        var repo = TestHelper.CreateRepository();
        var c1 = repo.AddCompany("A")!;
        var c2 = repo.AddCompany("B")!;

        var e1 = repo.AddEmployee("Ivan", c1)!;
        var e2 = repo.AddEmployee("Alex", c2)!;

        Assert.Equal(1, e1.Id);
        Assert.Equal(1, e2.Id);
    }

    // 5
    [Fact]
    public void GetEmployees_ReturnsAllEmployeesOfCompany()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;
        repo.AddEmployee("Ivan", company);
        repo.AddEmployee("Maria", company);

        // Act
        var result = repo.GetEmployees(company).ToList();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetEmployees_NullCompany_ReturnsEmpty()
    {
        var repo = TestHelper.CreateRepository();

        var result = repo.GetEmployees(null!);

        Assert.Empty(result);
    }

    // 6
    [Fact]
    public void GetEmployee_ValidIds_ReturnsEmployee()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;
        var employee = repo.AddEmployee("Ivan", company)!;

        // Act
        var result = repo.GetEmployee(employee.Id, company.Id);

        // Assert
        Assert.Same(employee, result);
    }

    // 7
    [Fact]
    public void GetEmployee_InvalidIds_ReturnsNull()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;
        var employee = repo.AddEmployee("Ivan", company)!;

        // Act + Assert
        Assert.Null(repo.GetEmployee(0, company.Id));
        Assert.Null(repo.GetEmployee(employee.Id, 0));
        Assert.Null(repo.GetEmployee(-1, -1));
        Assert.Null(repo.GetEmployee(employee.Id, 999));
        Assert.Null(repo.GetEmployee(999, company.Id));
    }

    // 8
    [Fact]
    public void UpdateEmployee_Existing_ChangesNameKeepsId()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;
        var employee = repo.AddEmployee("Old", company)!;
        var update = new Employee("New", employee.Id, company);

        // Act
        var result = repo.UpdateEmployee(update, company);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New", result!.Name);
        Assert.Equal(employee.Id, result.Id);
        Assert.Equal("New", repo.GetEmployee(employee.Id, company.Id)!.Name);
    }

    [Fact]
    public void UpdateEmployee_NotFound_ReturnsNull()
    {
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;

        var result = repo.UpdateEmployee(new Employee("X", 99, company), company);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateEmployee_NullArguments_ThrowArgumentNullException()
    {
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;
        var employee = repo.AddEmployee("Ivan", company)!;

        Assert.Throws<ArgumentNullException>(() => repo.UpdateEmployee(null!, company));
        Assert.Throws<ArgumentNullException>(() => repo.UpdateEmployee(employee, null!));
    }

    // 9
    [Fact]
    public void RemoveEmployee_Existing_RemovesFromCompany()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;
        var employee = repo.AddEmployee("Ivan", company)!;

        // Act
        repo.RemoveEmployee(employee, company);

        // Assert
        Assert.DoesNotContain(employee, company.Employees);
        Assert.Null(repo.GetEmployee(employee.Id, company.Id));
    }

    [Fact]
    public void RemoveEmployee_NotFound_DoesNotThrow()
    {
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;
        var stranger = new Employee("Ghost", 50, company);

        var exception = Record.Exception(() => repo.RemoveEmployee(stranger, company));

        Assert.Null(exception);
    }

    // AddEmployees
    [Fact]
    public void AddEmployees_ReplacesEmployeesAndReturnsCount()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;
        repo.AddEmployee("Old", company);
        var list = new List<Employee>
        {
            new("Ivan", 1, company.Id),
            new("Maria", 2, company.Id)
        };

        // Act
        int count = repo.AddEmployees(list, company);

        // Assert
        Assert.Equal(2, count);
        Assert.Equal(2, company.Employees.Count);
        Assert.All(company.Employees, e => Assert.Same(company, e.Company));
    }

    [Fact]
    public void AddEmployees_EmptyList_ClearsAndReturnsZero()
    {
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;
        repo.AddEmployee("Old", company);

        int count = repo.AddEmployees(new List<Employee>(), company);

        Assert.Equal(0, count);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void AddEmployees_NullArguments_ThrowArgumentNullException()
    {
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;

        Assert.Throws<ArgumentNullException>(() => repo.AddEmployees(null!, company));
        Assert.Throws<ArgumentNullException>(() => repo.AddEmployees(new List<Employee>(), null!));
    }

    // Модель
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void EmployeeConstructors_InvalidName_ThrowArgumentException(string? name)
    {
        var company = new Company("A", 1);

        Assert.Throws<ArgumentException>(() => new Employee(name!, 1, 1));
        Assert.Throws<ArgumentException>(() => new Employee(name!, 1, company));
    }

    [Fact]
    public void EmployeeConstructor_NullCompany_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new Employee("Ivan", 1, (Company)null!));
    }
}
