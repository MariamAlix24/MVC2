namespace MVC2.Entities
{
    using MVC2.Entities.Enums;
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialty Specialty { get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
