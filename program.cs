using Cw2;

var service = new RentalService();

service.AddEquipment(new Laptop("ThinkPad", 50, "Lenovo", "i7", 16));
service.AddEquipment(new Camera("EOS R6", 100, "Canon", "Full Frame", true));
service.AddUser(new Student("Jan", "Kowalski")); 
service.AddUser(new Employee("Maria", "Nowak")); 

Console.WriteLine("--- SCENARIUSZ: POPRAWNE OPERACJE ---");

Console.WriteLine("Dostępny sprzęt:");
service.GetAvailableEquipment().ForEach(e => Console.WriteLine(e.GetDetails()));

service.RentEquipment(1, 1);
Console.WriteLine("\nJan wypożyczył ThinkPada. Status po wypożyczeniu:");
Console.WriteLine(service.GetAllEquipment().Find(e => e.Id == 1)?.GetDetails());

double penalty = service.ReturnEquipment(1);
Console.WriteLine($"\nZwrot ThinkPada. Naliczona kara: {penalty} PLN");