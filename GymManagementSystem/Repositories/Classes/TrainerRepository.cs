using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepsitory
    {
        private readonly MyContextClass _myContextClass;

        public TrainerRepository(MyContextClass myContextClass)
        {
            _myContextClass = myContextClass;
        }


        async Task<IEnumerable<Trainer>> ITrainerRepsitory.GetAllTrainersAsync(CancellationToken ct)
        {
            return await _myContextClass.Trainers.ToListAsync(ct);
        }
        public async Task<Trainer?> GetTrainerByIdAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _myContextClass.Trainers.FirstOrDefaultAsync(t => t.Id == trainerId, ct);
            return trainer;
        }
    }
}
