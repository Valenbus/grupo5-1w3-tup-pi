using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRUPO_5_TUP_PI
{
    public class Clientes
    {
		private int id_cliente;

		public int IdCliente
		{
			get { return id_cliente; }
			set { id_cliente = value; }
		}

		private DateTime alta;

		public DateTime Alta
		{
			get { return alta; }
			set { alta = value; }
		}
		private DateTime? baja;

		public DateTime? Baja
		{
			get { return baja; }
			set { baja = value; }
		}
		private string nombre;

		public string Nombre
		{
			get { return nombre; }
			set { nombre = value; }
		}
		private string apellido;

		public string Apellido
		{
			get { return apellido; }
			set { apellido = value; }
		}
		private int numeroDoc;

		public int NumeroDoc
		{
			get { return numeroDoc; }
			set { numeroDoc = value; }
		}

		private int tipoDoc;

		public int TipoDoc
		{
			get { return tipoDoc; }
			set { tipoDoc = value; }
		}

	}
}
