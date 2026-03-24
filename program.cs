using Cw2;

var service = new RentalService();

service.AddEquipment(new Laptop("ThinkPad", 50, "Lenovo", "i7", 16));
service.AddEquipment(new Camera("EOS R6", 100, "Canon", "Full Frame", true));
service.AddUser(new Student("Jan", "Kowalski")); 
service.AddUser(new Employee("Maria", "Nowak")); 

Console.WriteLine("Dostępny sprzęt:");
service.GetAvailableEquipment().ForEach(e => Console.WriteLine(e.GetDetails()));

service.RentEquipment(1, 1);
Console.WriteLine("\nJan wypożyczył ThinkPada. Status po wypożyczeniu:");
Console.WriteLine(service.GetAllEquipment().Find(e => e.Id == 1)?.GetDetails());

double penalty = service.ReturnEquipment(1);
Console.WriteLine($"\nZwrot ThinkPada. Naliczona kara: {penalty} PLN");

service.AddEquipment(new Projector("Acer X", 30, "Acer", "1080p", 4000));
service.AddEquipment(new Laptop("MacBook", 80, "Apple", "M2", 8));

try {
    Console.WriteLine("Student próbuje wypożyczyć 3 przedmioty...");
    service.RentEquipment(1, 2); 
    service.RentEquipment(1, 3); 
    service.RentEquipment(1, 4); 
} catch (Exception ex) {
    Console.WriteLine($"Zablokowano: {ex.Message}");
}

Console.WriteLine("\nAktywne wypożyczenia Jana:");
var jansRentals = service.GetActiveRentalsForUser(1);
jansRentals.ForEach(r => Console.WriteLine($"- {r.RentedEquipment.Name} (Termin: {r.DueDate.ToShortDateString()})"));

Console.WriteLine(service.GenerateSummaryReport());