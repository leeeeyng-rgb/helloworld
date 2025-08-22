using System.Collections.Generic;
using HelloWorldAPI.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

namespace HelloWorldAPI.Data
{
    public class CandidateRepository
    {
        private readonly string _connectionString;

        public CandidateRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Candidate> GetTopCandidates(int top = 10)
        {
            var candidates = new List<Candidate>();
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var query = $"SELECT TOP {top} CandidateID, CandidateCode FROM Candidate";
                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var candidateID = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                        var candidateCode = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                        candidates.Add(new Candidate
                        {
                            CandidateID = candidateID,
                            CandidateCode = candidateCode
                        });
                    }
                }
            }
            return candidates;
        }
    }
}
