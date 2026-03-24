namespace Cw2;

public class Projector : Equipment
{
    public string Resolution { get; set; }
    public int Lumens { get; set; }

    public Projector(string name, double price, string company, string resolution, int lumens) 
        : base(name, price, company)
    {
        Resolution = resolution;
        Lumens = lumens;
    }

    public override string GetDetails()
    {
        return $"[Projektor] ID: {Id} | {CompanyName} {Name} | Rozdzielczość: {Resolution} | Jasność: {Lumens}lm | Cena: {PriceOfRenting}zł | Dostępny: {(IsAvailable ? "Tak" : "Nie")}";
    }
}