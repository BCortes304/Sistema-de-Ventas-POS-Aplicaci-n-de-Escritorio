using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Macdonals.entidades
{
    internal class Usuario
    {
        //Usuario
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string usuario1 { get; set; }
        public string Contrasena { get; set; }
        public string Documento { get; set; }
        public string permisos_usuarios_id { get; set; }
        public string NombreCompleto
        {
            get { return Nombre + " " + Apellido + ": "+Documento; }
        }

        public override string ToString()
        {
            return NombreCompleto; 
        }

        //proveedor
        public int IdProveedor { get; set; }
        public string NombreProveedor {get; set; }
        public string TelefonoProveedor { get; set; }
        public string CorreoProveedor { get; set; }
        public string DireccionProveedor { get; set; }

        //Agregar producto
        public int  IdProducto { get; set; }
        public string NombreProducto { get;set; }
        public decimal PrecioProducto { get; set; }
        public int CantidadProducto {  get; set; }
       
        //Agregar Cliente
        public string NombreCliente { get; set; }
        public int CedulaCliente { get; set; }
        public string CorreoCliente { get; set; }
        public string CelularCliente { get; set; }

        //Agregar Ticket        
        public double descuentoTicket { get; set; }
        public double recargoTicket { get; set; }
        public double TotalTicket { get; set; }
        public string MediodePagoTicket { get; set; }

        //Agregar Ticket detalle
        public int IdTicketllaveForanea { get; set; }
        public string ProductoTicketDetalle { get; set; }
        public int CantidadProductoTicketDetalle { get; set; }
        public decimal PrecioProductoTicketDetalle { get; set; }
        public decimal TotalTicketDetalle { get; set; }
        public int cliente_id { get; set; }

        //Contabilidad

        public int IdTicket { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Descuento { get; set; }
        public decimal Recargo { get; set; }
        public decimal Total { get; set; }
        public string MedioDePago { get; set; }


        //Fecha inicial , Fecha final
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFinal { get; set; }

        //Consultar ticket en especifico
        public int Ticketid { get; set; }

        //Traer usuarios
        public int IdCliente { get; set; }
        public string NombreClientet { get; set; }
        public string Celulart { get; set; }
        public string CorreoClientet { get; set; }
        public DateTime FechaClientet { get; set; }



    }

}
