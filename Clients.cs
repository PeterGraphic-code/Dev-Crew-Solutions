public class Clients
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }

    public Clients(int id, string name, string email, string phoneNumber)
    {
        Id = id;
        Name = name;
        Email = email;
        PhoneNumber = phoneNumber;
    }
    public void AfficherInfo()
    {
        Console.WriteLine($"ID: {Id}, Name: {Name}, Email: {Email}, Phone Number: {PhoneNumber}");
    }   
}