using _2_1057_PETRE_DAVID.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace _2_1057_PETRE_DAVID.Data
{
    public class FurnizorRepository : BaseRepository
    {
        public List<Furnizor> GetFurnizori()
        {
            List<Furnizor> lista = new List<Furnizor>();

            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();

                string query = "SELECT Id, Nume, Telefon, Email, Adresa FROM Furnizori";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Furnizor f = new Furnizor();

                            f.Id = reader.GetGuid(0);
                            f.Nume = reader.GetString(1);
                            f.Telefon = reader.GetString(2);
                            f.Email = reader.GetString(3);
                            f.Adresa = reader.GetString(4);

                            lista.Add(f);
                        }
                    }
                }
            }
            return lista;
        }
        public void AddFurnizor(Furnizor f)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Furnizori (Id, Nume, Telefon, Email, Adresa) VALUES (@Id, @Nume, @Telefon, @Email, @Adresa)", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", f.Id);
                    cmd.Parameters.AddWithValue("@Nume", f.Nume);
                    cmd.Parameters.AddWithValue("@Telefon", f.Telefon);
                    cmd.Parameters.AddWithValue("@Email", f.Email);
                    cmd.Parameters.AddWithValue("@Adresa", f.Adresa);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void UpdateFurnizor(Furnizor f)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Furnizori SET Nume=@Nume, Telefon=@Telefon, Email=@Email, Adresa=@Adresa WHERE Id=@Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", f.Id);
                    cmd.Parameters.AddWithValue("@Nume", f.Nume);
                    cmd.Parameters.AddWithValue("@Telefon", f.Telefon);
                    cmd.Parameters.AddWithValue("@Email", f.Email);
                    cmd.Parameters.AddWithValue("@Adresa", f.Adresa);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void DeleteFurnizor(Guid id)
        {
            using (SqlConnection conn = new SqlConnection(CONNECTION_STRING))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Furnizori WHERE Id=@Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}