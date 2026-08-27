using GymSystemBLL.BusinessServices.Implementation;
using GymSystemBLL.View_Models.MembershipsVms;

namespace GymSystemBLL.BusinessServices.Interfaces
{
    public interface IMembershipService
    {
        IEnumerable<MembershipViewModel> GetAllMemberships();
        IEnumerable<PlanSelectListViewModel> GetPlansForDropDown();
        IEnumerable<MemberSelectListViewModel> GetMembersForDropDown();
        bool CreateMembership(CreateMembershipViewModel model);
        bool DeleteMembership(int MemberId);


    }
}
