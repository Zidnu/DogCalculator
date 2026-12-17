using API.CustomExceptions;
using API.Data;
using API.Dtos;
using API.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace API.Services
{
    // Laskee koiran päivittäisen ruokintatyypin ja kalorit iän ja treenin perusteella
    public class FeedingService(DataContext _repository) : IFeedingService
    {
        // Päivän treenikilometrit ja laskee ruokintatarpeet
        public async Task<FeedingInfoDto> FeedingForDog(int dogId, DateOnly? date = null)
        {
            var dog = await _repository.Dogs.FirstOrDefaultAsync(d => d.Id == dogId);
            if (dog == null)
            {
                throw new NotFoundException($"Dog {dogId} was not found!");
            }

            // Picking date
            var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
            // Check age
            var ageCategory = DogService.CheckAgeCategory(dog.BirthDate);
            // Check training day with date
            // AnyAsync tarkistaa booleonin toruusarvon (true/false)
            // Treenikilometrien laskenta yhteen
            var trainingKmDay = await _repository.TrainingLogs
                .Where(t => t.DogId == dogId && DateOnly.FromDateTime(t.Date) == targetDate)
                .SumAsync(t => (double?)t.DistanceKm) ?? 0.0;

            var isTrainingDay = trainingKmDay > 0;

            // What dog eats
            var feedingType = CheckFeedingType(ageCategory, trainingKmDay);
            // Calculate dogs caloeris
            var dailyKcal = CalculateDailyKcal(dog.WeightKg, ageCategory, isTrainingDay, trainingKmDay);

            return new FeedingInfoDto
            {
                FeedingType = feedingType,
                IsTrainingDay = isTrainingDay,
                DailyKcal = dailyKcal
            };
        }

        // Checks what dog eats
        // Valitaan ruokintatyyppi iän ja päivän treenien kilometrien mukaan
        private static string CheckFeedingType(string ageCategory, double trainingKmDay)
        {
            if (ageCategory == "Puppy")
            {
                return "Puppy Food";
            }
            if (ageCategory == "Senior")
            {
                if (trainingKmDay >= 20)
                return "Senior food (Heavy training. Give more food)";

                if (trainingKmDay > 0)
                return "Senior food (Normal training)";
            }
            if (trainingKmDay >= 20)
            {
                return "Heavy training. Give more food!";
            }
            if (trainingKmDay < 20)
            {
                return "Training feeding. Give more food!";
            }
            return "Normal food";
        }

        // Peruslepoenergia - rer
        // Lasketaan painon mukaan
        private static double CalculateRer(double weightKg)
        {
            return 70.0 * Math.Pow(weightKg, 0.75);
        }


        // Calculate dogs food
        // Laskee päivittäisen kaloritarpeen
        // rer, ikäluokka, treeni
        private static double CalculateDailyKcal(double weightKg, string ageCategory, bool isTrainingDay, double trainingKmDay)
        {
            // Laskennoissa hyödynnetty tekoälyä
            var rer = CalculateRer(weightKg);
            var bonusKcalKm = trainingKmDay * (weightKg * 0.4);

            if(ageCategory == "Puppy")
            {
                return Math.Round(rer * 2.5 + bonusKcalKm, 0);
            }
            if (ageCategory == "Senior")
            {
                var normalSenior = rer * (isTrainingDay ? 1.5 : 1.3);
                return Math.Round(normalSenior + bonusKcalKm, 0);
            }
            if (ageCategory == "Junior")
            {
                return Math.Round(rer * 1.7 + bonusKcalKm, 0);
            }

            var normalAdult = rer * 1.6;
            return Math.Round(normalAdult + bonusKcalKm, 0);
        }
    }
}
