using _2_1057_PETRE_DAVID.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace _2_1057_PETRE_DAVID.Data
{
    public class DetaliiComandaRepository : BaseRepository
    {
        public List<DetaliiComanda> GetToateDetaliile()
        {
            List<DetaliiComanda> lista = new List<DetaliiComanda>();
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Id, IdComanda, IdMaterial, Cantitate, PretUnitate FROM DetaliiComenzi", conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DetaliiComanda d = new DetaliiComanda();
                            d.Id = reader.GetGuid(0);
                            d.IdComanda = reader.GetGuid(1);
                            d.IdMaterial = reader.GetGuid(2);
                            d.Cantitate = Convert.ToInt32(reader[3]);
                            d.PretUnitate = reader.GetDecimal(4);
                            lista.Add(d);
                        }
                    }
                }
            }
            return lista;
        }
        public List<DetaliiComanda> GetDetaliiPentruComanda(Guid idComanda)
        {
            List<DetaliiComanda> lista = new List<DetaliiComanda>();
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT Id, IdComanda, IdMaterial, Cantitate, PretUnitate FROM DetaliiComenzi", conn))
                {
                    cmd.Parameters.AddWithValue("@IdComanda", idComanda);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DetaliiComanda d = new DetaliiComanda();
                            d.Id = reader.GetGuid(0);
                            d.IdComanda = reader.GetGuid(1);
                            d.IdMaterial = reader.GetGuid(2);
                            d.Cantitate = Convert.ToInt32(reader[3]);
                            d.PretUnitate = reader.GetDecimal(4);

                            lista.Add(d);
                        }
                    }
                }
            }
            return lista;
        }

        public void UpdateDetaliiComanda(DetaliiComanda d)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE DetaliiComenzi SET Cantitate=@Cantitate, PretUnitate=@PretUnitate WHERE Id=@Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", d.Id);
                    cmd.Parameters.AddWithValue("@Cantitate", d.Cantitate);
                    cmd.Parameters.AddWithValue("@PretUnitate", d.PretUnitate);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void AddDetaliiComanda(DetaliiComanda d)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                if (d.Id == Guid.Empty) d.Id = Guid.NewGuid();

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO DetaliiComenzi (Id, IdComanda, IdMaterial, Cantitate, PretUnitate) VALUES (@Id, @IdComanda, @IdMaterial, @Cantitate, @PretUnitate)", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", d.Id);
                    cmd.Parameters.AddWithValue("@IdComanda", d.IdComanda);
                    cmd.Parameters.AddWithValue("@IdMaterial", d.IdMaterial);
                    cmd.Parameters.AddWithValue("@Cantitate", d.Cantitate);
                    cmd.Parameters.AddWithValue("@PretUnitate", d.PretUnitate);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}