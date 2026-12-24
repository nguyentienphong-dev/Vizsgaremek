using PlayerVerdict.LIB.Data;
using PlayerVerdict.LIB.Service;

//ServiceFejleszto service = new ServiceFejleszto();
Console.WriteLine();
using (PlayerVerdictDbContext context = new PlayerVerdictDbContext())
{
    bool letezik = context.Database.EnsureCreated();
    bool kapcsolat = context.Database.CanConnect();
    Console.WriteLine($"Kapcsolódik: {kapcsolat}");
}