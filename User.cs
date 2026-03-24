namespace Cw2;

public abstract class User
{
    private static int _idCounter = 1;
    public int Id { get; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    
    public abstract int MaxRentalLimit { get; }
    
    protected User(string firstName, string lastName)
    {
        Id = _idCounter++;
        FirstName = firstName;
        LastName = lastName;
    }
}