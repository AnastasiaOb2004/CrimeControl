using CrimeControl.Models;

namespace CrimeControl.Services {
    public interface IPersonCriminalApiClient {
        Task<List<PersonCriminal>?> GetAllAsync();
        Task<PersonCriminal?> GetByIdAsync(int id);
        Task<int?> AddAsync(PersonCriminal person);
        Task<bool> UpdateAsync(int id, PersonCriminal person);
        Task<bool> DeleteAsync(int id);
    }
}
