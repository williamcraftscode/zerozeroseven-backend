using System.Security.Claims;
using Backend.Entities;
using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;

namespace Backend.Seeders
{
    public static class DatabaseSeeder
    {
        /// <summary>
        /// Seed development data including users and pings
        /// </summary>
        public static async Task SeedDevelopmentDataAsync(IServiceProvider serviceProvider)
        {
            try
            {
                Console.WriteLine("🌱 Starting agent seeding...");

                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
                var database = serviceProvider.GetRequiredService<IMongoDatabase>();

                Console.WriteLine("📋 Services retrieved successfully");

                // 1. Create roles first
                Console.WriteLine("🎭 Creating roles...");
                await CreateRolesAsync(roleManager);

                // 2. Create test users
                var users = await CreateUsersAsync(userManager);

                // 3. Create test pings for each user
                await CreatePingsAsync(database, users);

                Console.WriteLine("✅ Seeding Agents, Roles and Pings completed successfully!");
                Console.WriteLine("🎭 Agents seeded:");
                Console.WriteLine("   📧 007@mi6.gov | 🔑 SecretAgent123!");
                Console.WriteLine("   📧 M@hq.gov | 🔑 AdminPass123!");
                Console.WriteLine("   📧 eve@mi6.gov | 🔑 HandlerPass123!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Seeding failed: {ex.Message}");
                Console.WriteLine($"🔍 Stack trace: {ex.StackTrace}");
                // Don't crash the app for seed failures in development
            }
        }

        /// <summary>
        /// Create default roles for the application
        /// </summary>
        private static async Task CreateRolesAsync(RoleManager<ApplicationRole> roleManager)
        {
            var roles = new[]
            {
                new ApplicationRole
                {
                    Name = "007",
                    Description = "The main man.",
                    CanAccessClassified = true,
                },
                new ApplicationRole
                {
                    Name = "Administrator",
                    Description = "System Administrator with full access",
                    CanAccessClassified = true,
                },
                new ApplicationRole
                {
                    Name = "Agent",
                    Description = "A secret agent",
                    CanAccessClassified = false,
                },
                new ApplicationRole
                {
                    Name = "Handler",
                    Description = "Mission Handler with elevated access",
                    CanAccessClassified = true,
                }
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role.Name!))
                {
                    await roleManager.CreateAsync(role);
                    Console.WriteLine($"✅ Created role: {role.Name}");
                }
                else
                {
                    Console.WriteLine($"⚠️ Role already exists: {role.Name}");
                }
            }
        }

        /// <summary>
        /// Create test users for development
        /// </summary>
        private static async Task<List<ApplicationUser>> CreateUsersAsync(UserManager<ApplicationUser> userManager)
        {
            var users = new List<ApplicationUser>();

            // 1. James Bond (007)
            var bond = new ApplicationUser
            {
                UserName = "007@mi6.gov",
                Email = "007@mi6.gov",
                AgentCode = "007",
                FullName = "James Bond",
                EmailConfirmed = true,
            };

            var existingBond = await userManager.FindByEmailAsync(bond.Email);
            if (existingBond == null)
            {
                Console.WriteLine("🔨 Creating Bond...");
                var result = await userManager.CreateAsync(bond, "SecretAgent123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(bond, "007");
                    await userManager.AddClaimAsync(bond, new Claim("agent_code", "007"));
                    await userManager.AddClaimAsync(bond, new Claim("clearance_level", "top_secret"));
                    users.Add(bond);
                    Console.WriteLine($"🍸 Agent 007 (Bond, James) created with ID: {bond.Id}");
                }
                else
                {
                    Console.WriteLine($"❌ Failed to create Bond: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                users.Add(existingBond);
                Console.WriteLine($"🍸 Bond already exists with ID: {existingBond.Id}");
            }

            // 2. Admin (M) - Admin
            var admin = new ApplicationUser
            {
                UserName = "M@hq.gov",
                Email = "M@hq.gov",
                AgentCode = "M",
                FullName = "M (Director)",
                EmailConfirmed = true,
            };

            var existingAdmin = await userManager.FindByEmailAsync(admin.Email);
            if (existingAdmin == null)
            {
                Console.WriteLine("🔨 Creating M...");
                var result = await userManager.CreateAsync(admin, "AdminPass123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Administrator");
                    await userManager.AddClaimAsync(admin, new Claim("agent_code", "M"));
                    await userManager.AddClaimAsync(admin, new Claim("clearance_level", "ultra_secret"));
                    users.Add(admin);
                    Console.WriteLine($"👔 Admin user (M) created with ID: {admin.Id}");
                }
                else
                {
                    Console.WriteLine($"❌ Failed to create M: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                users.Add(existingAdmin);
                Console.WriteLine($"👔 M already exists with ID: {existingAdmin.Id}");
            }

            // 3. Handler - Handler
            var handler = new ApplicationUser
            {
                UserName = "eve@mi6.gov",
                Email = "eve@mi6.gov",
                AgentCode = "H001",
                FullName = "Eve Moneypenny",
                EmailConfirmed = true,
            };

            var existingHandler = await userManager.FindByEmailAsync(handler.Email);
            if (existingHandler == null)
            {
                Console.WriteLine("🔨 Creating Eve...");
                var result = await userManager.CreateAsync(handler, "HandlerPass123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(handler, "Handler");
                    await userManager.AddClaimAsync(handler, new Claim("agent_code", "H001"));
                    await userManager.AddClaimAsync(handler, new Claim("clearance_level", "agent"));
                    users.Add(handler);
                    Console.WriteLine($"📻 Handler (Eve Moneypenny) created with ID: {handler.Id}");
                }
                else
                {
                    Console.WriteLine($"❌ Failed to create Eve: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                users.Add(existingHandler);
                Console.WriteLine($"📻 Eve already exists with ID: {existingHandler.Id}");
            }

            Console.WriteLine($"📊 Total users ready for ping creation: {users.Count}");
            return users;
        }

        /// <summary>
        /// Create sample pings for each user
        /// </summary>
        private static async Task CreatePingsAsync(IMongoDatabase database, List<ApplicationUser> users)
        {
            Console.WriteLine("🔍 Starting ping creation process...");

            var pingsCollection = database.GetCollection<Ping>("Pings");
            Console.WriteLine("📦 Got Pings collection reference");

            var existingPings = await pingsCollection.CountDocumentsAsync(FilterDefinition<Ping>.Empty);
            Console.WriteLine($"📊 Existing pings count: {existingPings}");

            if (existingPings > 0)
            {
                Console.WriteLine("📍 Pings already exist, skipping ping creation");
                return;
            }

            var samplePings = new List<Ping>();
            Console.WriteLine($"👥 Processing {users.Count} users for ping creation");

            foreach (var user in users)
            {
                Console.WriteLine($"🔄 Processing user: {user.FullName} (AgentCode: {user.AgentCode}, ID: {user.Id})");

                try
                {
                    var userPings = user.AgentCode switch
                    {
                        "007" => CreateBondPings(user.Id.ToString()),
                        "M" => CreateAdminPings(user.Id.ToString()),
                        "H001" => CreateHandlerPings(user.Id.ToString()),
                        _ => throw new ArgumentException($"Unknown agent code: {user.AgentCode}")
                    };

                    Console.WriteLine($"📍 Created {userPings.Count} pings for {user.FullName}");
                    samplePings.AddRange(userPings);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Failed to create pings for {user.FullName}: {ex.Message}");
                }
            }

            if (samplePings.Any())
            {
                Console.WriteLine("💾 Inserting pings into database...");
                try
                {
                    await pingsCollection.InsertManyAsync(samplePings);
                    Console.WriteLine($"📍 Successfully created {samplePings.Count} sample pings");

                    // Verify insertion
                    var finalCount = await pingsCollection.CountDocumentsAsync(FilterDefinition<Ping>.Empty);
                    Console.WriteLine($"✅ Final ping count in database: {finalCount}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Failed to insert pings: {ex.Message}");
                    Console.WriteLine($"🔍 Insert error details: {ex.StackTrace}");
                }
            }
            else
            {
                Console.WriteLine("⚠️ No pings to insert");
            }
        }

        /// <summary>
        /// Create James Bond specific pings
        /// </summary>
        private static List<Ping> CreateBondPings(string userId)
        {
            Console.WriteLine($"🍸 Creating Bond pings for user ID: {userId}");
            return new List<Ping>
            {
                new Ping
                {
                    UserId = userId,
                    Latitude = -50,
                    Longitude = 55,
                    CreatedAt = DateTime.UtcNow.AddHours(-2)
                },
                new Ping
                {
                    UserId = userId,
                    Latitude = -2.5234M,
                    Longitude = 81.2345M,
                    CreatedAt = DateTime.UtcNow.AddMinutes(-30)
                },
                new Ping
                {
                    UserId = userId,
                    Latitude = 1.2345M,
                    Longitude = 2.3456M,
                    CreatedAt = DateTime.UtcNow.AddMinutes(-15)
                }
            };
        }

        /// <summary>
        /// Create Admin specific pings
        /// </summary>
        private static List<Ping> CreateAdminPings(string userId)
        {
            Console.WriteLine($"👔 Creating M pings for user ID: {userId}");
            return new List<Ping>
            {
                new Ping
                {
                    UserId = userId,
                    Latitude = -1,
                    Longitude = 10.1M,
                    CreatedAt = DateTime.UtcNow.AddHours(-1)
                },
                new Ping
                {
                    UserId = userId,
                    Latitude = -1,
                    Longitude = 10.1M,
                    CreatedAt = DateTime.UtcNow.AddMinutes(-45)
                }
            };
        }

        /// <summary>
        /// Create Handler specific pings
        /// </summary>
        private static List<Ping> CreateHandlerPings(string userId)
        {
            Console.WriteLine($"📻 Creating Handler pings for user ID: {userId}");
            return new List<Ping>
            {
                new Ping
                {
                    UserId = userId,
                    Latitude = -2,
                    Longitude = 20.2M,
                    CreatedAt = DateTime.UtcNow.AddMinutes(-20)
                },
                new Ping
                {
                    UserId = userId,
                    Latitude = -2,
                    Longitude = 20.2M,
                    CreatedAt = DateTime.UtcNow.AddMinutes(-10)
                }
            };
        }
    }
}