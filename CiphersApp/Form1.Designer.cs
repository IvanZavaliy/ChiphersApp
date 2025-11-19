namespace CiphersApp
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.ExitButton = new System.Windows.Forms.Button();
            this.LanDropDownContainer = new System.Windows.Forms.FlowLayoutPanel();
            this.SelectLanButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.EnButton = new System.Windows.Forms.Button();
            this.UaButton = new System.Windows.Forms.Button();
            this.RuButton = new System.Windows.Forms.Button();
            this.SellectLanTimer = new System.Windows.Forms.Timer(this.components);
            this.CipherDropDownContainer = new System.Windows.Forms.FlowLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.SellectCipherButton = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.CaesarCipherButton = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.ShiftCipherButton = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.PalisadeCipherButton = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.VigenereCipherButton = new System.Windows.Forms.Button();
            this.SellectCipherTimer = new System.Windows.Forms.Timer(this.components);
            this.CaesarCipherContainer = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.CaesarCipherResult = new System.Windows.Forms.TextBox();
            this.CaesarCipherEncryptButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.CaesarCipherInput = new System.Windows.Forms.TextBox();
            this.ShiftCipherContainer = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.ShiftCipherCheckBox = new System.Windows.Forms.CheckedListBox();
            this.label5 = new System.Windows.Forms.Label();
            this.ShiftCipherOffsetInput = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.ShiftCipherOutput = new System.Windows.Forms.TextBox();
            this.ShiftCipherEncryptButton = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.ShiftCipherInput = new System.Windows.Forms.TextBox();
            this.PalisadeCipherContainer = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.PalisadeCipherHeight = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.PalisadeCipherOutput = new System.Windows.Forms.TextBox();
            this.PalisadeCipherEncryptButton = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.PalisadeCipherInput = new System.Windows.Forms.TextBox();
            this.VigenereCipherContainer = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.VigenereCipherCheckBox = new System.Windows.Forms.CheckedListBox();
            this.label7 = new System.Windows.Forms.Label();
            this.VigenereCipherKeyInput = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.VigenereCipherOutput = new System.Windows.Forms.TextBox();
            this.VigenereCipherEncryptButton = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.VigenereCipherInput = new System.Windows.Forms.TextBox();
            this.MetricCipherContainer = new System.Windows.Forms.Panel();
            this.label15 = new System.Windows.Forms.Label();
            this.MetricCipherKeyInput = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.MetricCipherOutput = new System.Windows.Forms.TextBox();
            this.MetricCipherEncryptButton = new System.Windows.Forms.Button();
            this.label17 = new System.Windows.Forms.Label();
            this.MetricCipherInput = new System.Windows.Forms.TextBox();
            this.Panel = new System.Windows.Forms.Panel();
            this.MetricCipherButton = new System.Windows.Forms.Button();
            this.LanDropDownContainer.SuspendLayout();
            this.panel1.SuspendLayout();
            this.CipherDropDownContainer.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.CaesarCipherContainer.SuspendLayout();
            this.ShiftCipherContainer.SuspendLayout();
            this.PalisadeCipherContainer.SuspendLayout();
            this.VigenereCipherContainer.SuspendLayout();
            this.MetricCipherContainer.SuspendLayout();
            this.Panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // ExitButton
            // 
            this.ExitButton.AutoSize = true;
            this.ExitButton.BackColor = System.Drawing.Color.White;
            this.ExitButton.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.ExitButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ExitButton.ForeColor = System.Drawing.Color.Black;
            this.ExitButton.Location = new System.Drawing.Point(12, 12);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.Size = new System.Drawing.Size(90, 40);
            this.ExitButton.TabIndex = 0;
            this.ExitButton.Text = "Exit";
            this.ExitButton.UseVisualStyleBackColor = false;
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // LanDropDownContainer
            // 
            this.LanDropDownContainer.Controls.Add(this.SelectLanButton);
            this.LanDropDownContainer.Controls.Add(this.panel1);
            this.LanDropDownContainer.Controls.Add(this.UaButton);
            this.LanDropDownContainer.Controls.Add(this.RuButton);
            this.LanDropDownContainer.Location = new System.Drawing.Point(588, 12);
            this.LanDropDownContainer.MaximumSize = new System.Drawing.Size(200, 160);
            this.LanDropDownContainer.MinimumSize = new System.Drawing.Size(200, 40);
            this.LanDropDownContainer.Name = "LanDropDownContainer";
            this.LanDropDownContainer.Size = new System.Drawing.Size(200, 40);
            this.LanDropDownContainer.TabIndex = 1;
            // 
            // SelectLanButton
            // 
            this.SelectLanButton.BackColor = System.Drawing.Color.LightGray;
            this.SelectLanButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.SelectLanButton.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.SelectLanButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SelectLanButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SelectLanButton.Image = ((System.Drawing.Image)(resources.GetObject("SelectLanButton.Image")));
            this.SelectLanButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.SelectLanButton.Location = new System.Drawing.Point(0, 0);
            this.SelectLanButton.Margin = new System.Windows.Forms.Padding(0);
            this.SelectLanButton.Name = "SelectLanButton";
            this.SelectLanButton.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.SelectLanButton.Size = new System.Drawing.Size(200, 40);
            this.SelectLanButton.TabIndex = 1;
            this.SelectLanButton.Text = "Sellect language";
            this.SelectLanButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SelectLanButton.UseVisualStyleBackColor = false;
            this.SelectLanButton.Click += new System.EventHandler(this.SelectLanButton_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.EnButton);
            this.panel1.Location = new System.Drawing.Point(0, 40);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 40);
            this.panel1.TabIndex = 0;
            // 
            // EnButton
            // 
            this.EnButton.BackColor = System.Drawing.Color.White;
            this.EnButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.EnButton.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.EnButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.EnButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.EnButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.EnButton.Location = new System.Drawing.Point(0, 0);
            this.EnButton.Margin = new System.Windows.Forms.Padding(0);
            this.EnButton.Name = "EnButton";
            this.EnButton.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.EnButton.Size = new System.Drawing.Size(200, 40);
            this.EnButton.TabIndex = 0;
            this.EnButton.Text = "EN";
            this.EnButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.EnButton.UseVisualStyleBackColor = false;
            this.EnButton.Click += new System.EventHandler(this.EnButton_Click);
            // 
            // UaButton
            // 
            this.UaButton.BackColor = System.Drawing.Color.White;
            this.UaButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.UaButton.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.UaButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.UaButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.UaButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.UaButton.Location = new System.Drawing.Point(0, 80);
            this.UaButton.Margin = new System.Windows.Forms.Padding(0);
            this.UaButton.Name = "UaButton";
            this.UaButton.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.UaButton.Size = new System.Drawing.Size(200, 40);
            this.UaButton.TabIndex = 1;
            this.UaButton.Text = "UA";
            this.UaButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.UaButton.UseVisualStyleBackColor = false;
            this.UaButton.Click += new System.EventHandler(this.UaButton_Click);
            // 
            // RuButton
            // 
            this.RuButton.BackColor = System.Drawing.Color.White;
            this.RuButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.RuButton.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.RuButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RuButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.RuButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.RuButton.Location = new System.Drawing.Point(0, 120);
            this.RuButton.Margin = new System.Windows.Forms.Padding(0);
            this.RuButton.Name = "RuButton";
            this.RuButton.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.RuButton.Size = new System.Drawing.Size(200, 40);
            this.RuButton.TabIndex = 2;
            this.RuButton.Text = "RU";
            this.RuButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.RuButton.UseVisualStyleBackColor = false;
            this.RuButton.Click += new System.EventHandler(this.RuButton_Click);
            // 
            // SellectLanTimer
            // 
            this.SellectLanTimer.Interval = 1;
            this.SellectLanTimer.Tick += new System.EventHandler(this.SellectLanTimer_Tick);
            // 
            // CipherDropDownContainer
            // 
            this.CipherDropDownContainer.Controls.Add(this.panel2);
            this.CipherDropDownContainer.Controls.Add(this.panel3);
            this.CipherDropDownContainer.Controls.Add(this.panel4);
            this.CipherDropDownContainer.Controls.Add(this.panel5);
            this.CipherDropDownContainer.Controls.Add(this.panel6);
            this.CipherDropDownContainer.Controls.Add(this.Panel);
            this.CipherDropDownContainer.Location = new System.Drawing.Point(129, 12);
            this.CipherDropDownContainer.MaximumSize = new System.Drawing.Size(220, 240);
            this.CipherDropDownContainer.MinimumSize = new System.Drawing.Size(220, 40);
            this.CipherDropDownContainer.Name = "CipherDropDownContainer";
            this.CipherDropDownContainer.Size = new System.Drawing.Size(220, 40);
            this.CipherDropDownContainer.TabIndex = 2;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.SellectCipherButton);
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(220, 40);
            this.panel2.TabIndex = 0;
            // 
            // SellectCipherButton
            // 
            this.SellectCipherButton.BackColor = System.Drawing.Color.LightGray;
            this.SellectCipherButton.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.SellectCipherButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SellectCipherButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SellectCipherButton.Image = ((System.Drawing.Image)(resources.GetObject("SellectCipherButton.Image")));
            this.SellectCipherButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.SellectCipherButton.Location = new System.Drawing.Point(0, 0);
            this.SellectCipherButton.Margin = new System.Windows.Forms.Padding(0);
            this.SellectCipherButton.Name = "SellectCipherButton";
            this.SellectCipherButton.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.SellectCipherButton.Size = new System.Drawing.Size(220, 40);
            this.SellectCipherButton.TabIndex = 0;
            this.SellectCipherButton.Text = "Select the type of cipher";
            this.SellectCipherButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SellectCipherButton.UseVisualStyleBackColor = false;
            this.SellectCipherButton.Click += new System.EventHandler(this.SellectCipherButton_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.CaesarCipherButton);
            this.panel3.Location = new System.Drawing.Point(0, 40);
            this.panel3.Margin = new System.Windows.Forms.Padding(0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(220, 40);
            this.panel3.TabIndex = 1;
            // 
            // CaesarCipherButton
            // 
            this.CaesarCipherButton.BackColor = System.Drawing.Color.White;
            this.CaesarCipherButton.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.CaesarCipherButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CaesarCipherButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CaesarCipherButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CaesarCipherButton.Location = new System.Drawing.Point(0, 0);
            this.CaesarCipherButton.Margin = new System.Windows.Forms.Padding(0);
            this.CaesarCipherButton.Name = "CaesarCipherButton";
            this.CaesarCipherButton.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.CaesarCipherButton.Size = new System.Drawing.Size(220, 40);
            this.CaesarCipherButton.TabIndex = 0;
            this.CaesarCipherButton.Text = "Caesar cipher";
            this.CaesarCipherButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.CaesarCipherButton.UseVisualStyleBackColor = false;
            this.CaesarCipherButton.Click += new System.EventHandler(this.CaesarCipherButton_Click);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.ShiftCipherButton);
            this.panel4.Location = new System.Drawing.Point(0, 80);
            this.panel4.Margin = new System.Windows.Forms.Padding(0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(220, 40);
            this.panel4.TabIndex = 2;
            // 
            // ShiftCipherButton
            // 
            this.ShiftCipherButton.BackColor = System.Drawing.Color.White;
            this.ShiftCipherButton.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.ShiftCipherButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ShiftCipherButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ShiftCipherButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ShiftCipherButton.Location = new System.Drawing.Point(0, 0);
            this.ShiftCipherButton.Margin = new System.Windows.Forms.Padding(0);
            this.ShiftCipherButton.Name = "ShiftCipherButton";
            this.ShiftCipherButton.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.ShiftCipherButton.Size = new System.Drawing.Size(220, 40);
            this.ShiftCipherButton.TabIndex = 0;
            this.ShiftCipherButton.Text = "Shift cipher";
            this.ShiftCipherButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ShiftCipherButton.UseVisualStyleBackColor = false;
            this.ShiftCipherButton.Click += new System.EventHandler(this.ShiftCipherButton_Click);
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.PalisadeCipherButton);
            this.panel5.Location = new System.Drawing.Point(0, 120);
            this.panel5.Margin = new System.Windows.Forms.Padding(0);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(220, 40);
            this.panel5.TabIndex = 3;
            // 
            // PalisadeCipherButton
            // 
            this.PalisadeCipherButton.BackColor = System.Drawing.Color.White;
            this.PalisadeCipherButton.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.PalisadeCipherButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PalisadeCipherButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PalisadeCipherButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.PalisadeCipherButton.Location = new System.Drawing.Point(0, 0);
            this.PalisadeCipherButton.Margin = new System.Windows.Forms.Padding(0);
            this.PalisadeCipherButton.Name = "PalisadeCipherButton";
            this.PalisadeCipherButton.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.PalisadeCipherButton.Size = new System.Drawing.Size(220, 40);
            this.PalisadeCipherButton.TabIndex = 0;
            this.PalisadeCipherButton.Text = "Palisade cipher";
            this.PalisadeCipherButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.PalisadeCipherButton.UseVisualStyleBackColor = false;
            this.PalisadeCipherButton.Click += new System.EventHandler(this.PalisadeCipherButton_Click);
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.VigenereCipherButton);
            this.panel6.Location = new System.Drawing.Point(0, 160);
            this.panel6.Margin = new System.Windows.Forms.Padding(0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(220, 40);
            this.panel6.TabIndex = 4;
            // 
            // VigenereCipherButton
            // 
            this.VigenereCipherButton.BackColor = System.Drawing.Color.White;
            this.VigenereCipherButton.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.VigenereCipherButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.VigenereCipherButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.VigenereCipherButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.VigenereCipherButton.Location = new System.Drawing.Point(0, 0);
            this.VigenereCipherButton.Margin = new System.Windows.Forms.Padding(0);
            this.VigenereCipherButton.Name = "VigenereCipherButton";
            this.VigenereCipherButton.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.VigenereCipherButton.Size = new System.Drawing.Size(220, 40);
            this.VigenereCipherButton.TabIndex = 0;
            this.VigenereCipherButton.Text = "Vigenere cipher";
            this.VigenereCipherButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.VigenereCipherButton.UseVisualStyleBackColor = false;
            this.VigenereCipherButton.Click += new System.EventHandler(this.VigenereCipherButton_Click);
            // 
            // SellectCipherTimer
            // 
            this.SellectCipherTimer.Interval = 1;
            this.SellectCipherTimer.Tick += new System.EventHandler(this.SellectCipherTimer_Tick);
            // 
            // CaesarCipherContainer
            // 
            this.CaesarCipherContainer.Controls.Add(this.label2);
            this.CaesarCipherContainer.Controls.Add(this.CaesarCipherResult);
            this.CaesarCipherContainer.Controls.Add(this.CaesarCipherEncryptButton);
            this.CaesarCipherContainer.Controls.Add(this.label1);
            this.CaesarCipherContainer.Controls.Add(this.CaesarCipherInput);
            this.CaesarCipherContainer.Location = new System.Drawing.Point(12, 128);
            this.CaesarCipherContainer.Name = "CaesarCipherContainer";
            this.CaesarCipherContainer.Size = new System.Drawing.Size(450, 310);
            this.CaesarCipherContainer.TabIndex = 3;
            this.CaesarCipherContainer.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(116, 190);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 19);
            this.label2.TabIndex = 4;
            this.label2.Text = "Result";
            // 
            // CaesarCipherResult
            // 
            this.CaesarCipherResult.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CaesarCipherResult.Location = new System.Drawing.Point(180, 190);
            this.CaesarCipherResult.Name = "CaesarCipherResult";
            this.CaesarCipherResult.ReadOnly = true;
            this.CaesarCipherResult.Size = new System.Drawing.Size(250, 26);
            this.CaesarCipherResult.TabIndex = 3;
            // 
            // CaesarCipherEncryptButton
            // 
            this.CaesarCipherEncryptButton.BackColor = System.Drawing.Color.White;
            this.CaesarCipherEncryptButton.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.CaesarCipherEncryptButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CaesarCipherEncryptButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CaesarCipherEncryptButton.Location = new System.Drawing.Point(330, 110);
            this.CaesarCipherEncryptButton.Name = "CaesarCipherEncryptButton";
            this.CaesarCipherEncryptButton.Size = new System.Drawing.Size(100, 40);
            this.CaesarCipherEncryptButton.TabIndex = 2;
            this.CaesarCipherEncryptButton.Text = "Encrypt";
            this.CaesarCipherEncryptButton.UseVisualStyleBackColor = false;
            this.CaesarCipherEncryptButton.Click += new System.EventHandler(this.CaesarCipherEncryptButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(10, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 38);
            this.label1.TabIndex = 1;
            this.label1.Text = "Enter the encryption\r\nsentence";
            // 
            // CaesarCipherInput
            // 
            this.CaesarCipherInput.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CaesarCipherInput.Location = new System.Drawing.Point(180, 50);
            this.CaesarCipherInput.Name = "CaesarCipherInput";
            this.CaesarCipherInput.Size = new System.Drawing.Size(250, 26);
            this.CaesarCipherInput.TabIndex = 0;
            // 
            // ShiftCipherContainer
            // 
            this.ShiftCipherContainer.Controls.Add(this.label6);
            this.ShiftCipherContainer.Controls.Add(this.ShiftCipherCheckBox);
            this.ShiftCipherContainer.Controls.Add(this.label5);
            this.ShiftCipherContainer.Controls.Add(this.ShiftCipherOffsetInput);
            this.ShiftCipherContainer.Controls.Add(this.label3);
            this.ShiftCipherContainer.Controls.Add(this.ShiftCipherOutput);
            this.ShiftCipherContainer.Controls.Add(this.ShiftCipherEncryptButton);
            this.ShiftCipherContainer.Controls.Add(this.label4);
            this.ShiftCipherContainer.Controls.Add(this.ShiftCipherInput);
            this.ShiftCipherContainer.Location = new System.Drawing.Point(12, 128);
            this.ShiftCipherContainer.Name = "ShiftCipherContainer";
            this.ShiftCipherContainer.Size = new System.Drawing.Size(450, 310);
            this.ShiftCipherContainer.TabIndex = 5;
            this.ShiftCipherContainer.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(96, 171);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 38);
            this.label6.TabIndex = 8;
            this.label6.Text = "Enter the\r\ndirection";
            // 
            // ShiftCipherCheckBox
            // 
            this.ShiftCipherCheckBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ShiftCipherCheckBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ShiftCipherCheckBox.CheckOnClick = true;
            this.ShiftCipherCheckBox.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ShiftCipherCheckBox.ForeColor = System.Drawing.Color.White;
            this.ShiftCipherCheckBox.FormattingEnabled = true;
            this.ShiftCipherCheckBox.Items.AddRange(new object[] {
            "Right",
            "Left"});
            this.ShiftCipherCheckBox.Location = new System.Drawing.Point(180, 170);
            this.ShiftCipherCheckBox.Name = "ShiftCipherCheckBox";
            this.ShiftCipherCheckBox.Size = new System.Drawing.Size(77, 42);
            this.ShiftCipherCheckBox.TabIndex = 7;
            this.ShiftCipherCheckBox.SelectedIndexChanged += new System.EventHandler(this.ShiftCipherCheckBox_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(49, 110);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(125, 38);
            this.label5.TabIndex = 6;
            this.label5.Text = "Enter the offset\r\nnumber";
            // 
            // ShiftCipherOffsetInput
            // 
            this.ShiftCipherOffsetInput.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ShiftCipherOffsetInput.Location = new System.Drawing.Point(180, 124);
            this.ShiftCipherOffsetInput.Name = "ShiftCipherOffsetInput";
            this.ShiftCipherOffsetInput.Size = new System.Drawing.Size(115, 26);
            this.ShiftCipherOffsetInput.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(116, 252);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 19);
            this.label3.TabIndex = 4;
            this.label3.Text = "Result";
            // 
            // ShiftCipherOutput
            // 
            this.ShiftCipherOutput.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ShiftCipherOutput.Location = new System.Drawing.Point(180, 252);
            this.ShiftCipherOutput.Name = "ShiftCipherOutput";
            this.ShiftCipherOutput.ReadOnly = true;
            this.ShiftCipherOutput.Size = new System.Drawing.Size(250, 26);
            this.ShiftCipherOutput.TabIndex = 3;
            // 
            // ShiftCipherEncryptButton
            // 
            this.ShiftCipherEncryptButton.BackColor = System.Drawing.Color.White;
            this.ShiftCipherEncryptButton.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.ShiftCipherEncryptButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ShiftCipherEncryptButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ShiftCipherEncryptButton.Location = new System.Drawing.Point(330, 169);
            this.ShiftCipherEncryptButton.Name = "ShiftCipherEncryptButton";
            this.ShiftCipherEncryptButton.Size = new System.Drawing.Size(100, 40);
            this.ShiftCipherEncryptButton.TabIndex = 2;
            this.ShiftCipherEncryptButton.Text = "Encrypt";
            this.ShiftCipherEncryptButton.UseVisualStyleBackColor = false;
            this.ShiftCipherEncryptButton.Click += new System.EventHandler(this.ShiftCipherEncryptButton_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(10, 40);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(164, 38);
            this.label4.TabIndex = 1;
            this.label4.Text = "Enter the encryption\r\nsentence";
            // 
            // ShiftCipherInput
            // 
            this.ShiftCipherInput.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ShiftCipherInput.Location = new System.Drawing.Point(180, 50);
            this.ShiftCipherInput.Name = "ShiftCipherInput";
            this.ShiftCipherInput.Size = new System.Drawing.Size(250, 26);
            this.ShiftCipherInput.TabIndex = 0;
            // 
            // PalisadeCipherContainer
            // 
            this.PalisadeCipherContainer.Controls.Add(this.label8);
            this.PalisadeCipherContainer.Controls.Add(this.PalisadeCipherHeight);
            this.PalisadeCipherContainer.Controls.Add(this.label9);
            this.PalisadeCipherContainer.Controls.Add(this.PalisadeCipherOutput);
            this.PalisadeCipherContainer.Controls.Add(this.PalisadeCipherEncryptButton);
            this.PalisadeCipherContainer.Controls.Add(this.label10);
            this.PalisadeCipherContainer.Controls.Add(this.PalisadeCipherInput);
            this.PalisadeCipherContainer.Location = new System.Drawing.Point(12, 128);
            this.PalisadeCipherContainer.Name = "PalisadeCipherContainer";
            this.PalisadeCipherContainer.Size = new System.Drawing.Size(450, 310);
            this.PalisadeCipherContainer.TabIndex = 9;
            this.PalisadeCipherContainer.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(72, 129);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(102, 19);
            this.label8.TabIndex = 6;
            this.label8.Text = "Enter height";
            // 
            // PalisadeCipherHeight
            // 
            this.PalisadeCipherHeight.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PalisadeCipherHeight.Location = new System.Drawing.Point(180, 124);
            this.PalisadeCipherHeight.Name = "PalisadeCipherHeight";
            this.PalisadeCipherHeight.Size = new System.Drawing.Size(115, 26);
            this.PalisadeCipherHeight.TabIndex = 5;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(116, 252);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(58, 19);
            this.label9.TabIndex = 4;
            this.label9.Text = "Result";
            // 
            // PalisadeCipherOutput
            // 
            this.PalisadeCipherOutput.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PalisadeCipherOutput.Location = new System.Drawing.Point(180, 252);
            this.PalisadeCipherOutput.Name = "PalisadeCipherOutput";
            this.PalisadeCipherOutput.ReadOnly = true;
            this.PalisadeCipherOutput.Size = new System.Drawing.Size(250, 26);
            this.PalisadeCipherOutput.TabIndex = 3;
            // 
            // PalisadeCipherEncryptButton
            // 
            this.PalisadeCipherEncryptButton.BackColor = System.Drawing.Color.White;
            this.PalisadeCipherEncryptButton.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.PalisadeCipherEncryptButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PalisadeCipherEncryptButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PalisadeCipherEncryptButton.Location = new System.Drawing.Point(330, 169);
            this.PalisadeCipherEncryptButton.Name = "PalisadeCipherEncryptButton";
            this.PalisadeCipherEncryptButton.Size = new System.Drawing.Size(100, 40);
            this.PalisadeCipherEncryptButton.TabIndex = 2;
            this.PalisadeCipherEncryptButton.Text = "Encrypt";
            this.PalisadeCipherEncryptButton.UseVisualStyleBackColor = false;
            this.PalisadeCipherEncryptButton.Click += new System.EventHandler(this.PalisadeCipherEncryptButton_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(10, 40);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(164, 38);
            this.label10.TabIndex = 1;
            this.label10.Text = "Enter the encryption\r\nsentence";
            // 
            // PalisadeCipherInput
            // 
            this.PalisadeCipherInput.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PalisadeCipherInput.Location = new System.Drawing.Point(180, 50);
            this.PalisadeCipherInput.Name = "PalisadeCipherInput";
            this.PalisadeCipherInput.Size = new System.Drawing.Size(250, 26);
            this.PalisadeCipherInput.TabIndex = 0;
            // 
            // VigenereCipherContainer
            // 
            this.VigenereCipherContainer.Controls.Add(this.label13);
            this.VigenereCipherContainer.Controls.Add(this.VigenereCipherCheckBox);
            this.VigenereCipherContainer.Controls.Add(this.label7);
            this.VigenereCipherContainer.Controls.Add(this.VigenereCipherKeyInput);
            this.VigenereCipherContainer.Controls.Add(this.label11);
            this.VigenereCipherContainer.Controls.Add(this.VigenereCipherOutput);
            this.VigenereCipherContainer.Controls.Add(this.VigenereCipherEncryptButton);
            this.VigenereCipherContainer.Controls.Add(this.label12);
            this.VigenereCipherContainer.Controls.Add(this.VigenereCipherInput);
            this.VigenereCipherContainer.Location = new System.Drawing.Point(12, 128);
            this.VigenereCipherContainer.Name = "VigenereCipherContainer";
            this.VigenereCipherContainer.Size = new System.Drawing.Size(450, 310);
            this.VigenereCipherContainer.TabIndex = 10;
            this.VigenereCipherContainer.Visible = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.Location = new System.Drawing.Point(86, 171);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(88, 38);
            this.label13.TabIndex = 9;
            this.label13.Text = "Select tipe\r\nof cipher";
            // 
            // VigenereCipherCheckBox
            // 
            this.VigenereCipherCheckBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.VigenereCipherCheckBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.VigenereCipherCheckBox.CheckOnClick = true;
            this.VigenereCipherCheckBox.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.VigenereCipherCheckBox.ForeColor = System.Drawing.Color.White;
            this.VigenereCipherCheckBox.FormattingEnabled = true;
            this.VigenereCipherCheckBox.Items.AddRange(new object[] {
            "Standart",
            "Modified",
            "With auto key"});
            this.VigenereCipherCheckBox.Location = new System.Drawing.Point(180, 169);
            this.VigenereCipherCheckBox.Name = "VigenereCipherCheckBox";
            this.VigenereCipherCheckBox.Size = new System.Drawing.Size(115, 63);
            this.VigenereCipherCheckBox.TabIndex = 8;
            this.VigenereCipherCheckBox.SelectedIndexChanged += new System.EventHandler(this.VigenereCipherCheckBox_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(50, 127);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(124, 19);
            this.label7.TabIndex = 6;
            this.label7.Text = "Enter key word";
            // 
            // VigenereCipherKeyInput
            // 
            this.VigenereCipherKeyInput.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.VigenereCipherKeyInput.Location = new System.Drawing.Point(180, 124);
            this.VigenereCipherKeyInput.Name = "VigenereCipherKeyInput";
            this.VigenereCipherKeyInput.Size = new System.Drawing.Size(115, 26);
            this.VigenereCipherKeyInput.TabIndex = 5;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(116, 252);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(58, 19);
            this.label11.TabIndex = 4;
            this.label11.Text = "Result";
            // 
            // VigenereCipherOutput
            // 
            this.VigenereCipherOutput.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.VigenereCipherOutput.Location = new System.Drawing.Point(180, 252);
            this.VigenereCipherOutput.Name = "VigenereCipherOutput";
            this.VigenereCipherOutput.ReadOnly = true;
            this.VigenereCipherOutput.Size = new System.Drawing.Size(250, 26);
            this.VigenereCipherOutput.TabIndex = 3;
            // 
            // VigenereCipherEncryptButton
            // 
            this.VigenereCipherEncryptButton.BackColor = System.Drawing.Color.White;
            this.VigenereCipherEncryptButton.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.VigenereCipherEncryptButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.VigenereCipherEncryptButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.VigenereCipherEncryptButton.Location = new System.Drawing.Point(330, 169);
            this.VigenereCipherEncryptButton.Name = "VigenereCipherEncryptButton";
            this.VigenereCipherEncryptButton.Size = new System.Drawing.Size(100, 40);
            this.VigenereCipherEncryptButton.TabIndex = 2;
            this.VigenereCipherEncryptButton.Text = "Encrypt";
            this.VigenereCipherEncryptButton.UseVisualStyleBackColor = false;
            this.VigenereCipherEncryptButton.Click += new System.EventHandler(this.VigenereCipherEncryptButton_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(10, 40);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(164, 38);
            this.label12.TabIndex = 1;
            this.label12.Text = "Enter the encryption\r\nsentence";
            // 
            // VigenereCipherInput
            // 
            this.VigenereCipherInput.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.VigenereCipherInput.Location = new System.Drawing.Point(180, 50);
            this.VigenereCipherInput.Name = "VigenereCipherInput";
            this.VigenereCipherInput.Size = new System.Drawing.Size(250, 26);
            this.VigenereCipherInput.TabIndex = 0;
            // 
            // MetricCipherContainer
            // 
            this.MetricCipherContainer.Controls.Add(this.label15);
            this.MetricCipherContainer.Controls.Add(this.MetricCipherKeyInput);
            this.MetricCipherContainer.Controls.Add(this.label16);
            this.MetricCipherContainer.Controls.Add(this.MetricCipherOutput);
            this.MetricCipherContainer.Controls.Add(this.MetricCipherEncryptButton);
            this.MetricCipherContainer.Controls.Add(this.label17);
            this.MetricCipherContainer.Controls.Add(this.MetricCipherInput);
            this.MetricCipherContainer.Location = new System.Drawing.Point(12, 128);
            this.MetricCipherContainer.Name = "MetricCipherContainer";
            this.MetricCipherContainer.Size = new System.Drawing.Size(450, 310);
            this.MetricCipherContainer.TabIndex = 11;
            this.MetricCipherContainer.Visible = false;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label15.ForeColor = System.Drawing.Color.White;
            this.label15.Location = new System.Drawing.Point(50, 127);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(124, 19);
            this.label15.TabIndex = 6;
            this.label15.Text = "Enter key word";
            // 
            // MetricCipherKeyInput
            // 
            this.MetricCipherKeyInput.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MetricCipherKeyInput.Location = new System.Drawing.Point(180, 124);
            this.MetricCipherKeyInput.Name = "MetricCipherKeyInput";
            this.MetricCipherKeyInput.Size = new System.Drawing.Size(115, 26);
            this.MetricCipherKeyInput.TabIndex = 5;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label16.ForeColor = System.Drawing.Color.White;
            this.label16.Location = new System.Drawing.Point(116, 252);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(58, 19);
            this.label16.TabIndex = 4;
            this.label16.Text = "Result";
            // 
            // MetricCipherOutput
            // 
            this.MetricCipherOutput.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MetricCipherOutput.Location = new System.Drawing.Point(180, 252);
            this.MetricCipherOutput.Name = "MetricCipherOutput";
            this.MetricCipherOutput.ReadOnly = true;
            this.MetricCipherOutput.Size = new System.Drawing.Size(250, 26);
            this.MetricCipherOutput.TabIndex = 3;
            // 
            // MetricCipherEncryptButton
            // 
            this.MetricCipherEncryptButton.BackColor = System.Drawing.Color.White;
            this.MetricCipherEncryptButton.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.MetricCipherEncryptButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MetricCipherEncryptButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MetricCipherEncryptButton.Location = new System.Drawing.Point(330, 169);
            this.MetricCipherEncryptButton.Name = "MetricCipherEncryptButton";
            this.MetricCipherEncryptButton.Size = new System.Drawing.Size(100, 40);
            this.MetricCipherEncryptButton.TabIndex = 2;
            this.MetricCipherEncryptButton.Text = "Encrypt";
            this.MetricCipherEncryptButton.UseVisualStyleBackColor = false;
            this.MetricCipherEncryptButton.Click += new System.EventHandler(this.MetricCipherEncryptButton_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label17.ForeColor = System.Drawing.Color.White;
            this.label17.Location = new System.Drawing.Point(10, 40);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(164, 38);
            this.label17.TabIndex = 1;
            this.label17.Text = "Enter the encryption\r\nsentence";
            // 
            // MetricCipherInput
            // 
            this.MetricCipherInput.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MetricCipherInput.Location = new System.Drawing.Point(180, 50);
            this.MetricCipherInput.Name = "MetricCipherInput";
            this.MetricCipherInput.Size = new System.Drawing.Size(250, 26);
            this.MetricCipherInput.TabIndex = 0;
            // 
            // Panel
            // 
            this.Panel.Controls.Add(this.MetricCipherButton);
            this.Panel.Location = new System.Drawing.Point(0, 200);
            this.Panel.Margin = new System.Windows.Forms.Padding(0);
            this.Panel.Name = "Panel";
            this.Panel.Size = new System.Drawing.Size(220, 40);
            this.Panel.TabIndex = 5;
            // 
            // MetricCipherButton
            // 
            this.MetricCipherButton.BackColor = System.Drawing.Color.White;
            this.MetricCipherButton.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.MetricCipherButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MetricCipherButton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MetricCipherButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.MetricCipherButton.Location = new System.Drawing.Point(0, 0);
            this.MetricCipherButton.Margin = new System.Windows.Forms.Padding(0);
            this.MetricCipherButton.Name = "MetricCipherButton";
            this.MetricCipherButton.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.MetricCipherButton.Size = new System.Drawing.Size(220, 40);
            this.MetricCipherButton.TabIndex = 0;
            this.MetricCipherButton.Text = "Metric Cipher";
            this.MetricCipherButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.MetricCipherButton.UseVisualStyleBackColor = false;
            this.MetricCipherButton.Click += new System.EventHandler(this.MetricCipherButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.CipherDropDownContainer);
            this.Controls.Add(this.MetricCipherContainer);
            this.Controls.Add(this.VigenereCipherContainer);
            this.Controls.Add(this.ShiftCipherContainer);
            this.Controls.Add(this.LanDropDownContainer);
            this.Controls.Add(this.CaesarCipherContainer);
            this.Controls.Add(this.ExitButton);
            this.Controls.Add(this.PalisadeCipherContainer);
            this.ForeColor = System.Drawing.Color.Black;
            this.MaximumSize = new System.Drawing.Size(816, 489);
            this.MinimumSize = new System.Drawing.Size(816, 489);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ciphers";
            this.LanDropDownContainer.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.CipherDropDownContainer.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.CaesarCipherContainer.ResumeLayout(false);
            this.CaesarCipherContainer.PerformLayout();
            this.ShiftCipherContainer.ResumeLayout(false);
            this.ShiftCipherContainer.PerformLayout();
            this.PalisadeCipherContainer.ResumeLayout(false);
            this.PalisadeCipherContainer.PerformLayout();
            this.VigenereCipherContainer.ResumeLayout(false);
            this.VigenereCipherContainer.PerformLayout();
            this.MetricCipherContainer.ResumeLayout(false);
            this.MetricCipherContainer.PerformLayout();
            this.Panel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button ExitButton;
        private System.Windows.Forms.FlowLayoutPanel LanDropDownContainer;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button EnButton;
        private System.Windows.Forms.Button SelectLanButton;
        private System.Windows.Forms.Button UaButton;
        private System.Windows.Forms.Button RuButton;
        private System.Windows.Forms.Timer SellectLanTimer;
        private System.Windows.Forms.FlowLayoutPanel CipherDropDownContainer;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button SellectCipherButton;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button CaesarCipherButton;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Timer SellectCipherTimer;
        private System.Windows.Forms.Panel CaesarCipherContainer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button CaesarCipherEncryptButton;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox CaesarCipherResult;
        public System.Windows.Forms.TextBox CaesarCipherInput;
        private System.Windows.Forms.Panel ShiftCipherContainer;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox ShiftCipherOutput;
        private System.Windows.Forms.Button ShiftCipherEncryptButton;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.TextBox ShiftCipherInput;
        public System.Windows.Forms.TextBox ShiftCipherOffsetInput;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckedListBox ShiftCipherCheckBox;
        private System.Windows.Forms.Label label6;
        internal System.Windows.Forms.Button ShiftCipherButton;
        private System.Windows.Forms.Panel PalisadeCipherContainer;
        private System.Windows.Forms.Label label8;
        public System.Windows.Forms.TextBox PalisadeCipherHeight;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox PalisadeCipherOutput;
        private System.Windows.Forms.Button PalisadeCipherEncryptButton;
        private System.Windows.Forms.Label label10;
        public System.Windows.Forms.TextBox PalisadeCipherInput;
        private System.Windows.Forms.Panel panel5;
        internal System.Windows.Forms.Button PalisadeCipherButton;
        private System.Windows.Forms.Panel VigenereCipherContainer;
        private System.Windows.Forms.Label label7;
        public System.Windows.Forms.TextBox VigenereCipherKeyInput;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox VigenereCipherOutput;
        private System.Windows.Forms.Button VigenereCipherEncryptButton;
        private System.Windows.Forms.Label label12;
        public System.Windows.Forms.TextBox VigenereCipherInput;
        private System.Windows.Forms.Panel panel6;
        internal System.Windows.Forms.Button VigenereCipherButton;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.CheckedListBox VigenereCipherCheckBox;
        private System.Windows.Forms.Panel MetricCipherContainer;
        private System.Windows.Forms.Label label15;
        public System.Windows.Forms.TextBox MetricCipherKeyInput;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox MetricCipherOutput;
        private System.Windows.Forms.Button MetricCipherEncryptButton;
        private System.Windows.Forms.Label label17;
        public System.Windows.Forms.TextBox MetricCipherInput;
        private System.Windows.Forms.Panel Panel;
        internal System.Windows.Forms.Button MetricCipherButton;
    }
}

