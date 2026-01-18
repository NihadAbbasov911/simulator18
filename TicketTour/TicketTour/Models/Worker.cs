using TicketTour.Models.Base;

namespace TicketTour.Models
{
    public class Worker:BaseEntity
    {
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public string? XUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? InstagramUrl { get; set; }

         public string? LinkedinUrl { get; set; }
        public int DesignationId { get; set; }
        public Designation Designation { get; set; }



    }
}
