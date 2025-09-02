using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Kuptsov.Domain.Entities;
using Kuptsov.UI.Services;


namespace Kuptsov.UI.Areas.Admin.Pages
{
    public class DetailsModel : PageModel
    {
        private readonly ITrainsService _trainsService;
        private readonly ITrainTypesService _trainTypesService;

        public DetailsModel(ITrainsService trainsService, ITrainTypesService trainTypesService)
        {
            _trainsService = trainsService;
            _trainTypesService = trainTypesService;
        }

        public Trains Trains { get; set; } = default!;
        public List<TrainTypes> TrainTypes { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var response = await _trainsService.GetTrainByIdAsync(id.Value);
            if (!response.Success || response.Data == null)
            {
                return NotFound();
            }

            var response2 = await _trainTypesService.GetTrainTypesListAsync();
            if (response2.Success)
            {
                TrainTypes = response2.Data;
            }

            Trains = response.Data;
            return Page();
        }
    }
}
