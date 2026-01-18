using Microsoft.EntityFrameworkCore;
using static MockTestPlatform.Models.MockTestModels;

namespace MockTestPlatform.Data
{



    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Exam> Exams { get; set; }
        public DbSet<ExamCategory> ExamCategories { get; set; }
        public DbSet<MockTest> MockTests { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<UpcomingExam> UpcomingExams { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserTestAttempt> UserTestAttempts { get; set; }
        public DbSet<UserAnswer> UserAnswers { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Fix cascading delete conflicts
            modelBuilder.Entity<UserAnswer>()
                .HasOne(ua => ua.Question)
                .WithMany()
                .HasForeignKey(ua => ua.QuestionId)
                .OnDelete(DeleteBehavior.NoAction); // Changed from Cascade to NoAction

            modelBuilder.Entity<UserAnswer>()
                .HasOne(ua => ua.UserTestAttempt)
                .WithMany(uta => uta.UserAnswers)
                .HasForeignKey(ua => ua.UserTestAttemptId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserTestAttempt>()
                .HasOne(uta => uta.MockTest)
                .WithMany(mt => mt.UserAttempts)
                .HasForeignKey(uta => uta.MockTestId)
                .OnDelete(DeleteBehavior.NoAction); // Changed from Cascade to NoAction

            modelBuilder.Entity<Question>()
                .HasOne(q => q.MockTest)
                .WithMany(mt => mt.Questions)
                .HasForeignKey(q => q.MockTestId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed Data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Exam Categories
            modelBuilder.Entity<ExamCategory>().HasData(
                new ExamCategory { Id = 1, Name = "Bank", IconUrl = "/images/categories/bank.png", Description = "Banking sector exams" },
                new ExamCategory { Id = 2, Name = "SSC", IconUrl = "/images/categories/ssc.png", Description = "Staff Selection Commission" },
                new ExamCategory { Id = 3, Name = "Railway", IconUrl = "/images/categories/railway.png", Description = "Railway recruitment exams" }
                //new ExamCategory { Id = 4, Name = "State", IconUrl = "/images/categories/state.png", Description = "State level exams" },
                //new ExamCategory { Id = 5, Name = "Teaching", IconUrl = "/images/categories/teaching.png", Description = "Teaching exams" },
                //new ExamCategory { Id = 6, Name = "Medical", IconUrl = "/images/categories/medical.png", Description = "Medical entrance exams" },
                //new ExamCategory { Id = 7, Name = "Engineering", IconUrl = "/images/categories/engineering.png", Description = "Engineering entrance exams" },
                //new ExamCategory { Id = 8, Name = "Defence", IconUrl = "/images/categories/defence.png", Description = "Defence recruitment exams" },
                //new ExamCategory { Id = 9, Name = "GATE", IconUrl = "/images/categories/gate.png", Description = "Graduate Aptitude Test" },
                //new ExamCategory { Id = 10, Name = "MBA Entrance", IconUrl = "/images/categories/mba.png", Description = "MBA entrance exams" }
            );

            // Seed Exams
            modelBuilder.Entity<Exam>().HasData(
                // Bank
                new Exam { Id = 1, Name = "SBI Clerk", Slug = "sbi-clerk-mocktest", CategoryId = 1, IconUrl = "/images/exams/sbi-clerk.png", IsFeatured = true },
                new Exam { Id = 2, Name = "SBI PO", Slug = "sbi-po-mocktest", CategoryId = 1, IconUrl = "/images/exams/sbi-po.png", IsFeatured = true },
                new Exam { Id = 3, Name = "IBPS PO", Slug = "ibps-po-mock-test", CategoryId = 1, IconUrl = "/images/exams/ibps-po.png" },

                // SSC
                new Exam { Id = 4, Name = "SSC CGL", Slug = "ssc-cgl-mock-test", CategoryId = 2, IconUrl = "/images/exams/ssc-cgl.png", IsFeatured = true },
                new Exam { Id = 5, Name = "SSC CHSL", Slug = "ssc-chsl-mock-test", CategoryId = 2, IconUrl = "/images/exams/ssc-chsl.png" },
                new Exam { Id = 6, Name = "SSC MTS", Slug = "ssc-mts-mock-test", CategoryId = 2, IconUrl = "/images/exams/ssc-mts.png" }

                // Medical
                //new Exam { Id = 7, Name = "NEET", Slug = "neet-mock-test", CategoryId = 6, IconUrl = "/images/exams/neet.png", IsFeatured = true },
                //new Exam { Id = 8, Name = "AIIMS", Slug = "aiims-mock-test", CategoryId = 6, IconUrl = "/images/exams/aiims.png" },

                //// Engineering
                //new Exam { Id = 9, Name = "JEE Main", Slug = "jee-main-mock-test", CategoryId = 7, IconUrl = "/images/exams/jee-main.png", IsFeatured = true },
                //new Exam { Id = 10, Name = "BITSAT", Slug = "bitsat-mock-test", CategoryId = 7, IconUrl = "/images/exams/bitsat.png" }
            );

            // Seed Upcoming Exams
            modelBuilder.Entity<UpcomingExam>().HasData(
                new UpcomingExam { Id = 1, Title = "JEE Main 2026 : Session 1", IconUrl = "/images/upcoming/jee-main.png", ExamUrl = "/exam/jee-main-mock-test", ExamDate = new DateTime(2026, 1, 22) },
                new UpcomingExam { Id = 2, Title = "SSC CGL Tier-II 2025", IconUrl = "/images/upcoming/ssc-cgl.png", ExamUrl = "/exam/ssc-cgl-mock-test", ExamDate = new DateTime(2026, 1, 18) },
                new UpcomingExam { Id = 3, Title = "NEET 2026", IconUrl = "/images/upcoming/neet.png", ExamUrl = "/exam/neet-mock-test", ExamDate = new DateTime(2026, 5, 5) },
                new UpcomingExam { Id = 4, Title = "Railway Group D 2025", IconUrl = "/images/upcoming/railway.png", ExamUrl = "/exam/rrc-group-d-mock-test", ExamDate = new DateTime(2026, 2, 15) }
            );
        }
    }
}