using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public static class DbSeeder
    {
        private const string PasswordSeed = "@UnaPasswordSeed123!";
        public static async Task SeedAsync(AppDbContext db, IPasswordService passwordService)
        {
            await SeedCategoriesAsync(db);
            await SeedUsersAsync(db, passwordService);
            await SeedAuctionsAsync(db);
            await SeedBidsAndLedgersAsync(db);
        }
        private static async Task SeedCategoriesAsync(AppDbContext db)
        {
            if (await db.Categories.AnyAsync()) return;

            db.Categories.AddRange(new Category { Name="Tecnologia", IconUrl="EjemploTecnologia.svg" },
                new Category { Name="Arte", IconUrl="EjemploArte.svg" },
                new Category { Name="Deporte", IconUrl="EjemploDeporte.svg" },
                new Category { Name="Muebles", IconUrl="EjemploMuebles.svg" },
                new Category { Name="Accesorios", IconUrl="EjemploAccesoros.svg" },
                new Category { Name="Vehiculos", IconUrl="EjemploVehiculos.svg" });
            await db.SaveChangesAsync();

        }
        private static async Task SeedUsersAsync(AppDbContext db, IPasswordService passwordService)
        {
            if (await db.Users.AnyAsync(u => u.Email == "vendedor@test.com")) return;

            User NewUser(string document, string name, string lastName, string email, string username, decimal totalBalance, decimal heldBalance)
            {
                passwordService.PasswordGenerate(PasswordSeed, out byte[] hash, out byte[] salt);
                return new User
                {
                    Uid = Guid.NewGuid(),
                    Document = document,
                    Name = name,
                    LastName = lastName,
                    Email = email,
                    Username = username,
                    PasswordHash = hash,
                    PasswordSalt= salt,
                    Wallet = new Wallet { BalanceTotal= totalBalance, BalanceHeld=heldBalance }
                };
            }
            db.Users.AddRange(NewUser("10000000", "Vendedor", "Test", "vendedor@test.com", "vendedor01", 0, 0),
                NewUser("10000001", "Comprador", "Uno", "comprador1@test.com", "comprador01", 150000, 45000),
                NewUser("10000002", "Comprador", "Dos", "comprador2@test.com", "Comprador02", 200000, 8000),
                NewUser("10000003", "Comprador", "SinFondos", "sinfondos@test.com", "Sinfondos01", 500, 0));

            await db.SaveChangesAsync();
        }
        private static async Task SeedAuctionsAsync(AppDbContext db)
        {
            if (await db.Auctions.AnyAsync()) return;

            var seller = await db.Users.SingleAsync(e => e.Email=="vendedor@test.com");
            var cat = await db.Categories.ToDictionaryAsync(c=> c.Name);
            var now = DateTime.UtcNow;

            Auction NewAuction(string title, string description, string category, decimal startAmount, decimal minimumIncrement,
                DateTime start, DateTime finish, string url, string status)
            {
                return new Auction
                {
                    SellerId = seller.Id,
                    Title = title,
                    Description = description,
                    CategoryId = cat[category].Id,
                    BasePrice = startAmount,
                    MinimumIncrement=minimumIncrement,
                    CurrentPrice = startAmount,
                    StartDate = start,
                    FinishDate = finish,
                    ImageUrl = url,
                    Status = status
                };
            }
            db.Auctions.AddRange(NewAuction("Play Station 5", "Activa estándar", "Tecnologia", 10000, 5000, now.AddHours(-1), now.AddMinutes(25), "/seed-images/ps5.jpg", StatusAuction.Active),
                NewAuction("Cuadro antiguo", "Activa critica, cierra en 90 segundos", "Arte", 20000, 2000, now.AddHours(-1), now.AddSeconds(90), "/seed-images/cuadro-antiguo.jpg", StatusAuction.Active),
                NewAuction("Camiseta firmada", "Programada, inicia en 24 hs", "Deporte", 500000, 50000, now.AddDays(1), now.AddDays(2), "/seed-images/camiseta.jpeg", StatusAuction.Schedule),
                NewAuction("Rolex como nuevo", "Vencida con ganador", "Accesorios", 5000, 1000, now.AddHours(-2), now.AddMinutes(-10), "/seed-images/rolex.jpg", StatusAuction.Active),
                NewAuction("Auto como nuevo", "Verncida sin ganador", "Vehiculos", 80000, 5000, now.AddHours(-2), now.AddMinutes(-5), "/seed-images/auto.jpg", StatusAuction.Active)
                );
            await db.SaveChangesAsync();
        }
        private static async Task SeedBidsAndLedgersAsync(AppDbContext db)
        {
            if (await db.Bids.AnyAsync()) return;

            var now = DateTime.UtcNow;
            var users = await db.Users.Include(b => b.Wallet).ToDictionaryAsync(i => i.Email);
            var auctions = await db.Auctions.ToDictionaryAsync(s => s.Title);

            var buyer1 = users["comprador1@test.com"];
            var buyer2 = users["comprador2@test.com"];
            var insufficentFunds = users["sinfondos@test.com"];
            var ps5 = auctions["Play Station 5"];
            var rolex = auctions["Rolex como nuevo"];

            db.Bids.AddRange(new Bid { AuctionId= ps5.Id, BuyerId=buyer2.Id, Amount = 30000, BidDate = now.AddMinutes(-30) },
                new Bid { AuctionId= ps5.Id, BuyerId=buyer1.Id, Amount = 45000, BidDate = now.AddMinutes(-15) },
                new Bid { AuctionId= rolex.Id, BuyerId=buyer2.Id, Amount = 8000, BidDate = now.AddHours(-1) }
                );

            ps5.CurrentLeaderId = buyer1.Id;
            ps5.CurrentPrice=45000;
            rolex.CurrentLeaderId=buyer2.Id;
            rolex.CurrentPrice=8000;

            void Transaction(Wallet wallet, string type, decimal amount, DateTime date, int? auctionId=null)
            {
                db.TransactionLedgers.Add(new TransactionLedger
                {
                    Wallet=wallet,
                    Type=type,
                    Amount=amount,
                    TransactionDate=date,
                    AuctionId=auctionId
                });
            }

            Transaction(buyer1.Wallet, TypeTransaction.Deposit, 150000, now.AddHours(-3));
            Transaction(buyer2.Wallet, TypeTransaction.Retention, 30000, now.AddMinutes(-30), ps5.Id);
            Transaction(buyer1.Wallet, TypeTransaction.Retention, 45000, now.AddMinutes(-15), ps5.Id);
            Transaction(buyer2.Wallet, TypeTransaction.Release, 30000, now.AddMinutes(-15), ps5.Id);
            Transaction(buyer2.Wallet, TypeTransaction.Deposit, 200000, now.AddHours(-3));
            Transaction(buyer2.Wallet, TypeTransaction.Retention, 8000, now.AddHours(-1), rolex.Id);
            Transaction(insufficentFunds.Wallet, TypeTransaction.Deposit, 500, now.AddHours(-3));

            await db.SaveChangesAsync();

        }
    }
}
