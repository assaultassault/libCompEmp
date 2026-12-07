namespace libCompEmp;

public class Employee
{
    private string _name = null!; 

    public int Id { get; private set; }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be null or empty.", nameof(value));
            _name = value;
        }
    }

    public int CompanyId { get; set; }

    public Company? Company { get; set; }

    public Employee(string name, int id, int companyId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));

        Name = name;
        Id = id;
        CompanyId = companyId;
    }

    public Employee(string name, int id, Company company)
    {
        if (company is null)
            throw new ArgumentNullException(nameof(company));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));

        Name = name;
        Id = id;
        CompanyId = company.Id;
        Company = company;
    }
}
