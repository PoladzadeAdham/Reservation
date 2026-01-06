using Reservation.Models.Common;

namespace Reservation.Models
{
    public class City : BaseEntity
    {
        public string Name { get; set; }
        public ICollection<Reservation>? Reservations { get; set; }

    }
}
