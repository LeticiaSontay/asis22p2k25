using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaVista_Menu
{
    public partial class Formulario : Form
    {
        public Formulario()
        {
            InitializeComponent();
            Capa_Controlador_Navegador.Cls_ConfiguracionDataGridView config = new Capa_Controlador_Navegador.Cls_ConfiguracionDataGridView
            {
                Ancho = 1100,
                Alto = 200,
                ColorFondo = Color.White,
                TipoScrollBars = ScrollBars.Both,
                Nombre = "dgv_peliculas",
                PosY = 350
            };
            string[] columnas = {
                        "peliculas",
                        "idPeliculas",
                        "Nombre",
                        "Clasificacion",
                        "Genero",
                        "Subtitulado",
                        "Idioma",
                        "Precio"
                    };
            navegador1.configurarDataGridView(config);
            navegador1.SNombreTabla = columnas[0];
            navegador1.SAlias = columnas;
            navegador1.mostrarDatos();
        }
    }
}
