using Microsoft.EntityFrameworkCore;
using PlayerVerdict.LIB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayerVerdict.LIB.Data
{
    public class PlayerVerdictDbContext : DbContext
    {
        // ------------------------------Adatbázis Táblák----------------------------------------
        public DbSet<Fejleszto>                 fejlesztok { get; set; }
        public DbSet<Kiado>                     kiadok { get; set; }
        public DbSet<Jatek>                     jatekok { get; set; }
        public DbSet<VideojatekAruhaz>          videojatekAruhazak { get; set; }
        public DbSet<VideojatekAruhazJatek>     videojatekAruhazJatekok { get; set; }
        public DbSet<Kategoria>                 kategoriak { get; set; }
        public DbSet<JatekKategoria>            jatekKategoriak { get; set; }
        public DbSet<Felhasznalo>               felhasznalok { get; set; }
        public DbSet<FelhasznaloJatekErtekeles> felhasznaloJatekErtekelesek { get; set; }


        public PlayerVerdictDbContext(DbContextOptions<PlayerVerdictDbContext> options) : base(options) { }
        public PlayerVerdictDbContext() { }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // A Adatbázishoz szükséges connectionString adatai
            // Módosítsd szükség szerüen
            string server = "localhost";
            string port = "3308";
            string databse = "playerverdictdb";
            string user = "root";
            string password = "root";

            string connectionString = $"Server={server};Port={port};Database={databse};User={user};Password={password};";

            string _connectionString = $"Server=localhost;Port=3308;Database=playerverdictdb;User=root;Password=root;";

            // Adatbázishoz való kapcsolódás
            optionsBuilder.UseMySql(connectionString,ServerVersion.AutoDetect(connectionString));
        }
    }
}
