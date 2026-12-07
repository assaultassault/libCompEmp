using libCompEmp;

namespace libCompEmp.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullScenario_CompaniesAndEmployees_AreConsistent()
    {
        // Arrange: контекст -> репозиторий -> фабрика -> регистрация
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        // Act
        var tech = repo.AddCompany("TechCorp")!;
        var soft = repo.AddCompany("SoftStudio")!;
        var ivan = repo.AddEmployee("Ivan", tech)!;
        var maria = repo.AddEmployee("Maria", tech.Id)!;
        var alex = repo.AddEmployee("Alex", soft)!;

        // Assert: компании в контексте
        Assert.Equal(2, context.Companies.Count);
        Assert.Contains(tech, context.Companies);
        Assert.Contains(soft, context.Companies);

        // Assert: сотрудники принадлежат нужным компаниям
        Assert.Same(tech, ivan.Company);
        Assert.Same(tech, maria.Company);
        Assert.Same(soft, alex.Company);
        Assert.Equal(tech.Id, ivan.CompanyId);
        Assert.Equal(soft.Id, alex.CompanyId);

        // Assert: GetCompany
        Assert.Same(tech, repo.GetCompany(tech.Id));
        Assert.Same(soft, repo.GetCompany(soft.Id));

        // Assert: GetEmployee
        Assert.Same(ivan, repo.GetEmployee(1, tech.Id));
        Assert.Same(maria, repo.GetEmployee(2, tech.Id));
        Assert.Same(alex, repo.GetEmployee(1, soft.Id));

        // Assert: GetEmployees
        Assert.Equal(2, repo.GetEmployees(tech).Count());
        Assert.Single(repo.GetEmployees(soft));
    }

    [Fact]
    public void RemoveCompany_CascadesToEmployeesAndBreaksLinks()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("CascadeCompany")!;
        var emp1 = repo.AddEmployee("Employee 1", company)!;
        var emp2 = repo.AddEmployee("Employee 2", company)!;

        // Act
        repo.RemoveCompany(company);

        // Assert
        Assert.Null(repo.GetCompany(company.Id));
        Assert.Null(repo.GetEmployee(emp1.Id, company.Id));
        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
    }

    [Fact]
    public void RemoveCompany_DoesNotAffectOtherCompanies()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        var a = repo.AddCompany("A")!;
        var b = repo.AddCompany("B")!;
        repo.AddEmployee("X", a);
        var y = repo.AddEmployee("Y", b)!;

        // Act
        repo.RemoveCompany(a);

        // Assert
        Assert.Same(b, repo.GetCompany(b.Id));
        Assert.Same(y, repo.GetEmployee(y.Id, b.Id));
        Assert.Same(b, y.Company);
    }

    [Fact]
    public void ClearContext_RemovesEverything()
    {
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;
        repo.AddEmployee("Ivan", company);

        repo.Context.Companies.Clear();

        Assert.Empty(repo.GetCompanies());
        Assert.Null(repo.GetCompany(company.Id));
    }
}
