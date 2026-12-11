namespace MVC.Entities
{
    public class Membership : BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int PlanID { get; set; }
        public Plan Plan { get; set; }

        public int MemberID { get; set; }
        public Member Member { get; set; }
    }
}
