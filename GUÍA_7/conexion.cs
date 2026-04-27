using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace GUÍA_7
{
     class conexion
    {
        //Parámetros para la cadena de conexión
        public string servidor, usuario, clave, bd;
        public string cadena;
        //Función que tendrá la cadena de conexión

     public void conec()
        {
            servidor =@"DESKTOP-AMT4TK3\SQLEXPRESS";
            bd = "BD_2788218";
            usuario="sa";
            clave="123456";
            cadena="server="+servidor+";uid="+usuario+";pwd="+clave+";database="+bd;
        }

    }
}
