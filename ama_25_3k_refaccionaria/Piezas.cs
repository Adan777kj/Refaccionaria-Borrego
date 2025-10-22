using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ama_25_3k_refaccionaria
{
    internal class Piezas
    {

        // Propiedades 
        public string Nombre { get; set; }
        public string Marca { get; set; }
        public string Descripcion { get; set; }
        public decimal Costo { get; set; }
        public decimal Precio { get; set; }
        public int Existencia { get; set; }
        public DateTime FechaAdquisicion { get; set; }
        public string Imagen { get; set; }

    }
}
