using MVC.Entities.Enums;

namespace MVC.Entities
{
    public class User : BaseEntity
    {
        public string Name  { get; set; }
        public string Email  { get; set; }
        public string Phone  { get; set; }
        public Gender Gender  { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Address Address { get; set; }
    }
}
