namespace Cw2;

public class Rental
{
    public Equipment RentedEquipment { get; }
    public User Renter { get; }
    public DateTime RentalDate { get; }
    public DateTime DueDate { get; }
    public DateTime? ReturnDate { get; private set; }

    public Rental(Equipment equipment, User user, int days)
    {
        RentedEquipment = equipment;
        Renter = user;
        RentalDate = DateTime.Now;
        DueDate = DateTime.Now.AddDays(days);
    }

    public void MarkAsReturned()
    {
        ReturnDate = DateTime.Now;
    }

    public bool IsOverdue => !ReturnDate.HasValue && DateTime.Now > DueDate;
}