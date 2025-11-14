using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HousingApp
{
    public class Agreements
    {
        public int AgreementId { get; set; }
        public string AgreementName { get; set; }
        public string Agreement {get; set; }

        public DateTime StartDate { get; set; }

        public List<Person> Persons { get; set; } = new List<Person>();
        public bool? AdminDecision { get; set; }
        public string Status { get; set; }
        public string DisplayText { get; set; }




    }
}
