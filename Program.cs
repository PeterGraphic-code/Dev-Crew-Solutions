using System;

class Program
{
    static void Main(string[] args)
    {
        Clients client1 = new Clients(1, "Alice Smith", "alice@example.com", "123-456-7890");
        client1.AfficherInfo();
    }
}