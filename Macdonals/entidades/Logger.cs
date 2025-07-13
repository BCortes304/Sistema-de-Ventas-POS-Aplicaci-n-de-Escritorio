using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO; //Using agregado
namespace Macdonals.entidades
{
    internal class Logger
    {
        private static string rutaLog = @"C:\Reportes\log_errores.txt";

        public static void RegistrarError(string mensajeError)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(rutaLog, true))
                {
                    sw.WriteLine($"{DateTime.Now}: {mensajeError}");
                    sw.WriteLine("------------------------------------------------------");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al escribir en el log: " + ex.Message);
            }
        }
    }
}
