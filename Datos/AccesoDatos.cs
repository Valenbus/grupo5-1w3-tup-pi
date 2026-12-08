using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace GRUPO_5_TUP_PI
{
    public class AccesoDatos
    {
        string CadenaConexion = Properties.Resources.Conexion;
        private SqlConnection conexion;
        private SqlCommand comando;
        private SqlDataReader lector;
        public AccesoDatos()
        {
            conexion = new SqlConnection(CadenaConexion);
        }
        private void Conectar()
        {
            conexion.Open();
            comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandType = CommandType.Text;
        }
        public void Desconectar()
        {
            conexion.Close();
        }
        public DataTable ConsultarTabla(string nombreTabla)
        {
            DataTable tabla = new DataTable();

            try
            {

                this.Conectar();
                comando.CommandText = "SELECT * FROM " + nombreTabla;
                tabla.Load(comando.ExecuteReader());
                this.Desconectar();
                return tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la bd", ex.Message);
                throw;
            }
        }
        public DataTable ConsultarBD(string consultaSQL)
        {
            DataTable tabla = new DataTable();
            try
            {
                this.Conectar();
                comando.CommandText = consultaSQL;
                tabla.Load(comando.ExecuteReader());
                this.Desconectar();
                return tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la bd", ex.Message);
                throw;
            }
        }
        public int ActualizarBD(string consultaSQL)
        {
            int filasAfectadas = 0;
            try
            {
                this.Conectar();
                comando.CommandText = consultaSQL;
                filasAfectadas = comando.ExecuteNonQuery();
                this.Desconectar();
                return filasAfectadas;
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error en la bd", ex.Message);

                throw;
            }
        }
        public int ActualizarBD(string consultaSQL, List<Parametro> lista)
        {
            int filasAfectadas = 0;
            try
            {
                this.Conectar();
                comando.CommandText = consultaSQL;
                foreach (Parametro p in lista)
                {
                    comando.Parameters.AddWithValue(p.Nombre, p.Valor);
                }
                filasAfectadas = comando.ExecuteNonQuery();
                this.Desconectar();
                return filasAfectadas;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la bd", ex.Message);

                throw;
            }
        }



        public int BorrarCliente(int idCliente)
        {
            int filasAfectadas = 0;
            SqlConnection cons = new SqlConnection(CadenaConexion);

            try
            {
                cons.Open();
                string consultaSQL = @" 
                                      delete from clientes where id_Cliente = @IdCliente ";
                SqlCommand cmd = new SqlCommand(consultaSQL, cons);
                cmd.Parameters.AddWithValue("@IdCliente", idCliente);
                filasAfectadas = cmd.ExecuteNonQuery();
                cons.Close();
                return filasAfectadas;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la BD", ex.Message);
                throw;
            }
        }

        public int InsertCliente(Clientes clientes)
        {
            int filasAfectadas = 0;

            SqlConnection cnn = new SqlConnection(CadenaConexion);
            try
            {
                cnn.Open();
                string consultaSQL = @" INSERT INTO Clientes (nombre, apellido, alta, nro_doc_cliente, tipo_doc) 
                                         Values (@Nombre, @Apellido, @Alta, @Documento, @TipoDoc) ";

                SqlCommand cmd = new SqlCommand(consultaSQL, cnn);

                cmd.Parameters.AddWithValue("@Nombre", clientes.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", clientes.Apellido);
                cmd.Parameters.AddWithValue("@Alta", clientes.Alta);
                cmd.Parameters.AddWithValue("@Documento", clientes.NumeroDoc);
                cmd.Parameters.AddWithValue("@TipoDoc", clientes.TipoDoc);
                filasAfectadas = cmd.ExecuteNonQuery();
                return filasAfectadas;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la DB" + ex.Message);
                throw;
            }
        }


        public DataTable TraerCliente(string filtro)
        {
            SqlConnection conexion = new SqlConnection(CadenaConexion);
            try
            {
                conexion.Open();
                string consultaSQL = @" SELECT c.id_cliente, c.alta, c.baja, c.nombre,
                c.apellido, c.nro_doc_cliente, t.Descripción
                from clientes c, Tipos_Documentos t
                where c.tipo_doc =t.id_tipo_doc ";
                if (!string.IsNullOrEmpty(filtro))
                {
                    consultaSQL += " AND Apellido like '%" + filtro + "%' ";
                }
                SqlCommand cmd = new SqlCommand(consultaSQL, conexion);
                SqlDataReader reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                conexion.Close();
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la bd" + ex.Message);
                throw;
            }
        }

        public int EditarCliente(Clientes cliente)
        {
            int filasAfectadas = 0;
            SqlConnection con = new SqlConnection(CadenaConexion);
            try
            {
                con.Open();
                string consultaSQL = @" update clientes 
                                    set alta = @Alta, baja = @Baja, nombre = @Nombre, apellido = @Apellido,
                                    nro_doc_cliente = @Documento, tipo_doc = @TipoDoc
                                      where id_cliente = @IdCliente";

                SqlCommand cmd = new SqlCommand(consultaSQL, con);
                cmd.Parameters.AddWithValue("@Alta", cliente.Alta);
                cmd.Parameters.AddWithValue("@baja", cliente.Baja.HasValue ? (object)cliente.Baja.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", cliente.Apellido);
                cmd.Parameters.AddWithValue("@Documento", cliente.NumeroDoc);
                cmd.Parameters.AddWithValue("@TipoDoc", cliente.TipoDoc);
                cmd.Parameters.AddWithValue("@IdCliente", cliente.IdCliente);



                filasAfectadas = cmd.ExecuteNonQuery();
                con.Close();
                return filasAfectadas;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la DB ", ex.Message);
                throw;
            }

        }

        public DataTable CargarGrillaGeneral(string sql)
        {
            Conectar();
            DataTable table = new DataTable();
            comando.CommandText = sql;
            table.Load(comando.ExecuteReader());
            Desconectar();
            return table;
        }
    }
}
