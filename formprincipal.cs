using System.Globalization;

namespace PizzeriaLaToscana;

public partial class FrmPrincipal : Form
{
    private const decimal PrecioPersonal = 250m;
    private const decimal PrecioMediana = 450m;
    private const decimal PrecioFamiliar = 700m;
    private const decimal PrecioQueso = 80m;
    private const decimal PrecioPepperoni = 100m;
    private const decimal PrecioVegetales = 60m;
    private const decimal RecargoDomicilio = 150m;
    private const decimal PorcentajeDescuentoLlevar = 0.05m;

    private static readonly CultureInfo CulturaRD = CultureInfo.GetCultureInfo("es-DO");

    public FrmPrincipal()
    {
        InitializeComponent();


        grpExtras.Enabled = false;
        pnlResumen.Visible = false;


        btnCalcular.Click += btnCalcular_Click;
        btnLimpiar.Click += btnLimpiar_Click;
        btnSalir.Click += btnSalir_Click;

        rbPersonal.CheckedChanged += Tamano_CheckedChanged;
        rbMediana.CheckedChanged += Tamano_CheckedChanged;
        rbFamiliar.CheckedChanged += Tamano_CheckedChanged;
    }

    private void Tamano_CheckedChanged(object? sender, EventArgs e)
    {
        grpExtras.Enabled = rbPersonal.Checked || rbMediana.Checked || rbFamiliar.Checked;
        if (!grpExtras.Enabled)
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
            MessageBox.Show("Por favor, escriba el nombre del cliente.", "Dato requerido",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtNombre.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtTelefono.Text))
        {
            MessageBox.Show("Por favor, escriba el teléfono del cliente.", "Dato requerido",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTelefono.Focus();
            return;
        }

        if (!rbPersonal.Checked && !rbMediana.Checked && !rbFamiliar.Checked)
        {
            MessageBox.Show("Seleccione el tamaño de la pizza.", "Dato requerido",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!rbLlevar.Checked && !rbDomicilio.Checked && !rbLocal.Checked)
        {
            MessageBox.Show("Seleccione el tipo de entrega.", "Dato requerido",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        decimal precioTamano = rbPersonal.Checked ? PrecioPersonal
            : rbMediana.Checked ? PrecioMediana
            : PrecioFamiliar;

        decimal precioExtras = 0m;
        if (chkQueso.Checked) precioExtras += PrecioQueso;
        if (chkPepperoni.Checked) precioExtras += PrecioPepperoni;
        if (chkVegetales.Checked) precioExtras += PrecioVegetales;

        decimal subtotal = (precioTamano + precioExtras) * nudCantidad.Value;
        decimal descuento = rbLlevar.Checked ? subtotal * PorcentajeDescuentoLlevar : 0m;
        decimal recargo = rbDomicilio.Checked ? RecargoDomicilio : 0m;
        decimal total = subtotal - descuento + recargo;

        lblSubtotal.Text = $"Subtotal: {subtotal.ToString("C2", CulturaRD)}";
        lblDescuento.Text = $"Descuento: {descuento.ToString("C2", CulturaRD)}";
        lblRecargo.Text = $"Recargo: {recargo.ToString("C2", CulturaRD)}";
        lblTotal.Text = $"Total: {total.ToString("C2", CulturaRD)}";

        pnlResumen.Visible = true;
    }

    private void btnLimpiar_Click(object? sender, EventArgs e)
    {
        txtNombre.Clear();
        txtTelefono.Clear();
        nudCantidad.Value = 1;

        rbPersonal.Checked = false;
        rbMediana.Checked = false;
        rbFamiliar.Checked = false;

        rbLlevar.Checked = false;
        rbDomicilio.Checked = false;
        rbLocal.Checked = false;

        chkQueso.Checked = false;
        chkPepperoni.Checked = false;
        chkVegetales.Checked = false;

        grpExtras.Enabled = false;
        pnlResumen.Visible = false;
        txtNombre.Focus();
    }

    private void btnSalir_Click(object? sender, EventArgs e)
    {
        DialogResult respuesta = MessageBox.Show(
            "¿Está seguro de que desea salir del programa?",
            "Confirmar salida",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (respuesta == DialogResult.Yes)
            Close();
    }
}
