namespace Cw2;

public abstract class Equipment
{
    private static int _idCounter = 1;
    public int Id { get; }
    public string Name { get; set; }
    public bool IsAvailable { get; set; } = true;
    public double PriceOfRenting { get; set; }
    public string CompanyName { get; set; }

    public Equipment(string name, double priceOfRenting, string companyName)
    {
        Id = _idCounter++;
        Name = name;
        PriceOfRenting = priceOfRenting;
        CompanyName = companyName;
    }
    
    public abstract string GetDetails();

}