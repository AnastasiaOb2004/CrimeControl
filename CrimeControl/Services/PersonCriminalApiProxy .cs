using CrimeControl.Models;

namespace CrimeControl.Services {
    public class PersonCriminalApiProxy : IPersonCriminalApiClient {
        private readonly PersonCriminalApiClient _realClient = new();

        public async Task<List<PersonCriminal>?> GetAllAsync() {
            Console.WriteLine("Proxy: Fetching all criminals...");
            return await _realClient.GetAllAsync();
        }

        public async Task<PersonCriminal?> GetByIdAsync(int id) {
            Console.WriteLine($"Proxy: Getting criminal by ID {id}");
            return await _realClient.GetByIdAsync(id);
        }

        public async Task<int?> AddAsync(PersonCriminal person) {
            Console.WriteLine("Proxy: Adding new criminal...");
            return await _realClient.AddAsync(person);
        }

        public async Task<bool> UpdateAsync(int id, PersonCriminal person) {
            if (!GlobalState.IsAdmin) {
                MessageBox.Show("Only admins can update criminals.", "Access denied");
                return false;
            }

            Console.WriteLine("Proxy: Updating criminal...");
            return await _realClient.UpdateAsync(id, person);
        }

        public async Task<bool> DeleteAsync(int id) {
            if (!GlobalState.IsAdmin) {
                MessageBox.Show("Only admins can delete criminals.", "Access denied");
                return false;
            }

            Console.WriteLine("Proxy: Deleting criminal...");
            return await _realClient.DeleteAsync(id);
        }
    }
}
