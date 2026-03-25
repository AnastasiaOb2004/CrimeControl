using PersonCriminalService.Models;
using PersonCriminalService.Repository;

namespace PersonCriminalService.Services {
    public class PersonCriminalServiceLogic {
        private readonly PersonCriminalRepository _repository;

        public PersonCriminalServiceLogic(PersonCriminalRepository repository) {
            _repository = repository;
        }

        public Task<IEnumerable<PersonCriminal>> GetAllAsync() {
            return _repository.GetAll();
        }

        public Task<PersonCriminal?> GetByIdAsync(int id) {
            return _repository.Get(id);
        }

        public Task<int> AddAsync(PersonCriminal person) {
            return _repository.Add(person);
        }

        public Task<int> UpdateAsync(PersonCriminal person) {
            return _repository.Update(person);
        }

        public Task DeleteAsync(int id) {
            return _repository.Delete(id);
        }
    }
}
