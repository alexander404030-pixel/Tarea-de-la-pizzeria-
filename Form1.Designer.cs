using System.Drawing;
using System.Windows.Forms;

namespace PizzeriaLaToscana
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;

        private GroupBox grpCliente;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;

        private GroupBox grpTamano;
        private RadioButton rbPersonal;
        private RadioButton rbMediana;
        private RadioButton rbFamiliar;

        private GroupBox grpExtras;
        private CheckBox chkQueso;
        private CheckBox chkPepperoni;
        private CheckBox chkVegetales;

        private GroupBox grpEntrega;
        private RadioButton rbLlevar;
        private RadioButton rbDomicilio;
        private RadioButton rbLocal;

        private Panel pnlResumen;
        private Label lblTituloSubtotal;
        private Label lblTituloDescuento;
        private Label lblTituloRecargo;
        private Label lblTituloTotal;
        private Label lblSubtotal;
        private Label lblDescuento;
        private Label lblRecargo;
        private Label lblTotal;

        private Panel pnlBotones;
        private Button btnCalcular;
        private Button btnLimpiar;
        private Button btnSalir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlEncabezado = new Panel();
            this.lblTitulo = new Label();
            this.lblSubtitulo = new Label();

            this.grpCliente = new GroupBox();
            this.lblNombre = new Label();
            this.txtNombre = new TextBox();
            this.lblTelefono = new Label();
            this.txtTelefono = new TextBox();
            this.lblCantidad = new Label();
            this.nudCantidad = new NumericUpDown();

            this.grpTamano = new GroupBox();
            this.rbPersonal = new RadioButton();
            this.rbMediana = new RadioButton();
            this.rbFamiliar = new RadioButton();

            this.grpExtras = new GroupBox();
            this.chkQueso = new CheckBox();
            this.chkPepperoni = new CheckBox();
            this.chkVegetales = new CheckBox();

            this.grpEntrega = new GroupBox();
            this.rbLlevar = new RadioButton();
            this.rbDomicilio = new RadioButton();
            this.rbLocal = new RadioButton();

            this.pnlResumen = new Panel();
            this.lblTituloSubtotal = new Label();
            this.lblTituloDescuento = new Label();
            this.lblTituloRecargo = new Label();
            this.lblTituloTotal = new Label();
            this.lblSubtotal = new Label();
            this.lblDescuento = new Label();
            this.lblRecargo = new Label();
            this.lblTotal = new Label();

            this.pnlBotones = new Panel();
            this.btnCalcular = new Button();
            this.btnLimpiar = new Button();
            this.btnSalir = new Button();

            this.pnlEncabezado.SuspendLayout();
            this.grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            this.grpTamano.SuspendLayout();
            this.grpExtras.SuspendLayout();
            this.grpEntrega.SuspendLayout();
            this.pnlResumen.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.SuspendLayout();

            // pnlEncabezado
            this.pnlEncabezado.BackColor = Color.FromArgb(178, 34, 34);
            this.pnlEncabezado.Dock = DockStyle.Top;
            this.pnlEncabezado.Location = new Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new Size(644, 72);
            this.pnlEncabezado.TabIndex = 0;
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);

            // lblTitulo
            this.lblTitulo.AutoSize = false;
            this.lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.White;
            this.lblTitulo.Location = new Point(0, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new Size(644, 30);
            this.lblTitulo.Text = "PIZZERÍA LA TOSCANA";
            this.lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            // lblSubtitulo
            this.lblSubtitulo.AutoSize = false;
            this.lblSubtitulo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblSubtitulo.ForeColor = Color.FromArgb(245, 222, 222);
            this.lblSubtitulo.Location = new Point(0, 42);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new Size(644, 20);
            this.lblSubtitulo.Text = "Registro de pedidos";
            this.lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;

            // grpCliente
            this.grpCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpCliente.ForeColor = Color.FromArgb(64, 64, 64);
            this.grpCliente.Location = new Point(16, 84);
            this.grpCliente.Name = "grpCliente";
            this.grpCliente.Size = new Size(612, 96);
            this.grpCliente.TabIndex = 1;
            this.grpCliente.TabStop = false;
            this.grpCliente.Text = "Datos del pedido";
            this.grpCliente.Controls.Add(this.lblNombre);
            this.grpCliente.Controls.Add(this.txtNombre);
            this.grpCliente.Controls.Add(this.lblTelefono);
            this.grpCliente.Controls.Add(this.txtTelefono);
            this.grpCliente.Controls.Add(this.lblCantidad);
            this.grpCliente.Controls.Add(this.nudCantidad);

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblNombre.Location = new Point(14, 28);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new Size(106, 15);
            this.lblNombre.Text = "Nombre completo:";

            // txtNombre
            this.txtNombre.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.txtNombre.Location = new Point(132, 25);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new Size(462, 24);
            this.txtNombre.TabIndex = 0;

            // lblTelefono
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblTelefono.Location = new Point(14, 62);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new Size(56, 15);
            this.lblTelefono.Text = "Teléfono:";

            // txtTelefono
            this.txtTelefono.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.txtTelefono.Location = new Point(132, 59);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new Size(210, 24);
            this.txtTelefono.TabIndex = 1;

            // lblCantidad
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblCantidad.Location = new Point(386, 62);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new Size(58, 15);
            this.lblCantidad.Text = "Cantidad:";

            // nudCantidad
            this.nudCantidad.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.nudCantidad.Location = new Point(458, 59);
            this.nudCantidad.Maximum = 20;
            this.nudCantidad.Minimum = 1;
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new Size(136, 24);
            this.nudCantidad.TabIndex = 2;
            this.nudCantidad.Value = 1;

            // grpTamano
            this.grpTamano.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpTamano.ForeColor = Color.FromArgb(64, 64, 64);
            this.grpTamano.Location = new Point(16, 192);
            this.grpTamano.Name = "grpTamano";
            this.grpTamano.Size = new Size(194, 128);
            this.grpTamano.TabIndex = 2;
            this.grpTamano.TabStop = false;
            this.grpTamano.Text = "Tamaño";
            this.grpTamano.Controls.Add(this.rbPersonal);
            this.grpTamano.Controls.Add(this.rbMediana);
            this.grpTamano.Controls.Add(this.rbFamiliar);

            // rbPersonal
            this.rbPersonal.AutoSize = true;
            this.rbPersonal.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.rbPersonal.Location = new Point(16, 30);
            this.rbPersonal.Name = "rbPersonal";
            this.rbPersonal.Size = new Size(136, 19);
            this.rbPersonal.TabIndex = 0;
            this.rbPersonal.Text = "Personal (RD$ 250)";
            this.rbPersonal.UseVisualStyleBackColor = true;

            // rbMediana
            this.rbMediana.AutoSize = true;
            this.rbMediana.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.rbMediana.Location = new Point(16, 60);
            this.rbMediana.Name = "rbMediana";
            this.rbMediana.Size = new Size(137, 19);
            this.rbMediana.TabIndex = 1;
            this.rbMediana.Text = "Mediana (RD$ 450)";
            this.rbMediana.UseVisualStyleBackColor = true;

            // rbFamiliar
            this.rbFamiliar.AutoSize = true;
            this.rbFamiliar.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.rbFamiliar.Location = new Point(16, 90);
            this.rbFamiliar.Name = "rbFamiliar";
            this.rbFamiliar.Size = new Size(134, 19);
            this.rbFamiliar.TabIndex = 2;
            this.rbFamiliar.Text = "Familiar (RD$ 700)";
            this.rbFamiliar.UseVisualStyleBackColor = true;

            // grpExtras
            this.grpExtras.Enabled = false;
            this.grpExtras.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpExtras.ForeColor = Color.FromArgb(64, 64, 64);
            this.grpExtras.Location = new Point(225, 192);
            this.grpExtras.Name = "grpExtras";
            this.grpExtras.Size = new Size(194, 128);
            this.grpExtras.TabIndex = 3;
            this.grpExtras.TabStop = false;
            this.grpExtras.Text = "Extras";
            this.grpExtras.Controls.Add(this.chkQueso);
            this.grpExtras.Controls.Add(this.chkPepperoni);
            this.grpExtras.Controls.Add(this.chkVegetales);

            // chkQueso
            this.chkQueso.AutoSize = true;
            this.chkQueso.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.chkQueso.Location = new Point(16, 30);
            this.chkQueso.Name = "chkQueso";
            this.chkQueso.Size = new Size(146, 19);
            this.chkQueso.TabIndex = 0;
            this.chkQueso.Text = "Queso extra (RD$ 80)";
            this.chkQueso.UseVisualStyleBackColor = true;

            // chkPepperoni
            this.chkPepperoni.AutoSize = true;
            this.chkPepperoni.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.chkPepperoni.Location = new Point(16, 60);
            this.chkPepperoni.Name = "chkPepperoni";
            this.chkPepperoni.Size = new Size(144, 19);
            this.chkPepperoni.TabIndex = 1;
            this.chkPepperoni.Text = "Pepperoni (RD$ 100)";
            this.chkPepperoni.UseVisualStyleBackColor = true;

            // chkVegetales
            this.chkVegetales.AutoSize = true;
            this.chkVegetales.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.chkVegetales.Location = new Point(16, 90);
            this.chkVegetales.Name = "chkVegetales";
            this.chkVegetales.Size = new Size(136, 19);
            this.chkVegetales.TabIndex = 2;
            this.chkVegetales.Text = "Vegetales (RD$ 60)";
            this.chkVegetales.UseVisualStyleBackColor = true;

            // grpEntrega
            this.grpEntrega.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.grpEntrega.ForeColor = Color.FromArgb(64, 64, 64);
            this.grpEntrega.Location = new Point(434, 192);
            this.grpEntrega.Name = "grpEntrega";
            this.grpEntrega.Size = new Size(194, 128);
            this.grpEntrega.TabIndex = 4;
            this.grpEntrega.TabStop = false;
            this.grpEntrega.Text = "Entrega";
            this.grpEntrega.Controls.Add(this.rbLlevar);
            this.grpEntrega.Controls.Add(this.rbDomicilio);
            this.grpEntrega.Controls.Add(this.rbLocal);

            // rbLlevar
            this.rbLlevar.AutoSize = true;
            this.rbLlevar.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.rbLlevar.Location = new Point(16, 30);
            this.rbLlevar.Name = "rbLlevar";
            this.rbLlevar.Size = new Size(144, 19);
            this.rbLlevar.TabIndex = 0;
            this.rbLlevar.Text = "Para llevar (-5% desc.)";
            this.rbLlevar.UseVisualStyleBackColor = true;

            // rbDomicilio
            this.rbDomicilio.AutoSize = true;
            this.rbDomicilio.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.rbDomicilio.Location = new Point(16, 60);
            this.rbDomicilio.Name = "rbDomicilio";
            this.rbDomicilio.Size = new Size(155, 19);
            this.rbDomicilio.TabIndex = 1;
            this.rbDomicilio.Text = "A domicilio (+RD$ 150)";
            this.rbDomicilio.UseVisualStyleBackColor = true;

            // rbLocal
            this.rbLocal.AutoSize = true;
            this.rbLocal.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.rbLocal.Location = new Point(16, 90);
            this.rbLocal.Name = "rbLocal";
            this.rbLocal.Size = new Size(84, 19);
            this.rbLocal.TabIndex = 2;
            this.rbLocal.Text = "En el local";
            this.rbLocal.UseVisualStyleBackColor = true;

            // pnlResumen
            this.pnlResumen.BackColor = Color.FromArgb(255, 248, 238);
            this.pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            this.pnlResumen.Location = new Point(16, 334);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new Size(612, 114);
            this.pnlResumen.TabIndex = 5;
            this.pnlResumen.Visible = false;
            this.pnlResumen.Controls.Add(this.lblTituloSubtotal);
            this.pnlResumen.Controls.Add(this.lblTituloDescuento);
            this.pnlResumen.Controls.Add(this.lblTituloRecargo);
            this.pnlResumen.Controls.Add(this.lblTituloTotal);
            this.pnlResumen.Controls.Add(this.lblSubtotal);
            this.pnlResumen.Controls.Add(this.lblDescuento);
            this.pnlResumen.Controls.Add(this.lblRecargo);
            this.pnlResumen.Controls.Add(this.lblTotal);

            // lblTituloSubtotal
            this.lblTituloSubtotal.AutoSize = true;
            this.lblTituloSubtotal.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblTituloSubtotal.Location = new Point(16, 12);
            this.lblTituloSubtotal.Name = "lblTituloSubtotal";
            this.lblTituloSubtotal.Text = "Subtotal:";

            // lblSubtotal
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblSubtotal.Location = new Point(140, 12);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Text = "RD$ 0.00";

            // lblTituloDescuento
            this.lblTituloDescuento.AutoSize = true;
            this.lblTituloDescuento.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblTituloDescuento.Location = new Point(16, 34);
            this.lblTituloDescuento.Name = "lblTituloDescuento";
            this.lblTituloDescuento.Text = "Descuento:";

            // lblDescuento
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblDescuento.Location = new Point(140, 34);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Text = "RD$ 0.00";

            // lblTituloRecargo
            this.lblTituloRecargo.AutoSize = true;
            this.lblTituloRecargo.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblTituloRecargo.Location = new Point(16, 56);
            this.lblTituloRecargo.Name = "lblTituloRecargo";
            this.lblTituloRecargo.Text = "Recargo:";

            // lblRecargo
            this.lblRecargo.AutoSize = true;
            this.lblRecargo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblRecargo.Location = new Point(140, 56);
            this.lblRecargo.Name = "lblRecargo";
            this.lblRecargo.Text = "RD$ 0.00";

            // lblTituloTotal
            this.lblTituloTotal.AutoSize = true;
            this.lblTituloTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTituloTotal.ForeColor = Color.FromArgb(178, 34, 34);
            this.lblTituloTotal.Location = new Point(16, 82);
            this.lblTituloTotal.Name = "lblTituloTotal";
            this.lblTituloTotal.Text = "TOTAL A PAGAR:";

            // lblTotal
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTotal.ForeColor = Color.FromArgb(178, 34, 34);
            this.lblTotal.Location = new Point(155, 82);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "RD$ 0.00";

            // pnlBotones
            this.pnlBotones.BackColor = Color.FromArgb(240, 240, 240);
            this.pnlBotones.BorderStyle = BorderStyle.FixedSingle;
            this.pnlBotones.Location = new Point(16, 462);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new Size(612, 54);
            this.pnlBotones.TabIndex = 6;
            this.pnlBotones.Controls.Add(this.btnCalcular);
            this.pnlBotones.Controls.Add(this.btnLimpiar);
            this.pnlBotones.Controls.Add(this.btnSalir);

            // btnCalcular
            this.btnCalcular.BackColor = Color.FromArgb(178, 34, 34);
            this.btnCalcular.FlatStyle = FlatStyle.Flat;
            this.btnCalcular.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnCalcular.ForeColor = Color.White;
            this.btnCalcular.Location = new Point(44, 11);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new Size(150, 32);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = false;

            // btnLimpiar
            this.btnLimpiar.BackColor = Color.White;
            this.btnLimpiar.FlatStyle = FlatStyle.Flat;
            this.btnLimpiar.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.btnLimpiar.Location = new Point(231, 11);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new Size(150, 32);
            this.btnLimpiar.TabIndex = 1;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;

            // btnSalir
            this.btnSalir.BackColor = Color.White;
            this.btnSalir.FlatStyle = FlatStyle.Flat;
            this.btnSalir.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.btnSalir.Location = new Point(418, 11);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new Size(150, 32);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;

            // Form1
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(644, 532);
            this.Controls.Add(this.pnlEncabezado);
            this.Controls.Add(this.grpCliente);
            this.Controls.Add(this.grpTamano);
            this.Controls.Add(this.grpExtras);
            this.Controls.Add(this.grpEntrega);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.pnlBotones);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "La Toscana - Pedidos";

            this.pnlEncabezado.ResumeLayout(false);
            this.grpCliente.ResumeLayout(false);
            this.grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            this.grpTamano.ResumeLayout(false);
            this.grpTamano.PerformLayout();
            this.grpExtras.ResumeLayout(false);
            this.grpExtras.PerformLayout();
            this.grpEntrega.ResumeLayout(false);
            this.grpEntrega.PerformLayout();
            this.pnlResumen.ResumeLayout(false);
            this.pnlResumen.PerformLayout();
            this.pnlBotones.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
