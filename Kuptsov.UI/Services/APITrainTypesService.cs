using Kuptsov.Domain.Entities;
using Kuptsov.Domain.Models;
using static Kuptsov.UI.Services.APITrainTypesService;

namespace Kuptsov.UI.Services
{
    public class APITrainTypesService(HttpClient httpClient) : ITrainTypesService
    {
        public async Task<ResponseData<List<TrainTypes>>> GetTrainTypesListAsync()
        {
            var result = await httpClient.GetAsync(httpClient.BaseAddress);
            if (result.IsSuccessStatusCode)
            {
                var trainTypes = await result.Content.ReadFromJsonAsync<List<TrainTypes>>();
                return new ResponseData<List<TrainTypes>>
                {
                    Data = trainTypes,
                    Success = true
                };
            };

            var response = new ResponseData<List<TrainTypes>>
            {
                Success = false,
                ErrorMessage = "TrainTypesAPI Data Reading Error"
            };
            return response;
        }
    }
}
