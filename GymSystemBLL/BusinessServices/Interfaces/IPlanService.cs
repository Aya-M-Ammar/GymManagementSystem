using GymSystemBLL.View_Models.PlanVm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemBLL.BusinessServices.Interfaces
{
    public interface IPlanService
    {
        IEnumerable<PlanViewModel> GetAllPlans();

        PlanViewModel? GetPlanDetails(int PlanId);

        PlanToUpdateViewModel? GetPlanToUpdate(int PlanId);

        bool UpdatePlan(int planId,PlanToUpdateViewModel planToUpdate);

        bool ToggleStatus(int planId);
    }
}
