using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace CRUD1_nico6932077
{
    class conexion
    {
        //Parámetros para la cadena conexión
        public string servidor, usuario, clave, db;
        public string cadena;
        // función que tendrá la cadena de conexión
        public void conec()
        {
            servidor = "KIKITA\\SQLEXPRESS";
            db = "BD_6932077";
            usuario = "sa";
            clave = "123456";
            cadena = "server=" + servidor + ";uid=" + usuario + ";pwd=" + clave + ";database=" + db;
        }
    }
}
