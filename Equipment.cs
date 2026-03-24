namespace Cw2;

public abstract class Equipment
{
    private static int _idCounter = 1;
    public int Id { get; }
    public string Name { get; set; }
    public bool IsAvailable { get; set; }
    public double PriceOfBorrowing { get; set; }
    public string CompanyName { get; set; }

    public Equipment(int id, string name, bool isAvailable, double priceOfBorrowing, string companyName)
    {
        Id = _idCounter++;
        Name = name;
        IsAvailable = isAvailable;
        PriceOfBorrowing = priceOfBorrowing;
        CompanyName = companyName;
    }

}