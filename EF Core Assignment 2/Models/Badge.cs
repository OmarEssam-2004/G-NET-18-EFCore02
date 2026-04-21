using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignment_2.Models
{
    public class Badge
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public DateTime IssuedAt { get; set; }
        public string Tier { get; set; }
        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }
    }
}
