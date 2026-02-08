namespace lab4CP26_omelenko;

partial class CustomForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        label1 = new Label();
        button3 = new Button();
        panel1 = new Panel();
        SuspendLayout();
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Segoe UI", 12F);
        label1.ForeColor = SystemColors.Control;
        label1.Location = new Point(12, 13);
        label1.Name = "label1";
        label1.Size = new Size(101, 21);
        label1.TabIndex = 8;
        label1.Text = "CustomForm";
        // 
        // button3
        // 
        button3.BackColor = Color.Transparent;
        button3.BackgroundImageLayout = ImageLayout.None;
        button3.FlatAppearance.BorderSize = 0;
        button3.FlatAppearance.MouseDownBackColor = Color.Purple;
        button3.FlatAppearance.MouseOverBackColor = Color.Purple;
        button3.FlatStyle = FlatStyle.Flat;
        button3.Font = new Font("Segoe UI", 12F);
        button3.ForeColor = SystemColors.Control;
        button3.Location = new Point(968, 9);
        button3.Name = "button3";
        button3.Size = new Size(28, 31);
        button3.TabIndex = 9;
        button3.Text = "X";
        button3.UseVisualStyleBackColor = false;
        button3.Click += CloseButton_Click;
        // 
        // panel1
        // 
        panel1.BackColor = Color.LightBlue;
        panel1.Location = new Point(4, 46);
        panel1.Name = "panel1";
        panel1.Size = new Size(1000, 750);
        panel1.TabIndex = 10;
        // 
        // CustomForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.DodgerBlue;
        ClientSize = new Size(1008, 800);
        Controls.Add(panel1);
        Controls.Add(button3);
        Controls.Add(label1);
        FormBorderStyle = FormBorderStyle.None;
        Name = "CustomForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "CustomForm";
        MouseDown += CustomForm_MouseDown;
        MouseMove += CustomForm_MouseMove;
        MouseUp += CustomForm_MouseUp;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    protected Label label1;
    protected Button button3;
    protected Panel panel1;
}