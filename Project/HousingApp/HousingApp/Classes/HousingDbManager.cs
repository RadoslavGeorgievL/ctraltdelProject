using HousingApp.User;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace HousingApp
{
    public class HousingDbManager
    {
        List<Agreements> agreements = new List<Agreements>();
        List<Jobs> jobs = new List<Jobs>();
        List<Rule> rules = new List<Rule>();
        List<Complaint> complaints = new List<Complaint>();
        List<Person> persons = new List<Person>();
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi530206_studenth;User Id=dbi530206_studenth;Password=112233;\r\n";

        public string GetUserRole(string username, string password)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT Role,ID FROM Person WHERE username = @username AND password = @password";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@password", password);

                connection.Open();

                var result = command.ExecuteScalar();
                return result?.ToString(); // Convert to string if result is not null
            }
        }
        public int GetUserID(string username, string password)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT ID FROM Person WHERE username = @username AND password = @password";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@password", password);

                connection.Open();

                var result = command.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }
        public List<Person> GetUsers()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "Select * from Person";
                SqlCommand command = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Person user = new Person
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Username = reader["Username"].ToString(),
                            Password = reader["Password"].ToString(),
                            Role = reader["Role"].ToString(),
                            Room = reader["Room"].ToString(),
                            Age = Convert.ToInt32(reader["Age"]),
                        };
                        persons.Add(user);
                    }
                }
            }
            return persons;
        }

        public void AddPerson(string Userame, string Password, string Role, string Room, int Age)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "INSERT Into Person (Username, Password, Role, Room, Age) VALUES (@Username, @Password, @Role, @Room, @Age) ";
                using (var command = new SqlCommand(query, conn))
                {

                    command.Parameters.AddWithValue("@Username", Userame);
                    command.Parameters.AddWithValue("@Password", Password);
                    command.Parameters.AddWithValue("@Role", Role);
                    command.Parameters.AddWithValue("@Room", Room);
                    command.Parameters.AddWithValue("@Age", Age);



                    command.ExecuteNonQuery();

                }

            }
        }
        public void DeleteUser(int ID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "DELETE from Person where id = @id";

                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@id", ID);
                    command.ExecuteNonQuery();
                }
            }
        }
        public void EditSUser(int id, string Username, string Password, string Role, string Room, int Age)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "UPDATE Person SET Username = @Username, Password = @Password, Role = @Role, Room = @Room, Age = @Age WHERE Id = @Id";

                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    command.Parameters.AddWithValue("@Username", Username);
                    command.Parameters.AddWithValue("@Password", Password);
                    command.Parameters.AddWithValue("@Role", Role);
                    command.Parameters.AddWithValue("@Room", Room);
                    command.Parameters.AddWithValue("@Age", Age);


                    command.ExecuteNonQuery();
                }
            }
        }
        public Person GetPersonById(int id)
        {
            Person user = null;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Person WHERE Id = @id";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@id", id);

                conn.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        user = new Person
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Username = reader["Username"].ToString(),
                            Password = reader["Password"].ToString(),
                            Role = reader["Role"].ToString(),
                            Room = reader["Room"].ToString(),
                            Age = Convert.ToInt32(reader["Age"]),


                        };

                    }
                }
            }


            return user;
        }
        public List<Rule> GetRules()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "Select * from Rules";
                SqlCommand command = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Rule rule = new Rule
                        {
                            RuleId = Convert.ToInt32(reader["RuleID"]),
                            Name = reader["RuleName"].ToString(),
                            Description = reader["RuleText"].ToString(),
                            Daterule = Convert.ToDateTime(reader["Daterule"])

                        };
                        rules.Add(rule);
                    }
                }
            }
            return rules;
        }
        public Rule GetRuleById(int RuleID)
        {
            Rule rule = null;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Rules WHERE RuleID = @RuleID";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@RuleID", RuleID);

                conn.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        rule = new Rule
                        {
                            RuleId = Convert.ToInt32(reader["RuleID"]),
                            Name = reader["RuleName"].ToString(),
                            Description = reader["RuleText"].ToString(),
                            Daterule = Convert.ToDateTime(reader["Daterule"])
                        };

                    }
                }
            }
            return rule;
        }
        public void AddRule(string ruleName, string ruleText, DateTime ruleDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "INSERT INTO Rules (RuleName, RuleText, Daterule) VALUES (@RuleName, @RuleText, @Daterule)";
                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@RuleName", ruleName);
                    command.Parameters.AddWithValue("@RuleText", ruleText);
                    command.Parameters.AddWithValue("@Daterule", ruleDate);

                    command.ExecuteNonQuery();
                }
            }
        }
        public void EditRule(int RuleID, string ruleName, string ruleText, DateTime ruleDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "UPDATE Rules SET RuleName = @RuleName, RuleText = @RuleText, Daterule = @Daterule WHERE RuleID = @RuleID";
                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@RuleID", RuleID);
                    command.Parameters.AddWithValue("@RuleName", ruleName);
                    command.Parameters.AddWithValue("@RuleText", ruleText);
                    command.Parameters.AddWithValue("@Daterule", ruleDate);
                    // Parameter name does not need brackets

                    command.ExecuteNonQuery();
                }
            }
        }
        public void DeleteRule(int RuleID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "DELETE from Rules where RuleID = @RuleID";

                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@RuleID", RuleID);
                    command.ExecuteNonQuery();
                }
            }
        }
        public List<Complaint> GetComplaints()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "Select * from Complaints";
                SqlCommand command = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Complaint complaint = new Complaint
                        {
                            ComplaintId = Convert.ToInt32(reader["ComplaintID"]),
                            ComplaintName = reader["ComplaintName"].ToString(),
                            ComplaintDescription = reader["Complaint"].ToString(),
                            Datecomplaint = Convert.ToDateTime(reader["Date"])

                        };
                        complaints.Add(complaint);
                    }
                }
            }
            return complaints;

        }
        public List<Jobs> GetJobs()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "Select * from Jobs";
                SqlCommand command = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Jobs job = new Jobs
                        {
                            JobId = Convert.ToInt32(reader["JobID"]),
                            JobName = reader["JobName"].ToString(),
                            JobDescription = reader["Job"].ToString(),
                            DateStart = Convert.ToDateTime(reader["DateStart"]),
                            DateEnd = Convert.ToDateTime(reader["DateEnd"]),


                        };
                        jobs.Add(job);
                    }
                }
            }
            return jobs;
        }
        public Jobs GetJobByID(int jobID)
        {
            Jobs job = null;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Jobs WHERE JobID = @JobID";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@JobID", jobID);

                conn.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        job = new Jobs
                        {
                            JobId = Convert.ToInt32(reader["JobID"]),
                            JobName = reader["JobName"].ToString(),
                            JobDescription = reader["Job"].ToString(),
                            DateStart = Convert.ToDateTime(reader["DateStart"]),
                            DateEnd = Convert.ToDateTime(reader["DateEnd"])

                        };
                    }
                }
            }
            return job;
        }
        public Jobs GetJobDesByID(int jobID)
        {
            Jobs job = null;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Jobs WHERE JobID = @JobID";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@JobID", jobID);

                conn.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        job = new Jobs
                        {
                           
                            JobDescription = reader["Job"].ToString(),
                            

                        };
                    }
                }
            }
            return job;
        }
        public void AddJob(string jobName, string jobDescription, DateTime dateStart, DateTime dateEnd/* Person personId*/)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "INSERT INTO Jobs (JobName, Job, DateStart, DateEnd) VALUES (@JobName, @Job, @DateStart, @DateEnd)";
                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("JobName", jobName);
                    command.Parameters.AddWithValue("@Job", jobDescription);
                    command.Parameters.AddWithValue("@DateStart", dateStart);
                    command.Parameters.AddWithValue("@DateEnd", dateEnd);
                    //command.Parameters.AddWithValue("@PersonID", personId);

                    command.ExecuteNonQuery();
                }
            }
        }
        public void UpdateJobPersonId(int jobId, int personId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "UPDATE Jobs SET PersonID = @PersonID WHERE JobID = @JobID";
                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@PersonID", personId);
                    command.Parameters.AddWithValue("@JobID", jobId);
                    command.ExecuteNonQuery();
                }
            }
        }
        public List<Jobs> GetUserJobs(int userId)
        {
            List<Jobs> userJobs = new List<Jobs>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Jobs WHERE PersonID = @UserId";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@UserId", userId);

                conn.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Jobs job = new Jobs
                        {
                            JobId = Convert.ToInt32(reader["JobID"]),
                            JobName = reader["JobName"].ToString(),
                            JobDescription = reader["Job"].ToString(),
                            DateStart = Convert.ToDateTime(reader["DateStart"]),
                            DateEnd = Convert.ToDateTime(reader["DateEnd"]),
                            // Add other fields if necessary
                        };

                        userJobs.Add(job);
                    }
                }
            }

            return userJobs;
        }
        public void DeleteJob(int JobID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "DELETE from Jobs where JobID = @JobID";

                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@JobID", JobID);
                    command.ExecuteNonQuery();
                }
            }
        }

        public Complaint GetComplaintById(int ComplaintID)
        {
            Complaint complaint = null;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Complaints WHERE ComplaintID = @ComplaintID";
                SqlCommand command = new SqlCommand(query, conn);
                command.Parameters.AddWithValue("@ComplaintID", ComplaintID);

                conn.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        complaint = new Complaint
                        {
                            ComplaintId = Convert.ToInt32(reader["ComplaintID"]),
                            ComplaintName = reader["ComplaintName"].ToString(),
                            ComplaintDescription = reader["Complaint"].ToString(),
                            Datecomplaint = Convert.ToDateTime(reader["Date"])
                        };

                    }
                }
            }
            return complaint;
        }
        public void AddComplaint(string complaintName, string complaintText, DateTime complaintDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "INSERT INTO Complaints (ComplaintName, Complaint, Date) VALUES (@ComplaintName, @Complaint, @Date)";
                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@ComplaintName", complaintName);
                    command.Parameters.AddWithValue("@Complaint", complaintText);
                    command.Parameters.AddWithValue("@Date", complaintDate);

                    command.ExecuteNonQuery();
                }
            }
        }
        public void DeleteComplaint(int ComplaintID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "DELETE from Complaints where ComplaintID = @ComplaintID";

                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@ComplaintID", ComplaintID);
                    command.ExecuteNonQuery();
                }
            }
        }
        public void AddAggrement(string AgrName, string Agreement, DateTime Date)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "INSERT INTO Agreements (AgreementName, Agreement, Date) VALUES (@AgreementName, @Agreement, @Date)";
                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@AgreementName", AgrName);
                    command.Parameters.AddWithValue("@Agreement", Agreement);
                    command.Parameters.AddWithValue("@Date", Date);

                    command.ExecuteNonQuery();
                }
            }
        }
        public void DeleteAgreement(int AgreementID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "DELETE from Agreement where AgreementID = @AgreementID";

                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@AgreementID", AgreementID);
                    command.ExecuteNonQuery();
                }
            }
        }
        
        public void AddVote(int personId, int agreementId, bool vote)
        {
            if (!HasUserVoted(personId))
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    var query = "INSERT INTO PersonAgreements (PersonID, AgreementID, Vote) VALUES (@PersonID, @AgreementID, @Vote)";
                    using (var command = new SqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@PersonID", personId);
                        command.Parameters.AddWithValue("@AgreementID", agreementId);
                        command.Parameters.AddWithValue("@Vote", vote);

                        command.ExecuteNonQuery();
                    }
                }
            }
            else
            {
                MessageBox.Show("You have already voted and can only vote once.");
            }
        }


        private bool HasUserVoted(int personId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM PersonAgreements WHERE PersonID = @PersonID";
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@PersonID", personId);

                    conn.Open();
                    int count = (int)command.ExecuteScalar();

                    return count > 0;
                }
            }
        }


        public Dictionary<int, (int AgreeCount, int DisagreeCount)> GetVoteCounts()
        {
            var counts = new Dictionary<int, (int AgreeCount, int DisagreeCount)> ();

           
           using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                SELECT AgreementID, 
                SUM(CASE WHEN Vote = 1 THEN 1 ELSE 0 END) as AgreeCount, 
                SUM(CASE WHEN Vote = 0 THEN 1 ELSE 0 END) as DisagreeCount
                FROM PersonAgreements
                GROUP BY AgreementID";

                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int agreementId = reader.GetInt32(0);
                            int agreeCount = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                            int disagreeCount = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
                            counts.Add(agreementId, (agreeCount, disagreeCount));
                        }
                    }
                }
            }

            
         return counts;
        }
        public void SetAdminDecision(int agreementId, bool decision)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "UPDATE Agreements SET AdminDecision = @Decision WHERE AgreementID = @AgreementID";
                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@AgreementID", agreementId);
                    command.Parameters.AddWithValue("@Decision", decision);
                    command.ExecuteNonQuery();
                }
            }
        }
       
        public List<Agreements> GetAgreementWithStatus()
        {
            var agreements = GetAgreement2();
            var voteCounts = GetVoteCounts();

            foreach (var agreement in agreements)
            {
                voteCounts.TryGetValue(agreement.AgreementId, out var counts);

                if (agreement.AdminDecision.HasValue)
                {
                    agreement.Status = agreement.AdminDecision.Value ? "Agreed" : "Disagreed";
                }
                else
                {
                    agreement.Status = "Waiting";
                }

                agreement.DisplayText = $"{agreement.AgreementName} - Agree: {counts.AgreeCount}, Disagree: {counts.DisagreeCount}, Status: {agreement.Status}";
            }

            return agreements;
        }


        public List<Agreements> GetAgreement2()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "Select * from Agreements";
                SqlCommand command = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Agreements agg = new Agreements()
                        {
                            AgreementId = Convert.ToInt32(reader["AgreementID"]),
                            AgreementName = reader["AgreementName"].ToString(),
                            Agreement = reader["Agreement"].ToString(),
                            StartDate = Convert.ToDateTime(reader["Date"]),
                            AdminDecision = reader["AdminDecision"] as bool?,
                        };
                        agreements.Add(agg);
                    }
                }
            }
            return agreements;
        }
        
         public Agreements GetAgreementbyDes(int aggrementid)
        {
            Agreements agreements = null;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {

                string query = "Select * from Agreements WHERE AgreementID=@AgreementID";
                SqlCommand command = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                   
                       agreements = new Agreements
                        {
                            
                            Agreement = reader["Agreement"].ToString(),
                            
                        };
                    
                }
            }
            return agreements;
        }
    



    }
}
