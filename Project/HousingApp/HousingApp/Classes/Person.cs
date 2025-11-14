using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HousingApp
{ 
    public class Person
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role {  get; set; }
        public string Room {  get; set; }
        public int Age { get; set; }
        public List<Jobs> AssignedJobs { get; set; }

        public Person() 
        {
            AssignedJobs = new List<Jobs>();
        }
        public void AssignJob(Jobs job)
        {
            if (!AssignedJobs.Contains(job))
            {
                AssignedJobs.Add(job);
            }
        }
    }
}
 