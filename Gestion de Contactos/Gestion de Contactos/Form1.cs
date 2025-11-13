using System.Data;
using System.Data.SqlClient;

namespace Gestion_de_Contactos
{
    public class Form1 : Form
    {

        private Button btnNuevo;
        private Button btnRegistrar;
        private Button btnModificar;
        private Button btnEliminar;

        private GroupBox gbDatos;
        private TextBox txtCodigo;
        private TextBox txtNombre;
        private TextBox txtTelefono;
        private TextBox txtEmail;
        
        private GroupBox gbBuscar;
        private TextBox txtBuscarNombre;
        
        private GroupBox gbLista;
        private DataGridView dgvLista;
        
        private string connectionString =
            @"Data Source=.;Initial Catalog=Ejercicio_Datos;Integrated Security=True;TrustServerCertificate=True;";

        private int? idContactoSeleccionado = null;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void InitializeComponent()
        {
            this.Text = "Gestión de Contactos";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(800, 500);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            btnNuevo = new Button
            {
                Text = "Nuevo",
                Location = new Point(10, 10),
                Size = new Size(80, 25)
            };
            btnNuevo.Click += BtnNuevo_Click;

            btnRegistrar = new Button
            {
                Text = "Registrar",
                Location = new Point(100, 10),
                Size = new Size(80, 25)
            };
            btnRegistrar.Click += BtnRegistrar_Click;

            btnModificar = new Button
            {
                Text = "Modificar",
                Location = new Point(190, 10),
                Size = new Size(80, 25)
            };
            btnModificar.Click += BtnModificar_Click;

            btnEliminar = new Button
            {
                Text = "Eliminar",
                Location = new Point(280, 10),
                Size = new Size(80, 25)
            };
            btnEliminar.Click += BtnEliminar_Click;

            gbDatos = new GroupBox
            {
                Text = "Datos",
                Location = new Point(10, 45),
                Size = new Size(770, 130)
            };

            var lblCodigo = new Label
            {
                Text = "Código",
                Location = new Point(20, 30),
                AutoSize = true
            };
            txtCodigo = new TextBox
            {
                Location = new Point(80, 27),
                Size = new Size(120, 23),
                ReadOnly = true
            };

            var lblNombre = new Label
            {
                Text = "Nombre",
                Location = new Point(260, 30),
                AutoSize = true
            };
            txtNombre = new TextBox
            {
                Location = new Point(320, 27),
                Size = new Size(200, 23)
            };

            var lblTelefono = new Label
            {
                Text = "Teléfono",
                Location = new Point(20, 70),
                AutoSize = true
            };
            txtTelefono = new TextBox
            {
                Location = new Point(80, 67),
                Size = new Size(120, 23)
            };

            var lblEmail = new Label
            {
                Text = "Email",
                Location = new Point(260, 70),
                AutoSize = true
            };
            txtEmail = new TextBox
            {
                Location = new Point(320, 67),
                Size = new Size(200, 23)
            };

            gbDatos.Controls.Add(lblCodigo);
            gbDatos.Controls.Add(txtCodigo);
            gbDatos.Controls.Add(lblNombre);
            gbDatos.Controls.Add(txtNombre);
            gbDatos.Controls.Add(lblTelefono);
            gbDatos.Controls.Add(txtTelefono);
            gbDatos.Controls.Add(lblEmail);
            gbDatos.Controls.Add(txtEmail);

            gbBuscar = new GroupBox
            {
                Text = "Buscar",
                Location = new Point(10, 185),
                Size = new Size(770, 70)
            };

            var lblBuscarNombre = new Label
            {
                Text = "Nombre",
                Location = new Point(20, 30),
                AutoSize = true
            };
            txtBuscarNombre = new TextBox
            {
                Location = new Point(80, 27),
                Size = new Size(300, 23)
            };
            
            txtBuscarNombre.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    BuscarPorNombre();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            };

            gbBuscar.Controls.Add(lblBuscarNombre);
            gbBuscar.Controls.Add(txtBuscarNombre);

            gbLista = new GroupBox
            {
                Text = "Lista",
                Location = new Point(10, 265),
                Size = new Size(770, 210)
            };

            dgvLista = new DataGridView
            {
                Location = new Point(10, 20),
                Size = new Size(750, 180),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvLista.CellClick += DgvLista_CellClick;

            gbLista.Controls.Add(dgvLista);

            this.Controls.Add(btnNuevo);
            this.Controls.Add(btnRegistrar);
            this.Controls.Add(btnModificar);
            this.Controls.Add(btnEliminar);

            this.Controls.Add(gbDatos);
            this.Controls.Add(gbBuscar);
            this.Controls.Add(gbLista);
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            CargarContactos();
        }

        private void CargarContactos()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT IdContacto, Nombre, Telefono, Email FROM Contactos";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvLista.DataSource = dt;

                if (dgvLista.Columns["IdContacto"] != null)
                {
                    dgvLista.Columns["IdContacto"].HeaderText = "Código";
                    dgvLista.Columns["IdContacto"].DisplayIndex = 0;
                    dgvLista.Columns["IdContacto"].Width = 60;
                }
            }
        }

        private void LimpiarCampos()
        {
            idContactoSeleccionado = null;
            txtCodigo.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
        }
        
        private void BtnNuevo_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
            txtNombre.Focus();
        }
        
        private void BtnRegistrar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El campo Nombre es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Contactos (Nombre, Telefono, Email)
                                 VALUES (@Nombre, @Telefono, @Email)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@Telefono",
                    string.IsNullOrWhiteSpace(txtTelefono.Text) ? (object)DBNull.Value : txtTelefono.Text.Trim());
                cmd.Parameters.AddWithValue("@Email",
                    string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim());

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Contacto registrado correctamente.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarContactos();
                    LimpiarCampos();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error al registrar: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        private void DgvLista_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var fila = dgvLista.Rows[e.RowIndex];

            idContactoSeleccionado = Convert.ToInt32(fila.Cells["IdContacto"].Value);
            txtCodigo.Text = idContactoSeleccionado.ToString();
            txtNombre.Text = fila.Cells["Nombre"].Value?.ToString();
            txtTelefono.Text = fila.Cells["Telefono"].Value?.ToString();
            txtEmail.Text = fila.Cells["Email"].Value?.ToString();
        }
        
        private void BtnModificar_Click(object? sender, EventArgs e)
        {
            if (idContactoSeleccionado == null)
            {
                MessageBox.Show("Primero selecciona un contacto de la lista.", "Atención",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El campo Nombre es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Contactos
                                 SET Nombre = @Nombre,
                                     Telefono = @Telefono,
                                     Email = @Email
                                 WHERE IdContacto = @IdContacto";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@Telefono",
                    string.IsNullOrWhiteSpace(txtTelefono.Text) ? (object)DBNull.Value : txtTelefono.Text.Trim());
                cmd.Parameters.AddWithValue("@Email",
                    string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@IdContacto", idContactoSeleccionado.Value);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Contacto modificado correctamente.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarContactos();
                    LimpiarCampos();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error al modificar: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (idContactoSeleccionado == null)
            {
                MessageBox.Show("Primero selecciona un contacto de la lista.", "Atención",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmar = MessageBox.Show(
                "¿Seguro que deseas eliminar este contacto?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Contactos WHERE IdContacto = @IdContacto";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdContacto", idContactoSeleccionado.Value);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Contacto eliminado correctamente.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarContactos();
                    LimpiarCampos();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        private void BuscarPorNombre()
        {
            string criterio = txtBuscarNombre.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT IdContacto, Nombre, Telefono, Email
                                 FROM Contactos
                                 WHERE Nombre LIKE @criterio";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@criterio", "%" + criterio + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvLista.DataSource = dt;

                if (dgvLista.Columns["IdContacto"] != null)
                {
                    dgvLista.Columns["IdContacto"].HeaderText = "Código";
                    dgvLista.Columns["IdContacto"].DisplayIndex = 0;
                    dgvLista.Columns["IdContacto"].Width = 60;
                }
            }
        }
    }
}
