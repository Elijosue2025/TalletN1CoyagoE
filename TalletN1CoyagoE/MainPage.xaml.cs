using System.Text.RegularExpressions;

namespace TalletN1CoyagoE;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    #region Métodos de Validación

    private bool ValidarSoloNumeros(string valor)
    {
        if (string.IsNullOrEmpty(valor)) return false;
        return Regex.IsMatch(valor, @"^\d+$");
    }

    private bool ValidarSoloLetras(string valor)
    {
        if (string.IsNullOrEmpty(valor)) return false;
        return Regex.IsMatch(valor, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$");
    }

    private bool ValidarEmail(string email)
    {
        if (string.IsNullOrEmpty(email)) return false;
        return Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$");
    }

    #endregion

    #region Eventos de Validación en Tiempo Real

    private void OnNumeroIdTextChanged(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrEmpty(e.NewTextValue))
        {
            lblErrorNumeroId.IsVisible = false;
            entryNumeroId.BackgroundColor = Colors.White;
            return;
        }

        if (!ValidarSoloNumeros(e.NewTextValue))
        {
            lblErrorNumeroId.IsVisible = true;
            entryNumeroId.BackgroundColor = Color.FromArgb("#FFEBEE");
        }
        else
        {
            lblErrorNumeroId.IsVisible = false;
            entryNumeroId.BackgroundColor = Colors.White;
        }
    }

    private void OnApellidoPaternoTextChanged(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrEmpty(e.NewTextValue))
        {
            lblErrorPaterno.IsVisible = false;
            entryApellidoPaterno.BackgroundColor = Colors.White;
            return;
        }

        if (!ValidarSoloLetras(e.NewTextValue))
        {
            lblErrorPaterno.IsVisible = true;
            entryApellidoPaterno.BackgroundColor = Color.FromArgb("#FFEBEE");
        }
        else
        {
            lblErrorPaterno.IsVisible = false;
            entryApellidoPaterno.BackgroundColor = Colors.White;
        }
    }

    private void OnApellidoMaternoTextChanged(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrEmpty(e.NewTextValue))
        {
            lblErrorMaterno.IsVisible = false;
            entryApellidoMaterno.BackgroundColor = Colors.White;
            return;
        }

        if (!ValidarSoloLetras(e.NewTextValue))
        {
            lblErrorMaterno.IsVisible = true;
            entryApellidoMaterno.BackgroundColor = Color.FromArgb("#FFEBEE");
        }
        else
        {
            lblErrorMaterno.IsVisible = false;
            entryApellidoMaterno.BackgroundColor = Colors.White;
        }
    }

    private void OnNombresTextChanged(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrEmpty(e.NewTextValue))
        {
            lblErrorNombres.IsVisible = false;
            entryNombres.BackgroundColor = Colors.White;
            return;
        }

        if (!ValidarSoloLetras(e.NewTextValue))
        {
            lblErrorNombres.IsVisible = true;
            entryNombres.BackgroundColor = Color.FromArgb("#FFEBEE");
        }
        else
        {
            lblErrorNombres.IsVisible = false;
            entryNombres.BackgroundColor = Colors.White;
        }
    }

    private void OnTelefonoTextChanged(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrEmpty(e.NewTextValue))
        {
            lblErrorTelefono.IsVisible = false;
            entryTelefono.BackgroundColor = Colors.White;
            return;
        }

        if (!ValidarSoloNumeros(e.NewTextValue))
        {
            lblErrorTelefono.IsVisible = true;
            entryTelefono.BackgroundColor = Color.FromArgb("#FFEBEE");
        }
        else
        {
            lblErrorTelefono.IsVisible = false;
            entryTelefono.BackgroundColor = Colors.White;
        }
    }

    private void OnCorreoTextChanged(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrEmpty(e.NewTextValue))
        {
            lblErrorCorreo.IsVisible = false;
            entryCorreo.BackgroundColor = Colors.White;
            VerificarCorreos();
            return;
        }

        if (!ValidarEmail(e.NewTextValue))
        {
            lblErrorCorreo.IsVisible = true;
            entryCorreo.BackgroundColor = Color.FromArgb("#FFEBEE");
        }
        else
        {
            lblErrorCorreo.IsVisible = false;
            entryCorreo.BackgroundColor = Colors.White;
        }

        VerificarCorreos();
    }

    private void OnConfirmarCorreoTextChanged(object sender, TextChangedEventArgs e)
    {
        VerificarCorreos();
    }

    private void VerificarCorreos()
    {
        if (string.IsNullOrEmpty(entryConfirmarCorreo.Text))
        {
            lblErrorConfirmar.IsVisible = false;
            lblSuccessConfirmar.IsVisible = false;
            entryConfirmarCorreo.BackgroundColor = Colors.White;
            return;
        }

        string correo = entryCorreo.Text ?? "";
        string confirmar = entryConfirmarCorreo.Text ?? "";

        if (correo != confirmar)
        {
            lblErrorConfirmar.IsVisible = true;
            lblSuccessConfirmar.IsVisible = false;
            entryConfirmarCorreo.BackgroundColor = Color.FromArgb("#FFEBEE");
        }
        else
        {
            lblErrorConfirmar.IsVisible = false;
            lblSuccessConfirmar.IsVisible = true;
            entryConfirmarCorreo.BackgroundColor = Color.FromArgb("#E8F5E9");
        }
    }

    #endregion

    #region Envío y Modal

    private void OnEnviarClicked(object sender, EventArgs e)
    {
        if (!ValidarFormulario())
        {
            return;
        }

        MostrarModal();
    }

    private bool ValidarFormulario()
    {
        bool esValido = true;
        string mensajeError = "";

        if (string.IsNullOrEmpty(entryNumeroId.Text))
        {
            mensajeError += "• El número de identificación es requerido\n";
            esValido = false;
        }
        else if (!ValidarSoloNumeros(entryNumeroId.Text))
        {
            mensajeError += "• El número de identificación solo debe contener números\n";
            esValido = false;
        }

        if (string.IsNullOrEmpty(entryApellidoPaterno.Text))
        {
            mensajeError += "• El apellido paterno es requerido\n";
            esValido = false;
        }
        else if (!ValidarSoloLetras(entryApellidoPaterno.Text))
        {
            mensajeError += "• El apellido paterno solo debe contener letras\n";
            esValido = false;
        }

        if (string.IsNullOrEmpty(entryApellidoMaterno.Text))
        {
            mensajeError += "• El apellido materno es requerido\n";
            esValido = false;
        }
        else if (!ValidarSoloLetras(entryApellidoMaterno.Text))
        {
            mensajeError += "• El apellido materno solo debe contener letras\n";
            esValido = false;
        }

        if (string.IsNullOrEmpty(entryNombres.Text))
        {
            mensajeError += "• Los nombres son requeridos\n";
            esValido = false;
        }
        else if (!ValidarSoloLetras(entryNombres.Text))
        {
            mensajeError += "• Los nombres solo deben contener letras\n";
            esValido = false;
        }

        if (string.IsNullOrEmpty(entryTelefono.Text))
        {
            mensajeError += "• El teléfono es requerido\n";
            esValido = false;
        }
        else if (!ValidarSoloNumeros(entryTelefono.Text))
        {
            mensajeError += "• El teléfono solo debe contener números\n";
            esValido = false;
        }

        if (string.IsNullOrEmpty(entryCorreo.Text))
        {
            mensajeError += "• El correo es requerido\n";
            esValido = false;
        }
        else if (!ValidarEmail(entryCorreo.Text))
        {
            mensajeError += "• El correo no es válido\n";
            esValido = false;
        }

        if (string.IsNullOrEmpty(entryConfirmarCorreo.Text))
        {
            mensajeError += "• Debe confirmar el correo\n";
            esValido = false;
        }
        else if (entryCorreo.Text != entryConfirmarCorreo.Text)
        {
            mensajeError += "• Los correos no coinciden\n";
            esValido = false;
        }

        if (pickerCarrera.SelectedIndex == -1)
        {
            mensajeError += "• Debe seleccionar una carrera\n";
            esValido = false;
        }

        if (pickerModalidad.SelectedIndex == -1)
        {
            mensajeError += "• Debe seleccionar una modalidad\n";
            esValido = false;
        }

        if (pickerCampus.SelectedIndex == -1)
        {
            mensajeError += "• Debe seleccionar un campus\n";
            esValido = false;
        }

        if (!esValido)
        {
            DisplayAlert("Errores de Validación", mensajeError, "OK");
        }

        return esValido;
    }

    private void MostrarModal()
    {
        lblModalTipoId.Text = pickerTipoId.Items[pickerTipoId.SelectedIndex];
        lblModalNumeroId.Text = entryNumeroId.Text;
        lblModalPaterno.Text = entryApellidoPaterno.Text;
        lblModalMaterno.Text = entryApellidoMaterno.Text;
        lblModalNombres.Text = entryNombres.Text;
        lblModalTelefono.Text = entryTelefono.Text;
        lblModalCorreo.Text = entryCorreo.Text;
        lblModalCarrera.Text = pickerCarrera.Items[pickerCarrera.SelectedIndex];
        lblModalModalidad.Text = pickerModalidad.Items[pickerModalidad.SelectedIndex];
        lblModalCampus.Text = pickerCampus.Items[pickerCampus.SelectedIndex];
        lblModalFecha.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

        modalOverlay.IsVisible = true;
    }

    private void OnCerrarModalClicked(object sender, EventArgs e)
    {
        modalOverlay.IsVisible = false;
        LimpiarFormulario();
    }

    private void LimpiarFormulario()
    {
        entryNumeroId.Text = string.Empty;
        entryApellidoPaterno.Text = string.Empty;
        entryApellidoMaterno.Text = string.Empty;
        entryNombres.Text = string.Empty;
        entryTelefono.Text = string.Empty;
        entryCorreo.Text = string.Empty;
        entryConfirmarCorreo.Text = string.Empty;
        pickerTipoId.SelectedIndex = 0;
        pickerCarrera.SelectedIndex = -1;
        pickerModalidad.SelectedIndex = -1;
        pickerCampus.SelectedIndex = -1;

        lblErrorNumeroId.IsVisible = false;
        lblErrorPaterno.IsVisible = false;
        lblErrorMaterno.IsVisible = false;
        lblErrorNombres.IsVisible = false;
        lblErrorTelefono.IsVisible = false;
        lblErrorCorreo.IsVisible = false;
        lblErrorConfirmar.IsVisible = false;
        lblSuccessConfirmar.IsVisible = false;

        entryNumeroId.BackgroundColor = Colors.White;
        entryApellidoPaterno.BackgroundColor = Colors.White;
        entryApellidoMaterno.BackgroundColor = Colors.White;
        entryNombres.BackgroundColor = Colors.White;
        entryTelefono.BackgroundColor = Colors.White;
        entryCorreo.BackgroundColor = Colors.White;
        entryConfirmarCorreo.BackgroundColor = Colors.White;
    }

    #endregion
}
