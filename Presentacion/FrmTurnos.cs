
using Entidadess;
using Negocios;
using Negocioss;
using System;
using System.Data;
using System.Windows.Forms;




namespace Presentacion
{
    public partial class cmbEstado : Form
    {

        NegTurnos objNegTurnos = new NegTurnos();
        NegClientes objNegClientes = new NegClientes();
        NegVeterinarios objNegVeterinarios = new NegVeterinarios();
        NegPacientes objNegPacientes = new NegPacientes();

        Turno objTurno = new Turno();
        private DataGridView dgvTurnos;
        private Label lblCliente;
        private ComboBox cmbClientes;
        private ComboBox cmbPacientes;
        private ComboBox cmbVeterinarios;
        private Label lblPaciente;
        private Label lblVeterinario;
        private Label lblFechaHora;
        private Label lblMotivo;
        private DateTimePicker dtpFechaHora;
        private TextBox txtMotivo;
        private Label lblEstado;
        private ComboBox cmbEstados;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnCancelarTurno;
        private Button btnEliminar;
        Cliente objCliente = new Cliente();



        private void CargarCombos()
        {
            cmbClientes.DataSource = NewMethod();
            cmbClientes.DisplayMember = "NombreCompleto";
            cmbClientes.ValueMember = "IdCliente";

            cmbVeterinarios.DataSource = objNegVeterinarios.ListarVeterinario();
            cmbVeterinarios.DisplayMember = "NombreCompleto";
            cmbVeterinarios.ValueMember = "IdVeterinario";

            cmbEstados.Items.Clear();
            cmbEstados.Items.AddRange(new string[] { "Pendiente", "Confirmado", "Cancelado" });

            DataSet NewMethod()
            {
                return objNegClientes.ListarClientes();
            }
        }

        private void CargarPacientesPorCliente()
        {
            if (cmbClientes.SelectedValue != null)
            {
                int idCliente = Convert.ToInt32(cmbClientes.SelectedValue);
                DataSet dsPacientes = objNegPacientes.ListarPacientesPorCliente(idCliente);

                cmbPacientes.DataSource = dsPacientes.Tables[0];
                cmbPacientes.DisplayMember = "NombreAnimal";
                cmbPacientes.ValueMember = "IdPaciente";
            }
        }


     




        private void FrmTurnos_Load(object sender, EventArgs e)
        {
            CargarCombos();

            // Configuración del DateTimePicker
            dtpFechaHora.Format = DateTimePickerFormat.Custom;
            dtpFechaHora.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFechaHora.ShowUpDown = true;

            // Mostrar turnos
            dgvTurnos.DataSource = objNegTurnos.ListarTurnos().Tables[0];
        }


        private void InitializeComponent()
        {
            this.dgvTurnos = new System.Windows.Forms.DataGridView();
            this.lblCliente = new System.Windows.Forms.Label();
            this.cmbClientes = new System.Windows.Forms.ComboBox();
            this.cmbPacientes = new System.Windows.Forms.ComboBox();
            this.cmbVeterinarios = new System.Windows.Forms.ComboBox();
            this.lblPaciente = new System.Windows.Forms.Label();
            this.lblVeterinario = new System.Windows.Forms.Label();
            this.lblFechaHora = new System.Windows.Forms.Label();
            this.lblMotivo = new System.Windows.Forms.Label();
            this.dtpFechaHora = new System.Windows.Forms.DateTimePicker();
            this.txtMotivo = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cmbEstados = new System.Windows.Forms.ComboBox();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelarTurno = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTurnos)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvTurnos
            // 
            this.dgvTurnos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTurnos.Location = new System.Drawing.Point(323, 12);
            this.dgvTurnos.Name = "dgvTurnos";
            this.dgvTurnos.Size = new System.Drawing.Size(373, 298);
            this.dgvTurnos.TabIndex = 0;
            // 
            // lblCliente
            // 
            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(12, 15);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(39, 13);
            this.lblCliente.TabIndex = 1;
            this.lblCliente.Text = "Cliente";
            // 
            // cmbClientes
            // 
            this.cmbClientes.FormattingEnabled = true;
            this.cmbClientes.Location = new System.Drawing.Point(74, 12);
            this.cmbClientes.Name = "cmbClientes";
            this.cmbClientes.Size = new System.Drawing.Size(121, 21);
            this.cmbClientes.TabIndex = 2;
            // 
            // cmbPacientes
            // 
            this.cmbPacientes.FormattingEnabled = true;
            this.cmbPacientes.Location = new System.Drawing.Point(74, 51);
            this.cmbPacientes.Name = "cmbPacientes";
            this.cmbPacientes.Size = new System.Drawing.Size(121, 21);
            this.cmbPacientes.TabIndex = 3;
            // 
            // cmbVeterinarios
            // 
            this.cmbVeterinarios.FormattingEnabled = true;
            this.cmbVeterinarios.Location = new System.Drawing.Point(74, 92);
            this.cmbVeterinarios.Name = "cmbVeterinarios";
            this.cmbVeterinarios.Size = new System.Drawing.Size(121, 21);
            this.cmbVeterinarios.TabIndex = 4;
            // 
            // lblPaciente
            // 
            this.lblPaciente.AutoSize = true;
            this.lblPaciente.Location = new System.Drawing.Point(8, 51);
            this.lblPaciente.Name = "lblPaciente";
            this.lblPaciente.Size = new System.Drawing.Size(49, 13);
            this.lblPaciente.TabIndex = 5;
            this.lblPaciente.Text = "Paciente";
            // 
            // lblVeterinario
            // 
            this.lblVeterinario.AutoSize = true;
            this.lblVeterinario.Location = new System.Drawing.Point(7, 92);
            this.lblVeterinario.Name = "lblVeterinario";
            this.lblVeterinario.Size = new System.Drawing.Size(57, 13);
            this.lblVeterinario.TabIndex = 6;
            this.lblVeterinario.Text = "Veterinario";
            // 
            // lblFechaHora
            // 
            this.lblFechaHora.AutoSize = true;
            this.lblFechaHora.Location = new System.Drawing.Point(7, 157);
            this.lblFechaHora.Name = "lblFechaHora";
            this.lblFechaHora.Size = new System.Drawing.Size(69, 13);
            this.lblFechaHora.TabIndex = 7;
            this.lblFechaHora.Text = "Fecha y hora";
            // 
            // lblMotivo
            // 
            this.lblMotivo.AutoSize = true;
            this.lblMotivo.Location = new System.Drawing.Point(8, 203);
            this.lblMotivo.Name = "lblMotivo";
            this.lblMotivo.Size = new System.Drawing.Size(39, 13);
            this.lblMotivo.TabIndex = 8;
            this.lblMotivo.Text = "Motivo";
            // 
            // dtpFechaHora
            // 
            this.dtpFechaHora.Location = new System.Drawing.Point(10, 173);
            this.dtpFechaHora.Name = "dtpFechaHora";
            this.dtpFechaHora.Size = new System.Drawing.Size(200, 20);
            this.dtpFechaHora.TabIndex = 9;
            // 
            // txtMotivo
            // 
            this.txtMotivo.Location = new System.Drawing.Point(11, 219);
            this.txtMotivo.Name = "txtMotivo";
            this.txtMotivo.Size = new System.Drawing.Size(100, 20);
            this.txtMotivo.TabIndex = 10;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(8, 130);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(40, 13);
            this.lblEstado.TabIndex = 11;
            this.lblEstado.Text = "Estado";
            // 
            // cmbEstados
            // 
            this.cmbEstados.FormattingEnabled = true;
            this.cmbEstados.Location = new System.Drawing.Point(74, 130);
            this.cmbEstados.Name = "cmbEstados";
            this.cmbEstados.Size = new System.Drawing.Size(121, 21);
            this.cmbEstados.TabIndex = 12;
            // 
            // btnNuevo
            // 
            this.btnNuevo.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnNuevo.Location = new System.Drawing.Point(228, 15);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(75, 23);
            this.btnNuevo.TabIndex = 13;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = false;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.LimeGreen;
            this.btnGuardar.Location = new System.Drawing.Point(228, 51);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 23);
            this.btnGuardar.TabIndex = 14;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelarTurno
            // 
            this.btnCancelarTurno.BackColor = System.Drawing.Color.DarkGray;
            this.btnCancelarTurno.Location = new System.Drawing.Point(228, 88);
            this.btnCancelarTurno.Name = "btnCancelarTurno";
            this.btnCancelarTurno.Size = new System.Drawing.Size(89, 26);
            this.btnCancelarTurno.TabIndex = 15;
            this.btnCancelarTurno.Text = "Cancelar turno";
            this.btnCancelarTurno.UseVisualStyleBackColor = false;
            this.btnCancelarTurno.Click += new System.EventHandler(this.btnCancelarTurno_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.Red;
            this.btnEliminar.Location = new System.Drawing.Point(228, 130);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(75, 23);
            this.btnEliminar.TabIndex = 16;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // cmbEstado
            // 
            this.ClientSize = new System.Drawing.Size(709, 331);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnCancelarTurno);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.cmbEstados);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.txtMotivo);
            this.Controls.Add(this.dtpFechaHora);
            this.Controls.Add(this.lblMotivo);
            this.Controls.Add(this.lblFechaHora);
            this.Controls.Add(this.lblVeterinario);
            this.Controls.Add(this.lblPaciente);
            this.Controls.Add(this.cmbVeterinarios);
            this.Controls.Add(this.cmbPacientes);
            this.Controls.Add(this.cmbClientes);
            this.Controls.Add(this.lblCliente);
            this.Controls.Add(this.dgvTurnos);
            this.Name = "cmbEstado";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTurnos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void cmbClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedValue != null)
                CargarPacientesPorCliente();
        }
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            cmbClientes.SelectedIndex = -1;
            cmbPacientes.DataSource = null;
            cmbVeterinarios.SelectedIndex = -1;
            cmbEstados.SelectedIndex = -1;
            dtpFechaHora.Value = DateTime.Now;
            txtMotivo.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                objTurno.IdCliente = Convert.ToInt32(cmbClientes.SelectedValue);
                objTurno.IdPaciente = Convert.ToInt32(cmbPacientes.SelectedValue);
                objTurno.IdVeterinario = Convert.ToInt32(cmbVeterinarios.SelectedValue);
                objTurno.FechaHora = dtpFechaHora.Value;
                objTurno.Motivo = txtMotivo.Text;
                objTurno.Estado = cmbEstados.SelectedItem.ToString();

                objNegTurnos.AgregarTurno(objTurno);

                MessageBox.Show("Turno guardado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dgvTurnos.DataSource = objNegTurnos.ListarTurnos().Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el turno: " + ex.Message);
            }

        }

        private void btnCancelarTurno_Click(object sender, EventArgs e)
        {
            if (dgvTurnos.CurrentRow != null)
            {
                int idTurno = Convert.ToInt32(dgvTurnos.CurrentRow.Cells["IdTurno"].Value);
                objNegTurnos.CancelarTurno(idTurno);

                MessageBox.Show("Turno cancelado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dgvTurnos.DataSource = objNegTurnos.ListarTurnos().Tables[0];
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTurnos.CurrentRow != null)
            {
                int idTurno = Convert.ToInt32(dgvTurnos.CurrentRow.Cells["IdTurno"].Value);

                DialogResult dr = MessageBox.Show("¿Seguro que querés eliminar este turno?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.Yes)
                {
                    objNegTurnos.EliminarTurno(idTurno);
                    dgvTurnos.DataSource = objNegTurnos.ListarTurnos().Tables[0];
                }
            }
        }

    }
}