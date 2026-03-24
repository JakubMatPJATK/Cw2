namespace Cw2;

public class Employee : User
{
    public override int MaxRentalLimit => 5;

    public Employee(string firstName, string lastName) : base(firstName, lastName) { }
}