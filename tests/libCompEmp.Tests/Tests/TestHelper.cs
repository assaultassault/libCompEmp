using libCompEmp;

namespace libCompEmp.Tests;

/// <summary>Вспомогательный класс сборки зависимостей для тестов (без изменяемого статического состояния).</summary>
internal static class TestHelper
{
    public static Repository CreateRepositoryWithoutFactory()
    {
        return new Repository(new ApplicationContext());
    }

    public static Repository CreateRepository()
    {
        var repository = CreateRepositoryWithoutFactory();
        repository.FactoryRegistration(new CEFactory(repository));
        return repository;
    }
}
