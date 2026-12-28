using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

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

        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            _myContextClass.Add(trainer);
            try
            {
                var res = await _myContextClass.SaveChangesAsync(ct);
                return res;
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default)
        {
            return await _myContextClass.Trainers.AnyAsync(expression, ct);
        }

        public async Task<Trainer?> firstOrDefault(Expression<Func<Trainer, bool>> expression, bool tracking = false, CancellationToken ct = default)
        {
            if (tracking)
            {
                return await _myContextClass.Trainers.FirstOrDefaultAsync(expression, ct);
            }
            else
            {
                return await _myContextClass.Trainers.AsNoTracking().FirstOrDefaultAsync(expression, ct);
            }
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _myContextClass.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<bool> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            var isDeleted = _myContextClass.Trainers.Remove(trainer);
            return await SaveAsync(ct) > 0;
        }
        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _myContextClass.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
