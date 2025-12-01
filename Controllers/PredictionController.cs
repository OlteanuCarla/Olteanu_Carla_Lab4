using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Olteanu_Carla_Lab4.Data;
using Olteanu_Carla_Lab4.Models;
using static Olteanu_Carla_Lab4.PricePredictionModel;
//using static PricePrediction.MLModel;

namespace Olteanu_Carla_Lab4.Controllers
{
    public class PredictionController : Controller
    {
        private readonly AppDbContext _context;

        public PredictionController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Price(ModelInput input)
        {
            MLContext mlContext = new MLContext();
            // Create predection engine related to the loaded train model
            var modelPath = Path.Combine(Directory.GetCurrentDirectory(), "PricePredictionModel.mlnet");

            ITransformer mlModel = mlContext.Model.Load(modelPath, out var modelInputSchema);

            var predEngine = mlContext.Model.CreatePredictionEngine<ModelInput,
           ModelOutput>(mlModel);
            // Try model on sample data to predict fair price
            ModelOutput result = predEngine.Predict(input);
            ViewBag.Price = result.Score;
            var history = new PredictionHistory
            {
                PassengerCount = input.Passenger_count,
                TripTimeInSecs = input.Trip_time_in_secs,
                TripDistance = input.Trip_distance,
                PaymentType = string.IsNullOrWhiteSpace(input.Payment_type) ? "unknown" : input.Payment_type,
                PredictedPrice = result.Score,
                CreatedAt = DateTime.Now
            };

            _context.PredictionHistories.Add(history);
            await _context.SaveChangesAsync();
            return View(input);
        }
        [HttpGet]
        public async Task<IActionResult> History()
        {
            var history = await _context.PredictionHistories
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(history);
        }

    }
}
