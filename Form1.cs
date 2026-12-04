using System;
using System.Globalization;
using System.Windows.Forms;

namespace PizzeriaLaToscana
{
    public partial class Form1 : Form
    {
        private readonly CultureInfo _culturaRD = new CultureInfo("es-DO");

        public Form1()
        {
            InitializeComponent();
            ConfigurarEstadoInicial();
            SuscribirEventos();
        }

        private void ConfigurarEstadoInicial()
        {
            txtNombre.Clear();
            txtTelefono.Clear();

            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 20;
            nudCantidad.Value = 1;

            rbPersonal.Checked = false;
            rbMediana.Checked = false;
            rbFamiliar.Checked = false;

            chkQueso.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;
            grpExtras.Enabled = false;

            rbLlevar.Checked = false;
            rbDomicilio.Checked = false;
            rbLocal.Checked = false;

            lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";
            pnlResumen.Visible = false;
        }

        private void SuscribirEventos()
        {
            rbPersonal.CheckedChanged += Tamano_CheckedChanged;
            rbMediana.CheckedChanged += Tamano_CheckedChanged;
            rbFamiliar.CheckedChanged += Tamano_CheckedChanged;

            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        private void Tamano_CheckedChanged(object? sender, EventArgs e)
        {
            bool tamanoSeleccionado = rbPersonal.Checked || rbMediana.Checked || rbFamiliar.Checked;
            grpExtras.Enabled = tamanoSeleccionado;

            if (!tamanoSeleccionado)
            {
                chkQueso.Checked = false;
                chkPepperoni.Checked = false;
                chkVegetales.Checked = false;
            }
        }

        private void btnCalcular_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor, ingrese el nombre completo del cliente.",
                    "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Por favor, ingrese el teléfono del cliente.",
                    "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
            }

            decimal precioTamano;
            if (rbPersonal.Checked)
                precioTamano = 250m;
            else if (rbMediana.Checked)
                precioTamano = 450m;
            else if (rbFamiliar.Checked)
                precioTamano = 700m;
            else
            {
                MessageBox.Show("Debe seleccionar un tamaño de pizza.",
                    "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rbLlevar.Checked && !rbDomicilio.Checked && !rbLocal.Checked)
            {
                MessageBox.Show("Debe seleccionar un tipo de entrega.",
                    "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal costoExtras = 0m;
            if (chkQueso.Checked) costoExtras += 80m;
            if (chkPepperoni.Checked) costoExtras += 100m;
            if (chkVegetales.Checked) costoExtras += 60m;

            int cantidad = (int)nudCantidad.Value;
            decimal subtotal = (precioTamano + costoExtras) * cantidad;

            decimal descuento = rbLlevar.Checked ? subtotal * 0.05m : 0m;
            decimal recargo = rbDomicilio.Checked ? 150m : 0m;
            decimal total = subtotal - descuento + recargo;

            lblSubtotal.Text = FormatearMoneda(subtotal);
            lblDescuento.Text = FormatearMoneda(descuento);
            lblRecargo.Text = FormatearMoneda(recargo);
            lblTotal.Text = FormatearMoneda(total);

            pnlResumen.Visible = true;
        }

        private string FormatearMoneda(decimal valor)
        {
            return "RD$ " + valor.ToString("#,##0.00", _culturaRD);
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            ConfigurarEstadoInicial();
            txtNombre.Focus();
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            DialogResult confirmar = MessageBox.Show(
                "¿Desea salir del sistema de pedidos?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
