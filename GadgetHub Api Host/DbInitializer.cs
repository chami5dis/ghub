using System.Linq;
using GadgetHub_Api_Host.Data;
using GadgetHub_Api_Host.Models;

namespace GadgetHub_Api_Host
{
    public static class DbInitializer
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<GadgetHubDbContext>();
                if (!db.Administrators.Any())
                {
                    // Add default admin if none exists
                    db.Administrators.Add(new Administrator
                    {
                        Username = "admin",
                        PasswordHash = PasswordHelper.HashPassword("admin@123"),
                        FullName = "System Administrator",
                        ContactNumber = "0777777777",
                        Email = "admin@gadgethub.com"
                    });

                    // Add default distributors if none exist
                    if (!db.Distributors.Any())
                    {
                        db.Distributors.AddRange(
                            new Distributor
                            {
                                Username = "techworld",
                                PasswordHash = PasswordHelper.HashPassword("techworld@123"),
                                CompanyName = "TechWorld",
                                ContactNumber = "0111111111",
                                Email = "contact@techworld.com"
                            },
                            new Distributor
                            {
                                Username = "electrocom",
                                PasswordHash = PasswordHelper.HashPassword("electrocom@123"),
                                CompanyName = "ElectroCom",
                                ContactNumber = "0112222222",
                                Email = "contact@electrocom.com"
                            },
                            new Distributor
                            {
                                Username = "gadgetcentral",
                                PasswordHash = PasswordHelper.HashPassword("gadgetcentral@123"),
                                CompanyName = "Gadget Central",
                                ContactNumber = "0113333333",
                                Email = "contact@gadgetcentral.com"
                            }
                        );
                    }

                    db.SaveChanges();
                }
            }
        }
    }
}