using System;
using Microsoft.ML.Data;

namespace IPS.WebAdmin.AI
{
    // Class đại diện cho 1 dòng dữ liệu training AI voucher
    public class VoucherTrainingData
    {
        [LoadColumn(0)] public float PackagePrice { get; set; }
        [LoadColumn(1)] public float DiscountPercent { get; set; }
        [LoadColumn(2)] public float DiscountAmount { get; set; }
        [LoadColumn(3)] public float PackageTier { get; set; }
        [LoadColumn(4)] public float VoucherType { get; set; }
        [LoadColumn(5)] public float SavingsAmount { get; set; }
        [LoadColumn(6)] public float SavingsPercent { get; set; }
        [LoadColumn(7), ColumnName("Label")] public float RelevanceScore { get; set; }
    }

    // Class dự đoán đầu ra
    public class VoucherPrediction
    {
        [ColumnName("Score")]
        public float RelevanceScore { get; set; }
    }
}
