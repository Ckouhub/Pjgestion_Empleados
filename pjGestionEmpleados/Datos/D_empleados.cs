using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace pjGestionEmpleados.Datos
{
    public class D_empleados
    {
        public D_empleados()
        {
            public DataTable Listar_Empleados(string cBusqueda) {
            SqlDatareader resultado;
            SqlConnection SqlCon = new SqlConnection();

            try
            {
                SqlCon = Conexion.crearInstancia().CrearConexion();
            }
            catch (Exception)
            {

                throw;
            }

}
        }
    }
}
