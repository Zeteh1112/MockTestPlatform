using static MockTestPlatform.Models.MockTestModels;

namespace MockTestPlatform.Models
{
    public class HomeViewModel
    {
        public List<ExamCategory>? Categories { get; set; }
        public List<UpcomingExam>? UpcomingExams { get; set; }
        public List<MockTest>? PopularMockTests { get; set; }
        public Dictionary<string, int>? Statistics { get; set; }

    }
}
