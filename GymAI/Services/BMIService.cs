namespace GymAI.Services
{
    public class BMIService
    {
        public static double CalculateBMI(double weight, double height)
        {
            height = height / 100;

            return weight / (height * height);
        }

        public static string Suggest(double bmi)
        {
            if (bmi < 18.5)
                return "Gầy";

            if (bmi < 25)
                return "Bình thường";

            if (bmi < 30)
                return "Thừa cân";

            return "Béo phì";
        }
    }
}