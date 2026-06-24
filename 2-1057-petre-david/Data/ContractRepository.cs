using _2_1057_PETRE_DAVID.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace _2_1057_PETRE_DAVID.Data
{
    public class ContractRepository : BaseRepository
    {
       public List<Contract> GetContracte()
        {
            List<Contract> lista = new List<Contract>();
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Id, IdFurnizor, DataSemnare, DataExpirare, Valoare FROM Contracte", conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Contract c = new Contract();

                            c.Id = reader.GetGuid(0);
                            c.IdFurnizor = reader.GetGuid(1);
                            c.DataSemnare = reader.GetDateTime(2);
                            c.DataExpirare = reader.GetDateTime(3);
                            c.Valoare = reader.GetDecimal(4);

                            lista.Add(c);
                        }
                    }
                }
            }
            return lista;
        }

        public void AddContract(Contract c)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                if (c.Id == Guid.Empty)
                {
                    c.Id = Guid.NewGuid();
                }
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Contracte (Id, IdFurnizor, DataSemnare, DataExpirare, Valoare) VALUES (@Id, @IdFurnizor, @DataSemnare, @DataExpirare, @Valoare)", conn))
                {

                    cmd.Parameters.AddWithValue("@Id", c.Id);
                    cmd.Parameters.AddWithValue("@IdFurnizor", c.IdFurnizor);
                    cmd.Parameters.AddWithValue("@DataSemnare", c.DataSemnare);
                    cmd.Parameters.AddWithValue("@DataExpirare", c.DataExpirare);
                    cmd.Parameters.AddWithValue("@Valoare", c.Valoare);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void UpdateContract(Contract cModificat)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Contracte SET IdFurnizor=@IdFurnizor, DataSemnare=@DataSemnare, DataExpirare=@DataExpirare, Valoare=@Valoare WHERE Id=@Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", cModificat.Id);
                    cmd.Parameters.AddWithValue("@IdFurnizor", cModificat.IdFurnizor);
                    cmd.Parameters.AddWithValue("@DataSemnare", cModificat.DataSemnare);
                    cmd.Parameters.AddWithValue("@DataExpirare", cModificat.DataExpirare);
                    cmd.Parameters.AddWithValue("@Valoare", cModificat.Valoare);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void DeleteContract(Guid id)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Contracte WHERE Id=@Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}