namespace EFcore_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using EfcoreDbContext db = new EfcoreDbContext();
            db.SaveChanges();
        }
    }
}
    