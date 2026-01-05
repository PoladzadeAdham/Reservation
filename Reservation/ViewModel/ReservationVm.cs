using Reservation.Models;
using Reservation.Models.Common;

namespace Reservation.ViewModel
{
    public class ReservationVm
    {

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int CityId { get; set; }
        public bool IsBoarding { get; set; }
        public bool IsFooding { get; set; }
        public bool IsSightSeeing { get; set; }
        public string CouponName { get; set; }
        public bool IsTermAccepted { get; set; }


    }
}
