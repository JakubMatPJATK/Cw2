namespace Cw2;

public class Student : User
{
    public override int MaxRentalLimit => 2;

    public Student(string firstName, string lastName) : base(firstName, lastName) { }
}