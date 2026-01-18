using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MockTestPlatform.Models
{
    public class MockTestModels
    {

        // ==================== EXAM CATEGORY ====================
        public class ExamCategory
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(100)]
            public string Name { get; set; } = string.Empty;

            [MaxLength(500)]
            public string? IconUrl { get; set; }

            [MaxLength(500)]
            public string? Description { get; set; }

            public bool IsActive { get; set; } = true;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            public DateTime? UpdatedAt { get; set; }

            // Navigation Properties
            public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
        }

        // ==================== EXAM ====================
        public class Exam
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(200)]
            public string Name { get; set; } = string.Empty;

            [Required]
            [MaxLength(300)]
            public string Slug { get; set; } = string.Empty;

            [MaxLength(500)]
            public string? IconUrl { get; set; }

            [MaxLength(1000)]
            public string? Description { get; set; }

            public bool IsActive { get; set; } = true;

            public bool IsFeatured { get; set; } = false;

            public int DisplayOrder { get; set; } = 0;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            public DateTime? UpdatedAt { get; set; }

            // Foreign Keys
            [Required]
            public int CategoryId { get; set; }

            // Navigation Properties
            [ForeignKey("CategoryId")]
            public virtual ExamCategory Category { get; set; } = null!;

            public virtual ICollection<MockTest> MockTests { get; set; } = new List<MockTest>();
        }

        // ==================== MOCK TEST ====================
        public class MockTest
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(300)]
            public string Title { get; set; } = string.Empty;

            [MaxLength(500)]
            public string? Subtitle { get; set; }

            [MaxLength(1000)]
            public string? Description { get; set; }

            [Required]
            public int QuestionsCount { get; set; }

            [Required]
            public int MaxMarks { get; set; }

            [Required]
            public int TimeMinutes { get; set; }

            public int Attempts { get; set; } = 0;

            public bool IsPopular { get; set; } = false;

            public bool IsNew { get; set; } = false;

            public bool IsFree { get; set; } = true;

            public bool IsActive { get; set; } = true;

            [Column(TypeName = "decimal(18,2)")]
            public decimal? Price { get; set; }

            public int DisplayOrder { get; set; } = 0;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            public DateTime? UpdatedAt { get; set; }

            public DateTime? PublishedAt { get; set; }

            // Foreign Keys
            [Required]
            public int ExamId { get; set; }

            // Navigation Properties
            [ForeignKey("ExamId")]
            public virtual Exam Exam { get; set; } = null!;

            public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
            public virtual ICollection<UserTestAttempt> UserAttempts { get; set; } = new List<UserTestAttempt>();
        }

        // ==================== QUESTION ====================
        public class Question
        {
            [Key]
            public int Id { get; set; }

            [Required]
            public string QuestionText { get; set; } = string.Empty;

            [MaxLength(500)]
            public string? ImageUrl { get; set; }

            [Required]
            public string OptionA { get; set; } = string.Empty;

            [Required]
            public string OptionB { get; set; } = string.Empty;

            [Required]
            public string OptionC { get; set; } = string.Empty;

            [Required]
            public string OptionD { get; set; } = string.Empty;

            [Required]
            [MaxLength(1)]
            public string CorrectAnswer { get; set; } = string.Empty; // A, B, C, or D

            public string? Explanation { get; set; }

            [Required]
            public int Marks { get; set; } = 1;

            [Column(TypeName = "decimal(18,2)")]
            public decimal NegativeMarks { get; set; } = 0;

            public string? Subject { get; set; }

            public string? Topic { get; set; }

            [MaxLength(50)]
            public string DifficultyLevel { get; set; } = "Medium"; // Easy, Medium, Hard

            public bool IsActive { get; set; } = true;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            public DateTime? UpdatedAt { get; set; }

            // Foreign Keys
            [Required]
            public int MockTestId { get; set; }

            // Navigation Properties
            [ForeignKey("MockTestId")]
            public virtual MockTest MockTest { get; set; } = null!;
        }

        // ==================== UPCOMING EXAM ====================
        public class UpcomingExam
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(300)]
            public string Title { get; set; } = string.Empty;

            [MaxLength(500)]
            public string? IconUrl { get; set; }

            [Required]
            [MaxLength(500)]
            public string ExamUrl { get; set; } = string.Empty;

            public DateTime? ExamDate { get; set; }

            [MaxLength(500)]
            public string? Description { get; set; }

            public bool IsActive { get; set; } = true;

            public int DisplayOrder { get; set; } = 0;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            public DateTime? UpdatedAt { get; set; }
        }

        // ==================== USER ====================
        public class User
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(100)]
            public string FullName { get; set; } = string.Empty;

            [Required]
            [MaxLength(100)]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [MaxLength(15)]
            public string? PhoneNumber { get; set; }

            [Required]
            public string PasswordHash { get; set; } = string.Empty;

            [MaxLength(500)]
            public string? ProfileImageUrl { get; set; }

            public bool IsEmailVerified { get; set; } = false;

            public bool IsActive { get; set; } = true;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            public DateTime? UpdatedAt { get; set; }

            public DateTime? LastLoginAt { get; set; }

            // Navigation Properties
            public virtual ICollection<UserTestAttempt> TestAttempts { get; set; } = new List<UserTestAttempt>();
        }

        // ==================== USER TEST ATTEMPT ====================
        public class UserTestAttempt
        {
            [Key]
            public int Id { get; set; }

            [Required]
            public int UserId { get; set; }

            [Required]
            public int MockTestId { get; set; }

            public DateTime StartedAt { get; set; } = DateTime.UtcNow;

            public DateTime? CompletedAt { get; set; }

            public int TimeSpentMinutes { get; set; } = 0;

            public int TotalQuestions { get; set; }

            public int CorrectAnswers { get; set; } = 0;

            public int WrongAnswers { get; set; } = 0;

            public int UnattemptedQuestions { get; set; } = 0;

            [Column(TypeName = "decimal(18,2)")]
            public decimal TotalMarks { get; set; } = 0;

            [Column(TypeName = "decimal(18,2)")]
            public decimal ObtainedMarks { get; set; } = 0;

            [Column(TypeName = "decimal(5,2)")]
            public decimal Percentage { get; set; } = 0;

            public bool IsCompleted { get; set; } = false;

            // Navigation Properties
            [ForeignKey("UserId")]
            public virtual User User { get; set; } = null!;

            [ForeignKey("MockTestId")]
            public virtual MockTest MockTest { get; set; } = null!;

            public virtual ICollection<UserAnswer> UserAnswers { get; set; } = new List<UserAnswer>();
        }

        // ==================== USER ANSWER ====================
        public class UserAnswer
        {
            [Key]
            public int Id { get; set; }

            [Required]
            public int UserTestAttemptId { get; set; }

            [Required]
            public int QuestionId { get; set; }

            [MaxLength(1)]
            public string? SelectedAnswer { get; set; } // A, B, C, D or null if not attempted

            public bool IsCorrect { get; set; } = false;

            public bool IsMarkedForReview { get; set; } = false;

            public int TimeSpentSeconds { get; set; } = 0;

            public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;

            // Navigation Properties
            [ForeignKey("UserTestAttemptId")]
            public virtual UserTestAttempt UserTestAttempt { get; set; } = null!;

            [ForeignKey("QuestionId")]
            public virtual Question Question { get; set; } = null!;
        }

        // ==================== BLOG POST ====================
        public class BlogPost
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(300)]
            public string Title { get; set; } = string.Empty;

            [Required]
            [MaxLength(400)]
            public string Slug { get; set; } = string.Empty;

            [MaxLength(500)]
            public string? FeaturedImageUrl { get; set; }

            [MaxLength(500)]
            public string? Excerpt { get; set; }

            [Required]
            public string Content { get; set; } = string.Empty;

            [MaxLength(100)]
            public string? Author { get; set; }

            [MaxLength(500)]
            public string? Tags { get; set; }

            public int ViewCount { get; set; } = 0;

            public bool IsPublished { get; set; } = false;

            public bool IsFeatured { get; set; } = false;

            public DateTime? PublishedAt { get; set; }

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            public DateTime? UpdatedAt { get; set; }
        }

        // ==================== CONTACT MESSAGE ====================
        public class ContactMessage
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(100)]
            public string Name { get; set; } = string.Empty;

            [Required]
            [MaxLength(100)]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [MaxLength(15)]
            public string? PhoneNumber { get; set; }

            [MaxLength(200)]
            public string? Subject { get; set; }

            [Required]
            public string Message { get; set; } = string.Empty;

            public bool IsRead { get; set; } = false;

            public bool IsReplied { get; set; } = false;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            public DateTime? ReadAt { get; set; }

            public DateTime? RepliedAt { get; set; }
        }

        // ==================== NOTIFICATION ====================
        public class Notification
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(200)]
            public string Title { get; set; } = string.Empty;

            [Required]
            public string Message { get; set; } = string.Empty;

            [MaxLength(50)]
            public string Type { get; set; } = "Info"; // Info, Success, Warning, Error

            public int? UserId { get; set; }

            public bool IsRead { get; set; } = false;

            [MaxLength(500)]
            public string? ActionUrl { get; set; }

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            public DateTime? ReadAt { get; set; }

            // Navigation Properties
            [ForeignKey("UserId")]
            public virtual User? User { get; set; }
        }

        // ==================== SUBSCRIPTION ====================
        public class Subscription
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(100)]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            public bool IsActive { get; set; } = true;

            public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;

            public DateTime? UnsubscribedAt { get; set; }
        }
    }
}
