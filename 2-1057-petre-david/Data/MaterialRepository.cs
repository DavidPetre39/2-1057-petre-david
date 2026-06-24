using _2_1057_PETRE_DAVID.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace _2_1057_PETRE_DAVID.Data
{
    public class MaterialRepository : BaseRepository
    {
        public List<Material> GetMateriale()
        {
            List<Material> lista = new List<Material>();
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Id, Denumire, Pret, Stoc, UnitateDeMasura FROM Materiale", conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Material m = new Material();

                            m.Id = reader.GetGuid(0);
                            m.Denumire = reader.GetString(1);
                            m.Pret = reader.GetDecimal(2);
                            m.Stoc = Convert.ToInt32(reader[3]);
                            m.UnitateDeMasura = reader.GetString(4);

                            lista.Add(m);
                        }
                    }
                }
            }
            return lista;
        }

        public void AddMaterial(Material m)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Materiale (Id, Denumire, Pret, Stoc, UnitateDeMasura) VALUES (@Id, @Denumire, @Pret, @Stoc, @UnitateDeMasura)", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", m.Id);
                    cmd.Parameters.AddWithValue("@Denumire", m.Denumire);
                    cmd.Parameters.AddWithValue("@Pret", m.Pret);
                    cmd.Parameters.AddWithValue("@Stoc", m.Stoc);
                    cmd.Parameters.AddWithValue("@UnitateDeMasura", m.UnitateDeMasura);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void UpdateMaterial(Material mModificat)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Materiale SET Denumire=@Denumire, Pret=@Pret, Stoc=@Stoc, UnitateDeMasura=@UnitateDeMasura WHERE Id=@Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", mModificat.Id);
                    cmd.Parameters.AddWithValue("@Denumire", mModificat.Denumire);
                    cmd.Parameters.AddWithValue("@Pret", mModificat.Pret);
                    cmd.Parameters.AddWithValue("@Stoc", mModificat.Stoc);
                    cmd.Parameters.AddWithValue("@UnitateDeMasura", mModificat.UnitateDeMasura);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteMaterial(Guid id)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Materiale WHERE Id=@Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}