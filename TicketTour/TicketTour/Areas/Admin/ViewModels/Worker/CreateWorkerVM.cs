using TicketTour.Models;

namespace TicketTour.Areas.Admin.ViewModels.Worker
{
    public class CreateWorkerVM
    {
        public string Name { get; set; }
        public int DesignationId { get; set; }
        public IFormFile ImageFile { get; set; }
        public List<Designation> Designations { get; set; } = new List<Designation>();
    }
}
