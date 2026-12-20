using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanService(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllPlansAsync();
            var updatedPlans = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            }); 
            return updatedPlans;
        }

        public async Task<PlanUpdatedViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            
            var plan = await _planRepository.GetPlanByIdAsync(id);
            if (plan is null)
            {

                return null;
            }
            if (!plan.IsActive)
            {

                return null;
            }
            var isPlanRegestered = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.UtcNow);
            if (isPlanRegestered)
            {

                return null;
            }

            var UpdatedPlane = new PlanUpdatedViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };
            return UpdatedPlane;
        }

      

        public async Task<bool> UpdatePlanAsync(int id, PlanUpdatedViewModel updatedPlan, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                return false;
            }

            var isActiveOrUpcomingMemberShip = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.UtcNow);
            if (isActiveOrUpcomingMemberShip)
            {
                return false;
            }

            plan.Price = updatedPlan.Price;
            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.UtcNow;

            var result = await _planRepository.UpdatePlanAsync(ct);
            if (result > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> ToggleStatus(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            var isActiveOrUpcomingMemberShip = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.UtcNow);
            if (plan is null || (plan.IsActive && isActiveOrUpcomingMemberShip))
            {
                return false;
            }
            plan.IsActive =! plan.IsActive;
            plan.UpdatedAt = DateTime.UtcNow;
            return await _planRepository.UpdatePlanAsync(ct) > 0;
        }

    }
}
