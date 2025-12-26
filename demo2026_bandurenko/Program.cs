using System;
using Npgsql;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text;
using System.Threading.Tasks;

namespace demo2026_bandurenko
{
    public class Program
    {
        private string connectionString = "Host=localhost;Port=5060;Database=shoes;Username=postgres;Password=6155";


        public bool ValidateUser(string name_client, string password)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT, name_client, password FROM public.user_import";
                using (var command = new NpgsqlCommand(connectionString))
                {
                    command.Parameters.AddWithValue("name_client", name_client);
                    command.Parameters.AddWithValue("password", password);
                    int userCount = Convert.ToInt32(command.ExecuteScalar());
                    return userCount > 0;

                }
            }
        }

        public List<Tovar> GetTovarfromProgram()
        {
            var tovar = new List<Tovar>();
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT articule, name_tovar, cost, postavshik, producer, category, sale, kol_vo_na_sklade, opisanie_tovara, photo FROM public.tovar JOIN name_tovar ON name_tovar_id = name_tovar_fk JOIN postavshik ON postavsik_id = postavshik_fk JOIN producer ON producer_id = producer_fk JOIN category ON category_id = category_fk";

                using (var cmd =  new NpgsqlCommand(query, connection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var tovar = new Tovar
                            {
                                articule = reader.GetInt32(reader.GetOrdinal("articule")),
                                name_tovar = reader.GetInt32(reader.GetOrdinal("name_tovar")),
                                cost = reader.GetInt32(reader.GetOrdinal("cost")),
                                producer = reader.GetInt32(reader.GetOrdinal("producer")),
                                category = reader.GetInt32(reader.GetOrdinal("category")),
                                sale = reader.GetInt32(reader.GetOrdinal("sale")),
                                kol_vo_na_sklade = reader.GetInt32(reader.GetOrdinal("kol_vo_na_sklade")),
                                opisanie_tovara = reader.GetInt32(reader.GetOrdinal("opisanie_tovara")),
                                photo = reader.GetInt32(reader.GetOrdinal("photo")),

                            };
                        }
                    }
                }
            }
        }

    }
}
