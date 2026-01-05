using Reservation.Models.Common;

namespace Reservation.Models
{
    public class Coupon : BaseEntity
    {
        public DateTime ExpireDate { get; set; }
        public string Title { get; set; }
        public ICollection<Reservation> Reservations { get; set; }    

    }
}
