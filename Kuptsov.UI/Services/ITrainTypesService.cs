using Kuptsov.Domain.Entities;
using Kuptsov.Domain.Models;

namespace Kuptsov.UI.Services
{
    public interface ITrainTypesService
    {
        /// <summary> 
        /// Getting a list of all train types 
        /// </summary> 
        /// <returns></returns>
        public Task<ResponseData<List<TrainTypes>>> GetTrainTypesListAsync();
    }
}
