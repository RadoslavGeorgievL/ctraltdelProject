using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HousingApp
{
    public class Jobs
    {
        public int JobId {  get; set; }
        public string JobName { get; set; }
        public string JobDescription { get; set; }
        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }
        public int PersonId { get; set; }
        public Person AssignedPerson { get; set; }

        public List<Jobs> JobsList;

        public Jobs() 
        { 
            JobsList = new List<Jobs>();

        }
        public void AssignPerson(Person person)
        {
            if (person == null)
            {
                throw new ArgumentNullException(nameof(person));
            }

            if (AssignedPerson != null && AssignedPerson.Id == person.Id)
            {
                // Already assigned to this person, no need to update
                return;
            }

            AssignedPerson = person;

            if (!person.AssignedJobs.Contains(this))
            {
                person.AssignJob(this); // Make sure this method is correctly implemented
            }

            HousingDbManager housingDbManager = new HousingDbManager();
            housingDbManager.UpdateJobPersonId(this.JobId, person.Id);
        }
    }
}
