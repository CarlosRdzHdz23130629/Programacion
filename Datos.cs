using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace Octubre
{
    internal class Datos
    {
        private string connectionString = "Host=localhost; Username=admin; Password=carlos; Database=Octubre";

            private NpgsqlConnection GetConnection()
        {
            try
            {
                NpgsqlConnection connection =
                    new NpgsqlConnection(connectionString);
                connection.Open();
                return connection;
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error al conectar a la base de datos: " + ex.Message);
                return null;
            }
        }
        public bool TestConnection
        {
            get
            {
                try
                {
                    using (var connection = GetConnection())
                    {
                        if (connection != null && connection.State == System.Data.ConnectionState.Open)
                        {
                            Console.WriteLine("Conexion exitosa a la base de datos.")
                                return true;
                        }

                    }
                }
                catch (Exception ex)
                {
                }

            }
        }
    }
