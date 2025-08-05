using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto4DV.Consulta
{
    public class Consulta
    {
        private static string conexion = $"Data Source={Application.StartupPath}\\..\\..\\DB\\Productos.db;";

        public static SQLiteConnection AbrirConexion()
        {
            var conn = new SQLiteConnection(conexion);
            conn.Open();
            return conn;
        }
    }
}
