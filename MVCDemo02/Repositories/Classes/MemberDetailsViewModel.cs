using MVCDemo03.ViewModels.Members;

namespace MVCDemo03.Repositories.Classes
{
    public class MemberDetailsViewModel:MemberViewModel
    {
        public string  DatfBirth { get; set; }
        public string  Address { get; set; }
        public string?  PlanName { get; set; }
        public string  MembershipStatus { get; set; }
        public string  MembershipStartDate { get; set; }
        public string  MembershipEndDate { get; set; }
        
    }
}
