namespace Lab09.Strategies
{
    // Інтерфейс стратегії оцінювання (Strategy)
    public interface IGradeEvaluationStrategy
    {
        string EvaluatePerformance(decimal averageGrade);
        string Name { get; }
    }

    public class TraditionalGradeStrategy : IGradeEvaluationStrategy
    {
        public string Name => "Традиційна (Відмінно/Добре/Задовільно/Незадовільно)";

        public string EvaluatePerformance(decimal averageGrade)
        {
            if (averageGrade >= 90) return "Відмінно";
            if (averageGrade >= 75) return "Добре";
            if (averageGrade >= 60) return "Задовільно";
            return "Незадовільно";
        }
    }

    public class ECTSGradeStrategy : IGradeEvaluationStrategy
    {
        public string Name => "ECTS (A-FX)";

        public string EvaluatePerformance(decimal averageGrade)
        {
            if (averageGrade >= 90) return "A";
            if (averageGrade >= 75) return "B";
            if (averageGrade >= 60) return "C";
            if (averageGrade >= 50) return "D";
            if (averageGrade >= 35) return "E";
            return "FX";
        }
    }

    public class ExtendedFivePointStrategy : IGradeEvaluationStrategy
    {
        public string Name => "Розширена 5-бальна (з '+' та '-')";

        public string EvaluatePerformance(decimal averageGrade)
        {
            if (averageGrade >= 95) return "5+";
            if (averageGrade >= 90) return "5";
            if (averageGrade >= 88) return "5-";
            if (averageGrade >= 80) return "4+";
            if (averageGrade >= 70) return "4";
            if (averageGrade >= 65) return "4-";
            if (averageGrade >= 60) return "3+";
            if (averageGrade >= 50) return "3";
            if (averageGrade >= 40) return "3-";
            return "2";
        }
    }

    public class PassFailStrategy : IGradeEvaluationStrategy
    {
        public string Name => "Залікова (Зараховано/Не зараховано)";

        public string EvaluatePerformance(decimal averageGrade)
        {
            return averageGrade >= 60 ? "Зараховано" : "Не зараховано";
        }
    }
}
