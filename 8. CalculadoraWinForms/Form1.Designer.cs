namespace CalculadoraWinForms;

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

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        txtPantalla = new TextBox();
        btn7 = new Button();
        btn8 = new Button();
        btn9 = new Button();
        btnDividir = new Button();
        btn4 = new Button();
        btn5 = new Button();
        btn6 = new Button();
        btnMultiplicar = new Button();
        btn1 = new Button();
        btn2 = new Button();
        btn3 = new Button();
        btnRestar = new Button();
        btnLimpiar = new Button();
        btn0 = new Button();
        btnIgual = new Button();
        btnSumar = new Button();
        SuspendLayout();
        // 
        // txtPantalla
        // 
        txtPantalla.Font = new Font("Segoe UI", 20F);
        txtPantalla.Location = new Point(15, 18);
        txtPantalla.Name = "txtPantalla";
        txtPantalla.ReadOnly = true;
        txtPantalla.Size = new Size(330, 43);
        txtPantalla.TabIndex = 0;
        txtPantalla.Text = "0";
        txtPantalla.TextAlign = HorizontalAlignment.Right;
        // 
        // btn7
        // 
        btn7.Font = new Font("Segoe UI", 16F);
        btn7.Location = new Point(15, 85);
        btn7.Name = "btn7";
        btn7.Size = new Size(75, 75);
        btn7.TabIndex = 1;
        btn7.Text = "7";
        btn7.UseVisualStyleBackColor = true;
        btn7.Click += btn7_Click;
        // 
        // btn8
        // 
        btn8.Font = new Font("Segoe UI", 16F);
        btn8.Location = new Point(100, 85);
        btn8.Name = "btn8";
        btn8.Size = new Size(75, 75);
        btn8.TabIndex = 2;
        btn8.Text = "8";
        btn8.UseVisualStyleBackColor = true;
        btn8.Click += btn8_Click;
        // 
        // btn9
        // 
        btn9.Font = new Font("Segoe UI", 16F);
        btn9.Location = new Point(185, 85);
        btn9.Name = "btn9";
        btn9.Size = new Size(75, 75);
        btn9.TabIndex = 3;
        btn9.Text = "9";
        btn9.UseVisualStyleBackColor = true;
        btn9.Click += btn9_Click;
        // 
        // btnDividir
        // 
        btnDividir.Font = new Font("Segoe UI", 16F);
        btnDividir.Location = new Point(270, 85);
        btnDividir.Name = "btnDividir";
        btnDividir.Size = new Size(75, 75);
        btnDividir.TabIndex = 4;
        btnDividir.Text = "÷";
        btnDividir.UseVisualStyleBackColor = true;
        btnDividir.Click += btnDividir_Click;
        // 
        // btn4
        // 
        btn4.Font = new Font("Segoe UI", 16F);
        btn4.Location = new Point(15, 175);
        btn4.Name = "btn4";
        btn4.Size = new Size(75, 75);
        btn4.TabIndex = 5;
        btn4.Text = "4";
        btn4.UseVisualStyleBackColor = true;
        btn4.Click += btn4_Click;
        // 
        // btn5
        // 
        btn5.Font = new Font("Segoe UI", 16F);
        btn5.Location = new Point(100, 175);
        btn5.Name = "btn5";
        btn5.Size = new Size(75, 75);
        btn5.TabIndex = 6;
        btn5.Text = "5";
        btn5.UseVisualStyleBackColor = true;
        btn5.Click += btn5_Click;
        // 
        // btn6
        // 
        btn6.Font = new Font("Segoe UI", 16F);
        btn6.Location = new Point(185, 175);
        btn6.Name = "btn6";
        btn6.Size = new Size(75, 75);
        btn6.TabIndex = 7;
        btn6.Text = "6";
        btn6.UseVisualStyleBackColor = true;
        btn6.Click += btn6_Click;
        // 
        // btnMultiplicar
        // 
        btnMultiplicar.Font = new Font("Segoe UI", 16F);
        btnMultiplicar.Location = new Point(270, 175);
        btnMultiplicar.Name = "btnMultiplicar";
        btnMultiplicar.Size = new Size(75, 75);
        btnMultiplicar.TabIndex = 8;
        btnMultiplicar.Text = "x";
        btnMultiplicar.UseVisualStyleBackColor = true;
        btnMultiplicar.Click += btnMultiplicar_Click;
        // 
        // btn1
        // 
        btn1.Font = new Font("Segoe UI", 16F);
        btn1.Location = new Point(15, 265);
        btn1.Name = "btn1";
        btn1.Size = new Size(75, 75);
        btn1.TabIndex = 9;
        btn1.Text = "1";
        btn1.UseVisualStyleBackColor = true;
        btn1.Click += btn1_Click;
        // 
        // btn2
        // 
        btn2.Font = new Font("Segoe UI", 16F);
        btn2.Location = new Point(100, 265);
        btn2.Name = "btn2";
        btn2.Size = new Size(75, 75);
        btn2.TabIndex = 10;
        btn2.Text = "2";
        btn2.UseVisualStyleBackColor = true;
        btn2.Click += btn2_Click;
        // 
        // btn3
        // 
        btn3.Font = new Font("Segoe UI", 16F);
        btn3.Location = new Point(185, 265);
        btn3.Name = "btn3";
        btn3.Size = new Size(75, 75);
        btn3.TabIndex = 11;
        btn3.Text = "3";
        btn3.UseVisualStyleBackColor = true;
        btn3.Click += btn3_Click;
        // 
        // btnRestar
        // 
        btnRestar.Font = new Font("Segoe UI", 16F);
        btnRestar.Location = new Point(270, 265);
        btnRestar.Name = "btnRestar";
        btnRestar.Size = new Size(75, 75);
        btnRestar.TabIndex = 12;
        btnRestar.Text = "-";
        btnRestar.UseVisualStyleBackColor = true;
        btnRestar.Click += btnRestar_Click;
        // 
        // btnLimpiar
        // 
        btnLimpiar.Font = new Font("Segoe UI", 16F);
        btnLimpiar.Location = new Point(15, 355);
        btnLimpiar.Name = "btnLimpiar";
        btnLimpiar.Size = new Size(75, 75);
        btnLimpiar.TabIndex = 13;
        btnLimpiar.Text = "C";
        btnLimpiar.UseVisualStyleBackColor = true;
        btnLimpiar.Click += btnLimpiar_Click;
        // 
        // btn0
        // 
        btn0.Font = new Font("Segoe UI", 16F);
        btn0.Location = new Point(100, 355);
        btn0.Name = "btn0";
        btn0.Size = new Size(75, 75);
        btn0.TabIndex = 14;
        btn0.Text = "0";
        btn0.UseVisualStyleBackColor = true;
        btn0.Click += btn0_Click;
        // 
        // btnIgual
        // 
        btnIgual.Font = new Font("Segoe UI", 16F);
        btnIgual.Location = new Point(185, 355);
        btnIgual.Name = "btnIgual";
        btnIgual.Size = new Size(75, 75);
        btnIgual.TabIndex = 15;
        btnIgual.Text = "=";
        btnIgual.UseVisualStyleBackColor = true;
        btnIgual.Click += btnIgual_Click;
        // 
        // btnSumar
        // 
        btnSumar.Font = new Font("Segoe UI", 16F);
        btnSumar.Location = new Point(270, 355);
        btnSumar.Name = "btnSumar";
        btnSumar.Size = new Size(75, 75);
        btnSumar.TabIndex = 16;
        btnSumar.Text = "+";
        btnSumar.UseVisualStyleBackColor = true;
        btnSumar.Click += btnSumar_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(360, 500);
        Controls.Add(btnSumar);
        Controls.Add(btnIgual);
        Controls.Add(btn0);
        Controls.Add(btnLimpiar);
        Controls.Add(btnRestar);
        Controls.Add(btn3);
        Controls.Add(btn2);
        Controls.Add(btn1);
        Controls.Add(btnMultiplicar);
        Controls.Add(btn6);
        Controls.Add(btn5);
        Controls.Add(btn4);
        Controls.Add(btnDividir);
        Controls.Add(btn9);
        Controls.Add(btn8);
        Controls.Add(btn7);
        Controls.Add(txtPantalla);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Mi primera calculadora";
        ResumeLayout(false);
        PerformLayout();
    }

    private TextBox txtPantalla;
    private Button btn7;
    private Button btn8;
    private Button btn9;
    private Button btnDividir;
    private Button btn4;
    private Button btn5;
    private Button btn6;
    private Button btnMultiplicar;
    private Button btn1;
    private Button btn2;
    private Button btn3;
    private Button btnRestar;
    private Button btnLimpiar;
    private Button btn0;
    private Button btnIgual;
    private Button btnSumar;
}
