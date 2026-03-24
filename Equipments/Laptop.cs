namespace Cw2;

public class Laptop : Equipment
{
    public string Processor { get; set; }
    public int RamGb { get; set; }

    public Laptop(string name, double price, string company, string processor, int ramGb) 
        : base(name, price, company) 
    {
        Processor = processor;
        RamGb = ramGb;
    }

    public override string GetDetails()
    {
        return $"[Laptop] ID: {Id} | {CompanyName} {Name} | CPU: {Processor} | RAM: {RamGb}GB | Cena: {PriceOfRenting}zł | Dostępny: {(IsAvailable ? "Tak" : "Nie")}";
    }
}