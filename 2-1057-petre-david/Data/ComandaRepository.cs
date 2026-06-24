using _2_1057_PETRE_DAVID.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace _2_1057_PETRE_DAVID.Data
{
    public class ComandaRepository : BaseRepository
    {
        public List<Comanda> GetComenzi()
        {
            List<Comanda> lista = new List<Comanda>();
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT Id, IdFurnizor, DataComanda, Status, ValoareTotala FROM Comenzi", conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Comanda c = new Comanda();
                            c.Id = reader.GetGuid(0);
                            c.IdFurnizor = reader.GetGuid(1);
                            c.DataComanda = reader.GetDateTime(2);
                            c.Status = reader.GetString(3);
                            c.ValoareTotala = reader.GetDecimal(4);

                            lista.Add(c);
                        }
                    }
                }
            }
            return lista;
        }

        public void AddComanda(Comanda c)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();

                if (c.Id == Guid.Empty)
                {
                    c.Id = Guid.NewGuid();
                }

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Comenzi (Id, IdFurnizor, DataComanda, Status, ValoareTotala) VALUES (@Id, @IdFurnizor, @DataComanda, @Status, @ValoareTotala)", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", c.Id);
                    cmd.Parameters.AddWithValue("@IdFurnizor", c.IdFurnizor);
                    cmd.Parameters.AddWithValue("@DataComanda", c.DataComanda);
                    cmd.Parameters.AddWithValue("@Status", c.Status);
                    cmd.Parameters.AddWithValue("@ValoareTotala", c.ValoareTotala);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateComanda(Comanda c)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Comenzi SET IdFurnizor=@IdFurnizor, DataComanda=@DataComanda, Status=@Status, ValoareTotala=@ValoareTotala WHERE Id=@Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", c.Id);
                    cmd.Parameters.AddWithValue("@IdFurnizor", c.IdFurnizor);
                    cmd.Parameters.AddWithValue("@DataComanda", c.DataComanda);
                    cmd.Parameters.AddWithValue("@Status", c.Status);
                    cmd.Parameters.AddWithValue("@ValoareTotala", c.ValoareTotala);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteComanda(Guid idComanda)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM DetaliiComenzi WHERE IdComanda=@IdComanda", conn))
                {
                    cmd.Parameters.AddWithValue("@IdComanda", idComanda);
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand("DELETE FROM Comenzi WHERE Id=@Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", idComanda);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}