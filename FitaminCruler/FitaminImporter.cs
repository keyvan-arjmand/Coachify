using System.Text.Json;
using Application.Dtos.ExtractSports;
using Domain.Database;
using Domain.Entities.Sports;

namespace FitaminCruler;

public class FitaminImporter
{
    private readonly HttpClient _httpClient;
    private readonly AppDbContext _db;

    public FitaminImporter(HttpClient httpClient, AppDbContext db)
    {
        _httpClient = httpClient;
        _db = db;
    }

    public async Task ImportExercisesAsync()
    {
        var limit = 10;
        var offset = 0;
        var hasMore = true;

        while (hasMore)
        {
            var filter = $@"{{
                ""sort"":[{{""field"":""name"",""dir"":""asc""}}],
                ""page"":{{""limit"":{limit},""offset"":{offset}}}, 
                ""filters"":[]
            }}";

            var url = "https://services.fitamin.ir/fitamin-central-service/api/fitamin/exercises?filter=" +
                      Uri.EscapeDataString(filter);

            var json = await _httpClient.GetStringAsync(url);
            var response = JsonSerializer.Deserialize<ExFitaDto.ExerciseResponse>(json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (response == null || !response.Items.Any())
            {
                hasMore = false;
                continue;
            }

            foreach (var ex in response.Items)
            {
                // اگر قبلا وارد شده، رد کن
                // if (_db.Experiences.Any(e => e.Id == ex.Id)) continue;

                var experience = new Experience
                {
                    Name = ex.Name,
                    Level = 1,
                    Description = "Imported from Fitamin API",
                };

                _db.Experiences.Add(experience);

                // Media
                if (ex.Media != null)
                {
                    _db.Media.Add(new Media
                    {
                        ImageThumbUrl = ex.Media.ImageThumbUrl,
                        ImageUrl = ex.Media.ImageUrl,
                        VideoUrl =string.Empty,
                    });
                }

                // Tags
                // foreach (var tag in ex.Tags.Where(tag => !_db.Tags.Any(t => t.Id == tag.Id)))
                // {
                //     _db.Tags.Add(new Tag
                //     {
                //         Id = tag.Id,
                //         Name = tag.Name,
                //         Order = 0,
                //         Created = DateTime.Now,
                //         Updated = DateTime.Now,
                //         WorkoutGroupId = 1 // موقت
                //     });
                // }

                // Muscles
                // foreach (var muscle in ex.Muscles.Where(muscle => !_db.Muscles.Any(m => m.Id == muscle.Id)))
                // {
                //     _db.Muscles.Add(new Muscle
                //     {
                //         Id = muscle.Id,
                //         Name = muscle.Name,
                //         MuscleGroupId = 1 // موقت
                //     });
                // }

                // Equipments
                foreach (var eq in ex.Equipments.Where(eq => !_db.Equipment.Any(m => m.Id == eq.Id)))
                {
                    _db.Equipment.Add(new Equipment
                    {
                        Id = eq.Id,
                        Name = eq.Name,
                    });
                }

                // Focus Areas
                // foreach (var fa in ex.FocusAreas.Where(fa => !_db.FocusAreas.Any(f => f.Id == fa.Id)))
                // {
                //     _db.FocusAreas.Add(new FocusArea
                //     {
                //         Id = fa.Id,
                //         Name = fa.Name,
                //     });
                // }
            }

            await _db.SaveChangesAsync();

            offset += limit;
            hasMore = false;
            // hasMore = response.Items.Count == limit;
        }
    }
}