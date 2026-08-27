using GymSystemBLL.View_Models;
using GymSystemBLL.View_Models.MemberVm;

namespace GymSystemBLL.BusinessServices.Interfaces
{
    public interface IMemberService
    {
       
        IEnumerable<MemberViewModel> GetAllMembers();

        bool CreateMember(CreateMemberViewModel createMember);

        MemberViewModel? GetMemberDetails(int memberId);

        HealthRecordViewModel? GetMemberHealthDetails(int memberId);

        MemberToUpdateViewModel? GetMemberDetailsToUpdate(int memberId);

        bool UpdateMember(int memberId,MemberToUpdateViewModel memberToUpdate);

        bool RemoveMember(int memberId);
    }
}
