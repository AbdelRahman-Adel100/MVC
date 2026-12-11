namespace MVC.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; }
        public string Duration { get; set; }
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Membership> PlanSubscriptions { get; set; } = new HashSet<Membership>();
    }
}
