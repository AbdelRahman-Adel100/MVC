namespace MVC.Entities
{
    public class Member : User
    {
        public string? Photo { get; set; }

        public ICollection<Membership> MemberSubscriptions { get; set; } = new HashSet<Membership>();

    }
}
