namespace Formularios
{
    partial class FrmAlumno
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnAceptar = new Button();
            btnCancelar = new Button();
            label1 = new Label();
            txtLegajo = new TextBox();
            txtNombre = new TextBox();
            label2 = new Label();
            txtApellido = new TextBox();
            label3 = new Label();
            txtNota = new TextBox();
            label4 = new Label();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(38, 189);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(85, 42);
            btnAceptar.TabIndex = 4;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(154, 189);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(80, 42);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 19);
            label1.Name = "label1";
            label1.Size = new Size(56, 21);
            label1.TabIndex = 2;
            label1.Text = "Legajo";
            // 
            // txtLegajo
            // 
            txtLegajo.Enabled = false;
            txtLegajo.Location = new Point(113, 11);
            txtLegajo.Name = "txtLegajo";
            txtLegajo.Size = new Size(100, 29);
            txtLegajo.TabIndex = 3;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(113, 54);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 29);
            txtNombre.TabIndex = 0;
            txtNombre.Validating += txtNombre_Validating;
            txtNombre.Validated += txtNombre_Validated;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 62);
            label2.Name = "label2";
            label2.Size = new Size(68, 21);
            label2.TabIndex = 4;
            label2.Text = "Nombre";
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(113, 93);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(100, 29);
            txtApellido.TabIndex = 1;
            txtApellido.Validating += txtApellido_Validating;
            txtApellido.Validated += txtApellido_Validated;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 101);
            label3.Name = "label3";
            label3.Size = new Size(67, 21);
            label3.TabIndex = 6;
            label3.Text = "Apellido";
            // 
            // txtNota
            // 
            txtNota.Location = new Point(113, 139);
            txtNota.Name = "txtNota";
            txtNota.Size = new Size(100, 29);
            txtNota.TabIndex = 2;
            txtNota.Validating += txtNota_Validating;
            txtNota.Validated += txtNota_Validated;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 142);
            label4.Name = "label4";
            label4.Size = new Size(44, 21);
            label4.TabIndex = 8;
            label4.Text = "Nota";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // FrmAlumno
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(277, 254);
            Controls.Add(txtNota);
            Controls.Add(label4);
            Controls.Add(txtApellido);
            Controls.Add(label3);
            Controls.Add(txtNombre);
            Controls.Add(label2);
            Controls.Add(txtLegajo);
            Controls.Add(label1);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Name = "FrmAlumno";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Alumno";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAceptar;
        private Button btnCancelar;
        private Label label1;
        private TextBox txtLegajo;
        private TextBox txtNombre;
        private Label label2;
        private TextBox txtApellido;
        private Label label3;
        private TextBox txtNota;
        private Label label4;
        private ErrorProvider errorProvider1;
    }
}
