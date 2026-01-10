public class Client
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Sexe { get; set; }

    public Client(int id, string name, string email, string phoneNumber, string sexe)
    {
        Id = id;
        Name = name;
        Email = email;
        PhoneNumber = phoneNumber;
        Sexe = sexe;
    }
    public void AfficherInfo()
    {
        Console.WriteLine($"ID: {Id}, Name: {Name}, Email: {Email}, Phone: {PhoneNumber}, Sexe: {Sexe}");
    }
}