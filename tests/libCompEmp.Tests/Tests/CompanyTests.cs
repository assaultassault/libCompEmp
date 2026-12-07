using libCompEmp;

namespace libCompEmp.Tests;

public class CompanyTests
{
    // 1
    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        // Arrange
        var repo = TestHelper.CreateRepositoryWithoutFactory();

        // Act
        var result = repo.AddCompany("Test");

        // Assert
        Assert.Null(result);
        Assert.Empty(repo.Context.Companies);
    }

    // 2
    [Fact]
    public void AddCompany_WithFactory_CreatesCompanyWithIdOneAndAddsToContext()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        // Act
        var result = repo.AddCompany("Test");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result!.Id);
        Assert.Equal("Test", result.Name);
        Assert.Contains(result, context.Companies);
    }

    // 3
    [Fact]
    public void AddCompany_Multiple_AssignsSequentialIds()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();

        // Act
        var c1 = repo.AddCompany("A")!;
        var c2 = repo.AddCompany("B")!;
        var c3 = repo.AddCompany("C")!;

        // Assert
        Assert.Equal(new[] { 1, 2, 3 }, new[] { c1.Id, c2.Id, c3.Id });
    }

    [Fact]
    public void AddCompany_AfterRemovingMiddle_UsesMaxIdPlusOne()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        repo.AddCompany("A");
        var c2 = repo.AddCompany("B")!;
        var c3 = repo.AddCompany("C")!;
        repo.RemoveCompany(c2);

        // Act
        var c4 = repo.AddCompany("D")!;

        // Assert
        Assert.Equal(c3.Id + 1, c4.Id);
    }

    // 4
    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        repo.AddCompany("A");
        repo.AddCompany("B");

        // Act
        var result = repo.GetCompanies().ToList();

        // Assert
        Assert.NotEmpty(result);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetCompanies_ReturnsCopy_ModifyingItDoesNotAffectContext()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        repo.AddCompany("A");

        // Act
        var list = (List<Company>)repo.GetCompanies();
        list.Clear();

        // Assert
        Assert.Single(repo.Context.Companies);
    }

    // 5
    [Fact]
    public void GetCompany_ExistingId_ReturnsSameCompany()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;

        // Act
        var result = repo.GetCompany(company.Id);

        // Assert
        Assert.Same(company, result);
    }

    // 6
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(999)]
    public void GetCompany_InvalidOrMissingId_ReturnsNull(int id)
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        repo.AddCompany("A");

        // Act
        var result = repo.GetCompany(id);

        // Assert
        Assert.Null(result);
    }

    // 7
    [Fact]
    public void UpdateCompany_ExistingCompany_ChangesNameKeepsId()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("Old")!;
        var update = new Company("New", company.Id);

        // Act
        var result = repo.UpdateCompany(update);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New", result!.Name);
        Assert.Equal(company.Id, result.Id);
        Assert.Equal("New", repo.GetCompany(company.Id)!.Name);
    }

    [Fact]
    public void UpdateCompany_NotFound_ReturnsNull()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();

        // Act
        var result = repo.UpdateCompany(new Company("X", 42));

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany_Null_ThrowsArgumentNullException()
    {
        var repo = TestHelper.CreateRepository();

        Assert.Throws<ArgumentNullException>(() => repo.UpdateCompany(null!));
    }

    // 8
    [Fact]
    public void RemoveCompany_WithEmployees_RemovesCompanyAndDetachesEmployees()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        var company = repo.AddCompany("A")!;
        var e1 = repo.AddEmployee("Ivan", company)!;
        var e2 = repo.AddEmployee("Petr", company)!;

        // Act
        repo.RemoveCompany(company);

        // Assert
        Assert.DoesNotContain(company, repo.Context.Companies);
        Assert.Null(repo.GetCompany(company.Id));
        Assert.Null(e1.Company);
        Assert.Null(e2.Company);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void RemoveCompany_Null_DoesNotThrow()
    {
        var repo = TestHelper.CreateRepository();

        var exception = Record.Exception(() => repo.RemoveCompany(null!));

        Assert.Null(exception);
    }

    // AddCompanies
    [Fact]
    public void AddCompanies_ReplacesCollectionAndReturnsCount()
    {
        // Arrange
        var repo = TestHelper.CreateRepository();
        repo.AddCompany("Old");
        var list = new List<Company> { new("A", 1), new("B", 2) };

        // Act
        int count = repo.AddCompanies(list);

        // Assert
        Assert.Equal(2, count);
        Assert.Equal(2, repo.Context.Companies.Count);
        Assert.DoesNotContain(repo.Context.Companies, c => c.Name == "Old");
    }

    [Fact]
    public void AddCompanies_EmptyList_ClearsAndReturnsZero()
    {
        var repo = TestHelper.CreateRepository();
        repo.AddCompany("Old");

        int count = repo.AddCompanies(new List<Company>());

        Assert.Equal(0, count);
        Assert.Empty(repo.Context.Companies);
    }

    [Fact]
    public void AddCompanies_Null_ThrowsArgumentNullException()
    {
        var repo = TestHelper.CreateRepository();

        Assert.Throws<ArgumentNullException>(() => repo.AddCompanies(null!));
    }

    // Модель и фабрика
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CompanyConstructor_InvalidName_ThrowsArgumentException(string? name)
    {
        Assert.Throws<ArgumentException>(() => new Company(name!, 1));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void CreateCompany_InvalidName_ThrowsArgumentException(string name)
    {
        var repo = TestHelper.CreateRepository();

        Assert.Throws<ArgumentException>(() => repo.AddCompany(name));
        Assert.Empty(repo.Context.Companies);
    }

    [Fact]
    public void Factory_AfterDispose_ThrowsObjectDisposedException()
    {
        // Arrange
        var repo = TestHelper.CreateRepositoryWithoutFactory();
        var factory = new CEFactory(repo);
        factory.Dispose();

        // Act + Assert
        Assert.Throws<ObjectDisposedException>(() => factory.CreateCompany("A"));
    }

    [Fact]
    public void ApplicationContext_DisposeTwice_DoesNotThrow()
    {
        var context = new ApplicationContext();

        var exception = Record.Exception(() =>
        {
            context.Dispose();
            context.Dispose();
        });

        Assert.Null(exception);
    }
}
