namespace WebGoiYMuaSam.Models
{
    public class RecommendationRule
    {
        public string ProductA { get; set; }
        public string ProductB { get; set; }
        public double Support { get; set; }
        public double Confidence { get; set; }
        public double Lift { get; set; }

        public decimal Price { get; set; }
    }
}