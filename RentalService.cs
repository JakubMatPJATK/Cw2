namespace Cw2;

public class RentalService
{
    private readonly List<Equipment> _inventory = new();
    private readonly List<User> _users = new();
    private readonly List<Rental> _rentals = new();
    
    public void AddEquipment(Equipment item) => _inventory.Add(item);
    public void AddUser(User user) => _users.Add(user);
    
    public List<Equipment> GetAllEquipment() => _inventory;
    public List<Equipment> GetAvailableEquipment() => _inventory.Where(e => e.IsAvailable).ToList();
    
    public void RentEquipment(int userId, int equipmentId)
    {
        var user = _users.Find(u => u.Id == userId) 
                   ?? throw new Exception("Użytkownik nie istnieje.");
        
        var equipment = _inventory.Find(e => e.Id == equipmentId) 
                        ?? throw new Exception("Sprzęt nie istnieje.");
        
        if (!equipment.IsAvailable)
            throw new Exception("Sprzęt jest obecnie niedostępny.");
        
        int activeRentalsCount = _rentals.Count(r => r.Renter.Id == userId && r.ReturnDate == null);
        if (activeRentalsCount >= user.MaxRentalLimit)
            throw new Exception($"Użytkownik przekroczył limit ({user.MaxRentalLimit}).");
        
        equipment.IsAvailable = false;
        _rentals.Add(new Rental(equipment, user, 7));
    }
    
    public double ReturnEquipment(int equipmentId)
    {
        var rental = _rentals.Find(r => r.RentedEquipment.Id == equipmentId && r.ReturnDate == null)
                     ?? throw new Exception("Nie znaleziono aktywnego wypożyczenia dla tego sprzętu.");

        rental.MarkAsReturned();
        rental.RentedEquipment.IsAvailable = true;
        
        if (rental.IsOverdue)
        {
            int delayDays = (DateTime.Now - rental.DueDate).Days;
            return delayDays * 10.0; 
        }

        return 0;
    }
    
    public void SetEquipmentMaintenanceStatus(int equipmentId, bool isAvailable)
    {
        var equipment = _inventory.Find(e => e.Id == equipmentId) 
                        ?? throw new Exception("Nie znaleziono sprzętu o takim ID.");
        
        equipment.IsAvailable = isAvailable;
    }
    
    public List<Rental> GetActiveRentalsForUser(int userId)
    {
        return _rentals.Where(r => r.Renter.Id == userId && r.ReturnDate == null).ToList();
    }
    
    public List<Rental> GetOverdueRentals()
    {
        return _rentals.Where(r => r.IsOverdue).ToList();
    }
    
    public string GenerateSummaryReport()
    {
        int totalEquipment = _inventory.Count;
        int availableCount = _inventory.Count(e => e.IsAvailable);
        int activeRentals = _rentals.Count(r => r.ReturnDate == null);
        int overdueCount = GetOverdueRentals().Count;

        return $@"
=== RAPORT STANU WYPOŻYCZALNI ===
Łączna liczba sprzętu: {totalEquipment}
Dostępnych egzemplarzy: {availableCount}
Aktywnych wypożyczeń:   {activeRentals}
W tym przeterminowanych: {overdueCount}
=================================";
    }
    
    
}