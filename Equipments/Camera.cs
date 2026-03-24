namespace Cw2;

public class Camera : Equipment
{
    public string SensorType { get; set; }
    public bool HasMemoryCardIncluded { get; set; }

    public Camera(string name, double price, string company, string sensorType, bool hasMemoryCardIncluded) 
        : base(name, price, company)
    {
        SensorType = sensorType;
        HasMemoryCardIncluded = hasMemoryCardIncluded;
    }

    public override string GetDetails()
    {
        string cardInfo = HasMemoryCardIncluded ? "Karta w zestawie" : "Brak karty";
        return $"[Aparat] ID: {Id} | {CompanyName} {Name} | Matryca: {SensorType} | {cardInfo} | Cena: {PriceOfRenting}zł | Dostępny: {(IsAvailable ? "Tak" : "Nie")}";
    }
}