namespace Biblioteca_Escolar
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpGestionLibros = new GroupBox();
            btnRegistrarLibro = new Button();
            txtAutor = new TextBox();
            txtTitulo = new TextBox();
            txtCodigo = new TextBox();
            lblAutor = new Label();
            lblTitulo = new Label();
            lblCodigo = new Label();
            grpGestionPrestamos = new GroupBox();
            btnProcesarDevolucion = new Button();
            btnRegistrarPrestamo = new Button();
            dateTimePicker2 = new DateTimePicker();
            dateTimePicker1 = new DateTimePicker();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            lblFechaDevolucion = new Label();
            lblFechaEntrega = new Label();
            label1 = new Label();
            lblEstudiante = new Label();
            grpCatalogoLibros = new GroupBox();
            grpHistorialPrestamos = new GroupBox();
            grpGestionLibros.SuspendLayout();
            grpGestionPrestamos.SuspendLayout();
            SuspendLayout();
            // 
            // grpGestionLibros
            // 
            grpGestionLibros.BackColor = SystemColors.Window;
            grpGestionLibros.Controls.Add(btnRegistrarLibro);
            grpGestionLibros.Controls.Add(txtAutor);
            grpGestionLibros.Controls.Add(txtTitulo);
            grpGestionLibros.Controls.Add(txtCodigo);
            grpGestionLibros.Controls.Add(lblAutor);
            grpGestionLibros.Controls.Add(lblTitulo);
            grpGestionLibros.Controls.Add(lblCodigo);
            grpGestionLibros.Location = new Point(12, 12);
            grpGestionLibros.Name = "grpGestionLibros";
            grpGestionLibros.Size = new Size(395, 305);
            grpGestionLibros.TabIndex = 0;
            grpGestionLibros.TabStop = false;
            grpGestionLibros.Text = "Gestion de Libros";
            // 
            // btnRegistrarLibro
            // 
            btnRegistrarLibro.BackColor = SystemColors.InactiveCaption;
            btnRegistrarLibro.Location = new Point(87, 237);
            btnRegistrarLibro.Name = "btnRegistrarLibro";
            btnRegistrarLibro.Size = new Size(209, 41);
            btnRegistrarLibro.TabIndex = 6;
            btnRegistrarLibro.Text = "Registrar Libro";
            btnRegistrarLibro.UseVisualStyleBackColor = false;
            // 
            // txtAutor
            // 
            txtAutor.Location = new Point(100, 161);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(242, 31);
            txtAutor.TabIndex = 5;
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(100, 107);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(245, 31);
            txtTitulo.TabIndex = 1;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(100, 56);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(150, 31);
            txtCodigo.TabIndex = 4;
            // 
            // lblAutor
            // 
            lblAutor.AutoSize = true;
            lblAutor.Location = new Point(6, 161);
            lblAutor.Name = "lblAutor";
            lblAutor.Size = new Size(61, 25);
            lblAutor.TabIndex = 3;
            lblAutor.Text = "Autor:";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(7, 110);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(60, 25);
            lblTitulo.TabIndex = 2;
            lblTitulo.Text = "Titulo:";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(7, 56);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(75, 25);
            lblCodigo.TabIndex = 1;
            lblCodigo.Text = "Codigo:";
            // 
            // grpGestionPrestamos
            // 
            grpGestionPrestamos.BackColor = SystemColors.Window;
            grpGestionPrestamos.Controls.Add(btnProcesarDevolucion);
            grpGestionPrestamos.Controls.Add(btnRegistrarPrestamo);
            grpGestionPrestamos.Controls.Add(dateTimePicker2);
            grpGestionPrestamos.Controls.Add(dateTimePicker1);
            grpGestionPrestamos.Controls.Add(textBox2);
            grpGestionPrestamos.Controls.Add(textBox1);
            grpGestionPrestamos.Controls.Add(lblFechaDevolucion);
            grpGestionPrestamos.Controls.Add(lblFechaEntrega);
            grpGestionPrestamos.Controls.Add(label1);
            grpGestionPrestamos.Controls.Add(lblEstudiante);
            grpGestionPrestamos.Location = new Point(492, 12);
            grpGestionPrestamos.Name = "grpGestionPrestamos";
            grpGestionPrestamos.Size = new Size(591, 305);
            grpGestionPrestamos.TabIndex = 1;
            grpGestionPrestamos.TabStop = false;
            grpGestionPrestamos.Text = "Gestion de Prestamos";
            // 
            // btnProcesarDevolucion
            // 
            btnProcesarDevolucion.BackColor = SystemColors.InactiveCaption;
            btnProcesarDevolucion.Location = new Point(307, 257);
            btnProcesarDevolucion.Name = "btnProcesarDevolucion";
            btnProcesarDevolucion.Size = new Size(193, 34);
            btnProcesarDevolucion.TabIndex = 9;
            btnProcesarDevolucion.Text = "Procesar Devolucion";
            btnProcesarDevolucion.UseVisualStyleBackColor = false;
            // 
            // btnRegistrarPrestamo
            // 
            btnRegistrarPrestamo.BackColor = SystemColors.InactiveCaption;
            btnRegistrarPrestamo.Location = new Point(51, 257);
            btnRegistrarPrestamo.Name = "btnRegistrarPrestamo";
            btnRegistrarPrestamo.Size = new Size(176, 34);
            btnRegistrarPrestamo.TabIndex = 8;
            btnRegistrarPrestamo.Text = "Registrar Prestamo";
            btnRegistrarPrestamo.UseVisualStyleBackColor = false;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(205, 195);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(279, 31);
            dateTimePicker2.TabIndex = 7;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(200, 137);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(278, 31);
            dateTimePicker1.TabIndex = 6;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(200, 89);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(150, 31);
            textBox2.TabIndex = 5;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(200, 39);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(179, 31);
            textBox1.TabIndex = 4;
            // 
            // lblFechaDevolucion
            // 
            lblFechaDevolucion.AutoSize = true;
            lblFechaDevolucion.Location = new Point(6, 191);
            lblFechaDevolucion.Name = "lblFechaDevolucion";
            lblFechaDevolucion.Size = new Size(180, 25);
            lblFechaDevolucion.TabIndex = 3;
            lblFechaDevolucion.Text = "Fecha de Devolucion:";
            // 
            // lblFechaEntrega
            // 
            lblFechaEntrega.AutoSize = true;
            lblFechaEntrega.Location = new Point(6, 142);
            lblFechaEntrega.Name = "lblFechaEntrega";
            lblFechaEntrega.Size = new Size(151, 25);
            lblFechaEntrega.TabIndex = 2;
            lblFechaEntrega.Text = "Fecha de Entrega:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 89);
            label1.Name = "label1";
            label1.Size = new Size(149, 25);
            label1.TabIndex = 1;
            label1.Text = "Codigo del Libro:";
            // 
            // lblEstudiante
            // 
            lblEstudiante.AutoSize = true;
            lblEstudiante.Location = new Point(6, 45);
            lblEstudiante.Name = "lblEstudiante";
            lblEstudiante.Size = new Size(98, 25);
            lblEstudiante.TabIndex = 0;
            lblEstudiante.Text = "Estudiante:";
            // 
            // grpCatalogoLibros
            // 
            grpCatalogoLibros.BackColor = SystemColors.Window;
            grpCatalogoLibros.Location = new Point(12, 335);
            grpCatalogoLibros.Name = "grpCatalogoLibros";
            grpCatalogoLibros.Size = new Size(1071, 204);
            grpCatalogoLibros.TabIndex = 2;
            grpCatalogoLibros.TabStop = false;
            grpCatalogoLibros.Text = "Catalogo de Libros";
            // 
            // grpHistorialPrestamos
            // 
            grpHistorialPrestamos.BackColor = SystemColors.Window;
            grpHistorialPrestamos.Location = new Point(12, 545);
            grpHistorialPrestamos.Name = "grpHistorialPrestamos";
            grpHistorialPrestamos.Size = new Size(1071, 212);
            grpHistorialPrestamos.TabIndex = 3;
            grpHistorialPrestamos.TabStop = false;
            grpHistorialPrestamos.Text = "Historial de Prestamos";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1406, 792);
            Controls.Add(grpHistorialPrestamos);
            Controls.Add(grpCatalogoLibros);
            Controls.Add(grpGestionPrestamos);
            Controls.Add(grpGestionLibros);
            Name = "Form1";
            Text = "Form1";
            grpGestionLibros.ResumeLayout(false);
            grpGestionLibros.PerformLayout();
            grpGestionPrestamos.ResumeLayout(false);
            grpGestionPrestamos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpGestionLibros;
        private TextBox txtCodigo;
        private Label lblAutor;
        private Label lblTitulo;
        private Label lblCodigo;
        private Button btnRegistrarLibro;
        private TextBox txtAutor;
        private TextBox txtTitulo;
        private GroupBox grpGestionPrestamos;
        private Label label1;
        private Label lblEstudiante;
        private Label lblFechaDevolucion;
        private Label lblFechaEntrega;
        private Button btnProcesarDevolucion;
        private Button btnRegistrarPrestamo;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dateTimePicker1;
        private TextBox textBox2;
        private TextBox textBox1;
        private GroupBox grpCatalogoLibros;
        private GroupBox grpHistorialPrestamos;
    }
}
