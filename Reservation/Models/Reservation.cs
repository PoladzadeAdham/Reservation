using Reservation.Models.Common;

namespace Reservation.Models
{
    public class Reservation : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int CityId { get; set; }
        public City City { get; set; }
        public bool IsBoarding { get; set; }
        public bool IsFooding { get; set; }
        public bool IsSightSeeing { get; set; }
        public int CouponId { get; set; }
        public Coupon Coupon { get; set; }
        public bool IsTermAccepted { get; set; }

    }
}
