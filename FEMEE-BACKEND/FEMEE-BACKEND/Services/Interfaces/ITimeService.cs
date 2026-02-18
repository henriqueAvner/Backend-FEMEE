using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Interfaces;
using System.Linq.Expressions;

namespace FEMEE_BACKEND.Services.Interfaces
{
    public interface ITimeService
    {
        Task<Time> CreateTimeAsync(Time time);
        Task<Time?> GetTimeByIdAsync(int id);
        Task<IEnumerable<Time>> GetAllTimesAsync();
        Task<Time> UpdateTimeAsync(Time time, int id);
        Task DeleteTimeAsync(int id, Time time);

        Task<Time> GetBySlugAsync(string slug);
        Task<IEnumerable<Time>> GetRankingAsync(int top = 10);
        Task<IEnumerable<Time>> GetTimesWithPlayersAsync();

        Task<IEnumerable<Time>> GetTimesByCampeonatoIdAsync(int campeonatoId);

        Task AtualizarVitoriasAsync(int timeId, int pontos = 3);
        Task AtualizarEmpatesAsync(int timeId, int pontos = 1);
        Task AtualizarDerrotasAsync(int timeId, int pontos = -3);


    }
}
