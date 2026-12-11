using MVC.Entities.Enums;

namespace MVC.Entities
{
    public class Trainer : User
    {
        public DateTime HireDate{ get; set; }
        public Speciality Speciality{ get; set; }

        public ICollection<Session> TrainerSession { get; set; } = new HashSet<Session>();
    }
}
