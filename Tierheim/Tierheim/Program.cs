using Tier;
namespace Tier;

class Program
{
    static void Main(string[] args)
    {
        {
            List<Tier> tiere = new List<Tier>();
            tiere.Add(new Hund { Name = "Bello", Alter = 5 });
            tiere.Add(new Katze { Name = "Figi", Alter = 3 });
            tiere.Add(new Affe { Name = "David", Alter = 7 });
            var x = new Hund { Name = "Max", Alter = 4 };
            tiere.Add(x);
            foreach(var tier in tiere)
            {
                Console.WriteLine($"Name: {tier.Name}, Alter: {tier.Alter}");
                tier.LautGeben();
            }
        }
    }
}