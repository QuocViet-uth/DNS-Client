using System;
using System.Net;

class DnsClient
{
    static void Main()
    {
        Console.WriteLine("=== DNS Client - Phan giai ten mien ===");

        while (true)
        {
            Console.Write("\nNhap ten mien (nhap exit de thoat): ");
            string domain = Console.ReadLine();

            if (domain.ToLower() == "exit")
                break;

            try
            {
                IPAddress[] addresses = Dns.GetHostAddresses(domain);
                Console.WriteLine($"👉 Co {addresses.Length} đia chi IP:");
                foreach (IPAddress ip in addresses)
                {
                    Console.WriteLine(" - " + ip.ToString());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Loi: " + ex.Message);
            }
        }
    }
}
