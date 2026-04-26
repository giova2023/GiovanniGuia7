using System;
using System.Data.SqlClient;

namespace Guia7Giova
{
    class conexion
    {
        public string servidor, db;
        public string cadena;

        public void conec()
        {
            servidor = "(localdb)\\MSSQLLocalDB";
            db = "BD_Sucarnet";

            cadena = "Server=" + servidor +
                     ";Database=" + db +
                     ";Integrated Security=True;";
        }
    }
}