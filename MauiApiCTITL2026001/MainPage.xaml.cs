using ConsumeAPI;

namespace MauiApiCTITL2026001
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            Crud<User>.EndPoint = "https://webapplication1-cy9n.onrender.com/api/Users";
        }

        private void cmdCrear_Clicked(object sender, EventArgs e)
        {
            try
            {
                var nuevoCliente = Crud<User>.Post(new User
                {
                    Name = txtName.Text,
                    Email = txtEmail.Text
                });

                txtId.Text = nuevoCliente.Id.ToString();
                DisplayAlertAsync("Correcto", "Usuario creado", "Continuar");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", ex.Message, "Continuar");
            }
        }

        private void cmdLeer_Clicked(object sender, EventArgs e)
        {
            try
            {
                var usuario = Crud<User>.GetById(txtId.Text);
                if (usuario != null)
                {
                    txtId.Text = usuario.Id.ToString();
                    txtName.Text = usuario.Name;
                    txtEmail.Text = usuario.Email;
                }
                else
                {
                    txtId.Text = "";
                    txtName.Text = "";
                    txtEmail.Text = "";
                    DisplayAlertAsync("Error:", "Usuario no existe", "Continuar");
                }
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error:", ex.Message, "Continuar");
            }
        }

        private void cmdActualizar_Clicked(object sender, EventArgs e)
        {
            try
            {
                var usuario = Crud<User>.Put(txtId.Text, new User
                {
                    Id = int.Parse(txtId.Text),
                    Name = txtName.Text,
                    Email = txtEmail.Text
                });

                if (usuario == null)
                {
                    DisplayAlertAsync("Error: ", "Usuario NO actualizado", "Continuar");
                }
                else
                {
                    DisplayAlertAsync("Correcto", "Usuario actualizado", "Continuar");
                }
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error:", ex.Message, "Continuar");
            }
        }

        private void cmdBorrar_Clicked(object sender, EventArgs e)
        {
            try
            {
                var borrado = Crud<User>.Delete(txtId.Text);
                if (borrado)
                {
                    txtId.Text = "";
                    txtName.Text = "";
                    txtEmail.Text = "";
                    DisplayAlertAsync("Correcto:", "Usuario borrado", "Continuar");
                }
                else
                    DisplayAlertAsync("Error", "Usuarui NO ha sido borrado", "Continuar");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", ex.Message, "Continuar");
            }
        }
    }
}
