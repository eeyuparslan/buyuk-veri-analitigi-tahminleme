using Microsoft.ML.Data;

namespace SatisPazarlama_Tahmin.Dtos.LoyaltyMLDtos
{
    public class LoyaltyScoreMLPredictionDto
    {
        [ColumnName("Score")]
        public float LoyaltyScore { get; set; }
    }
}