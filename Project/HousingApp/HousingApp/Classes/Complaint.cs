using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HousingApp
{
    public class Complaint
    {
        public int ComplaintId {  get; set; }
        public string ComplaintName { get; set; }
        public string ComplaintDescription { get; set; }
        public DateTime Datecomplaint { get; set; } 
    }
}
