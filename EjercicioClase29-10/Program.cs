using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EjercicioClase29_10
{
    public class Program
    {

        //Clase de transacción con sus atributos
        public class Transaccion
        {
            public int identificador {  get; set; }
            public string fechaTransaccion { get; set; }
        }

        //EvengArgs personalizado para un evento de transición
        public class TransaccionEventArgs : EventArgs
        {
            public Transaccion transaccion { get; set; }
        }
        //Ejercicio1
        public class Email
        {
            public void GestorEmail(object aEnviar, TransaccionEventArgs transaccion)
            {
                Console.WriteLine("La transacción " + transaccion.transaccion.identificador + " ha sido procesado correctamente");
            }
        }
        //Ejercicio2

        public class Factura
        {
            public void GestorFactura(object aFacturar, TransaccionEventArgs transaccion)
            {
                Console.WriteLine("la factura corerspondiente a la transacción " + transaccion.transaccion.identificador + " ha sido procesada correctamente, con fecha " + transaccion.transaccion.fechaTransaccion);

            }
        }

        //Clase para la gestion de pagos(Pasarela)
        public class PasarelaDePago
        {
            //Evento de fin de transaccion
            public event EventHandler<TransaccionEventArgs> TransaccionFinalizada;

            //Método que dispara el evento de fin de trasacción
            protected virtual void EnTransaccionFinalizada(Transaccion transaccion_)
            {
                //Disparo del evento de fin de transacción, mediante una llamada al mismo, solo si es distinto de null
                if (TransaccionFinalizada != null)
                {
                    TransaccionFinalizada(this, new TransaccionEventArgs() { transaccion = transaccion_ });
                }
            }

            //Método que procesa el pago mediante una transaccion
            public void Pago(Transaccion transaccion_)
            {
                //procesando transacción de pago
                Thread.Sleep(2000);

                //Pago aprobado y fin de transacción
                EnTransaccionFinalizada(transaccion_);
            }

          

        }
        static void Main(string[] args)
        {
            //Crear la pasarela de pago (emisor del evento)
            PasarelaDePago pasarela = new PasarelaDePago();

            //Crear el gestor de email (receptor del evento)
            Email gestorEmail = new Email();

            //Crear el gestor de facturas (receptor del evento)
            Factura gestorFactura = new Factura();

            //Suscribir el método del gestor al evento de la pasarela
            pasarela.TransaccionFinalizada += gestorEmail.GestorEmail;
            pasarela.TransaccionFinalizada += gestorFactura.GestorFactura;

            //Crear una transacción
            Transaccion transaccion1 = new Transaccion
            {
                identificador = 12345,
                fechaTransaccion = DateTime.Now.ToString()
            };

            //Procesar el pago (esto dispara el evento)
            pasarela.Pago(transaccion1);
        }

    }
}
