using System.ComponentModel.DataAnnotations.Schema;

namespace MVC.Entities
{
    public class Session : BaseEntity
    {
        public string Capacity { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int TrainerId { get; set; }

        [InverseProperty(nameof(Trainer.TrainerSession))]
        public Trainer Trainer{ get; set; }
    }
}
