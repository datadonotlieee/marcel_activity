using Microsoft.EntityFrameworkCore;

namespace _231915boborolMVCCRUDOPERATION.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for each table
        public DbSet<_231915boborolSTUDENTMODEL> Students { get; set; }
        public DbSet<_231915boborolCOURSEMODEL> Courses { get; set; }
        public DbSet<_231915boborolUSERMODEL> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Student entity
            modelBuilder.Entity<_231915boborolSTUDENTMODEL>(entity =>
            {
                entity.ToTable("231915boborolSTUDENT");
                entity.HasKey(e => e.StudentId);

                entity.HasOne(s => s.Course)
                      .WithMany(c => c.Students)
                      .HasForeignKey(s => s.CourseId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Course entity
            modelBuilder.Entity<_231915boborolCOURSEMODEL>(entity =>
            {
                entity.ToTable("231915boborolCOURSE");
                entity.HasKey(e => e.CourseId);
            });

            // Configure User entity
            modelBuilder.Entity<_231915boborolUSERMODEL>(entity =>
            {
                entity.ToTable("231915boborolUSER");
                entity.HasKey(e => e.UserId);
            });

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Courses
            modelBuilder.Entity<_231915boborolCOURSEMODEL>().HasData(
                new _231915boborolCOURSEMODEL { CourseId = 1, Description = "Bachelor of Science in Information Technology" },
                new _231915boborolCOURSEMODEL { CourseId = 2, Description = "Bachelor of Science in Computer Science" },
                new _231915boborolCOURSEMODEL { CourseId = 3, Description = "Bachelor of Science in Civil Engineering" },
                new _231915boborolCOURSEMODEL { CourseId = 4, Description = "Bachelor of Science in Accountancy" },
                new _231915boborolCOURSEMODEL { CourseId = 5, Description = "Bachelor of Science in Business Administration" }
            );

            // Seed Students
            modelBuilder.Entity<_231915boborolSTUDENTMODEL>().HasData(
                new _231915boborolSTUDENTMODEL
                {
                    StudentId = 1,
                    FirstName = "Juan",
                    LastName = "Dela Cruz",
                    MiddleName = "Santos",
                    Birthday = new DateTime(2000, 5, 15),
                    Gender = "Male",
                    CourseId = 1
                },
                new _231915boborolSTUDENTMODEL
                {
                    StudentId = 2,
                    FirstName = "Maria",
                    LastName = "Garcia",
                    MiddleName = "Lopez",
                    Birthday = new DateTime(2001, 8, 22),
                    Gender = "Female",
                    CourseId = 2
                },
                new _231915boborolSTUDENTMODEL
                {
                    StudentId = 3,
                    FirstName = "Pedro",
                    LastName = "Reyes",
                    MiddleName = "Martinez",
                    Birthday = new DateTime(1999, 12, 3),
                    Gender = "Male",
                    CourseId = 1
                },
                new _231915boborolSTUDENTMODEL
                {
                    StudentId = 4,
                    FirstName = "Ana",
                    LastName = "Santos",
                    MiddleName = "Rivera",
                    Birthday = new DateTime(2000, 3, 28),
                    Gender = "Female",
                    CourseId = 3
                },
                new _231915boborolSTUDENTMODEL
                {
                    StudentId = 5,
                    FirstName = "Carlos",
                    LastName = "Mendoza",
                    MiddleName = "Torres",
                    Birthday = new DateTime(2001, 1, 10),
                    Gender = "Male",
                    CourseId = 4
                },
                new _231915boborolSTUDENTMODEL
                {
                    StudentId = 6,
                    FirstName = "Sofia",
                    LastName = "Fernandez",
                    MiddleName = "Cruz",
                    Birthday = new DateTime(2000, 7, 19),
                    Gender = "Female",
                    CourseId = 5
                },
                new _231915boborolSTUDENTMODEL
                {
                    StudentId = 7,
                    FirstName = "Miguel",
                    LastName = "Ramos",
                    MiddleName = "Aquino",
                    Birthday = new DateTime(1999, 11, 25),
                    Gender = "Male",
                    CourseId = 2
                },
                new _231915boborolSTUDENTMODEL
                {
                    StudentId = 8,
                    FirstName = "Isabella",
                    LastName = "Torres",
                    MiddleName = "Bautista",
                    Birthday = new DateTime(2001, 4, 8),
                    Gender = "Female",
                    CourseId = 1
                }
            );

            // Seed default admin user (username: admin, password: admin123)
            modelBuilder.Entity<_231915boborolUSERMODEL>().HasData(
                new _231915boborolUSERMODEL
                {
                    UserId = 1,
                    FirstName = "Admin",
                    LastName = "User",
                    MiddleName = "",
                    Password = "admin123"
                }
            );
        }
    }
}
