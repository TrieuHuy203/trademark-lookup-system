using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace IPS.WebAdmin.AI
{
    public class MLVoucherService
    {
        private readonly string _modelPath;
        private readonly string _modelDir;
        private readonly MLContext _mlContext;
        public ITransformer? TrainedModel { get; private set; }

        public MLVoucherService()
        {
            _mlContext = new MLContext();
            // Lưu model vào thư mục wwwroot/AI trong project (dễ kiểm soát quyền)
            var baseDir = AppContext.BaseDirectory;
            _modelDir = Path.Combine(baseDir, "wwwroot", "AI");
            _modelPath = Path.Combine(_modelDir, "voucher_model.zip");
        }

        // Train model từ dữ liệu training
        public void TrainModel(IEnumerable<VoucherTrainingData> data)
        {
            int count = data is ICollection<VoucherTrainingData> col ? col.Count : new List<VoucherTrainingData>(data).Count;
            Console.WriteLine($"[MLVoucherService] Training data count: {count}");
            if (count == 0)
            {
                Console.WriteLine("[MLVoucherService] Không có dữ liệu training, không train model!");
                throw new InvalidOperationException("Không có dữ liệu training để huấn luyện model!");
            }
            try
            {
                var trainingDataView = _mlContext.Data.LoadFromEnumerable(data);
                var pipeline = _mlContext.Transforms.Concatenate("Features",
                        nameof(VoucherTrainingData.PackagePrice),
                        nameof(VoucherTrainingData.DiscountPercent),
                        nameof(VoucherTrainingData.DiscountAmount),
                        nameof(VoucherTrainingData.PackageTier),
                        nameof(VoucherTrainingData.VoucherType),
                        nameof(VoucherTrainingData.SavingsAmount),
                        nameof(VoucherTrainingData.SavingsPercent))
                    .Append(_mlContext.Regression.Trainers.Sdca());
                TrainedModel = pipeline.Fit(trainingDataView);
                // Đảm bảo thư mục tồn tại trước khi lưu
                if (!Directory.Exists(_modelDir))
                    Directory.CreateDirectory(_modelDir);
                _mlContext.Model.Save(TrainedModel, trainingDataView.Schema, _modelPath);
                Console.WriteLine($"[MLVoucherService] Model saved to: {_modelPath}");
                if (File.Exists(_modelPath))
                    Console.WriteLine($"[MLVoucherService] Model file exists: {_modelPath}");
                else
                    throw new IOException($"Model file NOT FOUND after save: {_modelPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MLVoucherService] ERROR training or saving model: {ex.Message}\n{ex.StackTrace}");
                throw;
            }
        }

        // Dự đoán điểm phù hợp voucher
        public float Predict(VoucherTrainingData input)
        {
            if (TrainedModel == null)
            {
                if (!File.Exists(_modelPath))
                    throw new InvalidOperationException("Model chưa được train!");
                DataViewSchema schema;
                TrainedModel = _mlContext.Model.Load(_modelPath, out schema);
            }
            var predEngine = _mlContext.Model.CreatePredictionEngine<VoucherTrainingData, VoucherPrediction>(TrainedModel);
            var prediction = predEngine.Predict(input);
            return prediction.RelevanceScore;
        }
    }
}
