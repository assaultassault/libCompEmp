namespace libCompEmp;

public class Company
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

    public List<Employee> Employees { get; set; }

    public Company(string name, int id)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));

        Name = name;
        Id = id;
        Employees = new List<Employee>();
    }
}
