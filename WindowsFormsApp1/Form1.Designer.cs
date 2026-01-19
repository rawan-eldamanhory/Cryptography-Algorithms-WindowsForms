namespace WindowsFormsApp1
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
            this.Title = new System.Windows.Forms.Label();
            this.plaintxt = new System.Windows.Forms.Label();
            this.encryptedtxt = new System.Windows.Forms.Label();
            this.decryptedtxt = new System.Windows.Forms.Label();
            this.txtPlaintext = new System.Windows.Forms.TextBox();
            this.RSA_txtEncrypted = new System.Windows.Forms.TextBox();
            this.DES_txtEncrypted = new System.Windows.Forms.TextBox();
            this.AES_txtEncrypted = new System.Windows.Forms.TextBox();
            this.DH_txtEncrypted = new System.Windows.Forms.TextBox();
            this.MD5_txtEncrypted = new System.Windows.Forms.TextBox();
            this.MD5_txtDecrypted = new System.Windows.Forms.TextBox();
            this.DH_txtDecrypted = new System.Windows.Forms.TextBox();
            this.AES_txtDecrypted = new System.Windows.Forms.TextBox();
            this.DES_txtDecrypted = new System.Windows.Forms.TextBox();
            this.RSA_txtDecrypted = new System.Windows.Forms.TextBox();
            this.RSA_btnEncrypt = new System.Windows.Forms.Button();
            this.RSA_btnDecrypt = new System.Windows.Forms.Button();
            this.DES = new System.Windows.Forms.Label();
            this.AES = new System.Windows.Forms.Label();
            this.DiffieHellman = new System.Windows.Forms.Label();
            this.MD5 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.DES_btnEncrypt = new System.Windows.Forms.Button();
            this.AES_btnEncrypt = new System.Windows.Forms.Button();
            this.DH_btnEncrypt = new System.Windows.Forms.Button();
            this.MD5_btnEncrypt = new System.Windows.Forms.Button();
            this.DES_btnDecrypt = new System.Windows.Forms.Button();
            this.AES_btnDecrypt = new System.Windows.Forms.Button();
            this.DH_btnDecrypt = new System.Windows.Forms.Button();
            this.MD5_btnDecrypt = new System.Windows.Forms.Button();
            this.RSA_label = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Title
            // 
            this.Title.AutoSize = true;
            this.Title.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Title.ForeColor = System.Drawing.Color.DarkCyan;
            this.Title.Location = new System.Drawing.Point(437, 48);
            this.Title.Name = "Title";
            this.Title.Size = new System.Drawing.Size(353, 38);
            this.Title.TabIndex = 39;
            this.Title.Text = "Cryptography Algorithms";
            // 
            // plaintxt
            // 
            this.plaintxt.AutoSize = true;
            this.plaintxt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.plaintxt.ForeColor = System.Drawing.Color.DarkCyan;
            this.plaintxt.Location = new System.Drawing.Point(396, 162);
            this.plaintxt.Name = "plaintxt";
            this.plaintxt.Size = new System.Drawing.Size(122, 28);
            this.plaintxt.TabIndex = 40;
            this.plaintxt.Text = "Plain Text : ";
            // 
            // encryptedtxt
            // 
            this.encryptedtxt.AutoSize = true;
            this.encryptedtxt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.encryptedtxt.ForeColor = System.Drawing.Color.DarkCyan;
            this.encryptedtxt.Location = new System.Drawing.Point(51, 442);
            this.encryptedtxt.Name = "encryptedtxt";
            this.encryptedtxt.Size = new System.Drawing.Size(165, 28);
            this.encryptedtxt.TabIndex = 41;
            this.encryptedtxt.Text = "Encrypted Text :";
            // 
            // decryptedtxt
            // 
            this.decryptedtxt.AutoSize = true;
            this.decryptedtxt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.decryptedtxt.ForeColor = System.Drawing.Color.DarkCyan;
            this.decryptedtxt.Location = new System.Drawing.Point(48, 613);
            this.decryptedtxt.Name = "decryptedtxt";
            this.decryptedtxt.Size = new System.Drawing.Size(168, 28);
            this.decryptedtxt.TabIndex = 42;
            this.decryptedtxt.Text = "Decrypted Text :";
            // 
            // txtPlaintext
            // 
            this.txtPlaintext.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPlaintext.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.txtPlaintext.Location = new System.Drawing.Point(524, 162);
            this.txtPlaintext.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPlaintext.Name = "txtPlaintext";
            this.txtPlaintext.Size = new System.Drawing.Size(307, 34);
            this.txtPlaintext.TabIndex = 43;
            // 
            // RSA_txtEncrypted
            // 
            this.RSA_txtEncrypted.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RSA_txtEncrypted.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.RSA_txtEncrypted.Location = new System.Drawing.Point(241, 448);
            this.RSA_txtEncrypted.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.RSA_txtEncrypted.Name = "RSA_txtEncrypted";
            this.RSA_txtEncrypted.Size = new System.Drawing.Size(165, 34);
            this.RSA_txtEncrypted.TabIndex = 44;
            // 
            // DES_txtEncrypted
            // 
            this.DES_txtEncrypted.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DES_txtEncrypted.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.DES_txtEncrypted.Location = new System.Drawing.Point(445, 448);
            this.DES_txtEncrypted.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DES_txtEncrypted.Name = "DES_txtEncrypted";
            this.DES_txtEncrypted.Size = new System.Drawing.Size(165, 34);
            this.DES_txtEncrypted.TabIndex = 45;
            // 
            // AES_txtEncrypted
            // 
            this.AES_txtEncrypted.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AES_txtEncrypted.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.AES_txtEncrypted.Location = new System.Drawing.Point(653, 448);
            this.AES_txtEncrypted.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.AES_txtEncrypted.Name = "AES_txtEncrypted";
            this.AES_txtEncrypted.Size = new System.Drawing.Size(165, 34);
            this.AES_txtEncrypted.TabIndex = 46;
            // 
            // DH_txtEncrypted
            // 
            this.DH_txtEncrypted.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DH_txtEncrypted.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.DH_txtEncrypted.Location = new System.Drawing.Point(855, 449);
            this.DH_txtEncrypted.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DH_txtEncrypted.Name = "DH_txtEncrypted";
            this.DH_txtEncrypted.Size = new System.Drawing.Size(165, 34);
            this.DH_txtEncrypted.TabIndex = 47;
            // 
            // MD5_txtEncrypted
            // 
            this.MD5_txtEncrypted.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MD5_txtEncrypted.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.MD5_txtEncrypted.Location = new System.Drawing.Point(1045, 448);
            this.MD5_txtEncrypted.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MD5_txtEncrypted.Name = "MD5_txtEncrypted";
            this.MD5_txtEncrypted.Size = new System.Drawing.Size(165, 34);
            this.MD5_txtEncrypted.TabIndex = 48;
            // 
            // MD5_txtDecrypted
            // 
            this.MD5_txtDecrypted.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MD5_txtDecrypted.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.MD5_txtDecrypted.Location = new System.Drawing.Point(1045, 620);
            this.MD5_txtDecrypted.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MD5_txtDecrypted.Name = "MD5_txtDecrypted";
            this.MD5_txtDecrypted.Size = new System.Drawing.Size(165, 34);
            this.MD5_txtDecrypted.TabIndex = 53;
            // 
            // DH_txtDecrypted
            // 
            this.DH_txtDecrypted.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DH_txtDecrypted.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.DH_txtDecrypted.Location = new System.Drawing.Point(855, 622);
            this.DH_txtDecrypted.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DH_txtDecrypted.Name = "DH_txtDecrypted";
            this.DH_txtDecrypted.Size = new System.Drawing.Size(165, 34);
            this.DH_txtDecrypted.TabIndex = 52;
            // 
            // AES_txtDecrypted
            // 
            this.AES_txtDecrypted.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AES_txtDecrypted.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.AES_txtDecrypted.Location = new System.Drawing.Point(653, 620);
            this.AES_txtDecrypted.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.AES_txtDecrypted.Name = "AES_txtDecrypted";
            this.AES_txtDecrypted.Size = new System.Drawing.Size(165, 34);
            this.AES_txtDecrypted.TabIndex = 51;
            // 
            // DES_txtDecrypted
            // 
            this.DES_txtDecrypted.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DES_txtDecrypted.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.DES_txtDecrypted.Location = new System.Drawing.Point(445, 620);
            this.DES_txtDecrypted.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DES_txtDecrypted.Name = "DES_txtDecrypted";
            this.DES_txtDecrypted.Size = new System.Drawing.Size(165, 34);
            this.DES_txtDecrypted.TabIndex = 50;
            // 
            // RSA_txtDecrypted
            // 
            this.RSA_txtDecrypted.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RSA_txtDecrypted.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.RSA_txtDecrypted.Location = new System.Drawing.Point(241, 620);
            this.RSA_txtDecrypted.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.RSA_txtDecrypted.Name = "RSA_txtDecrypted";
            this.RSA_txtDecrypted.Size = new System.Drawing.Size(165, 34);
            this.RSA_txtDecrypted.TabIndex = 49;
            // 
            // RSA_btnEncrypt
            // 
            this.RSA_btnEncrypt.BackColor = System.Drawing.Color.LightSeaGreen;
            this.RSA_btnEncrypt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.RSA_btnEncrypt.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.RSA_btnEncrypt.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.RSA_btnEncrypt.Location = new System.Drawing.Point(275, 361);
            this.RSA_btnEncrypt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.RSA_btnEncrypt.Name = "RSA_btnEncrypt";
            this.RSA_btnEncrypt.Size = new System.Drawing.Size(99, 48);
            this.RSA_btnEncrypt.TabIndex = 54;
            this.RSA_btnEncrypt.Text = "Encrypt";
            this.RSA_btnEncrypt.UseVisualStyleBackColor = false;
            this.RSA_btnEncrypt.Click += new System.EventHandler(this.RSA_btnEncrypt_Click);
            // 
            // RSA_btnDecrypt
            // 
            this.RSA_btnDecrypt.BackColor = System.Drawing.Color.LightSeaGreen;
            this.RSA_btnDecrypt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.RSA_btnDecrypt.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.RSA_btnDecrypt.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.RSA_btnDecrypt.Location = new System.Drawing.Point(275, 528);
            this.RSA_btnDecrypt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.RSA_btnDecrypt.Name = "RSA_btnDecrypt";
            this.RSA_btnDecrypt.Size = new System.Drawing.Size(99, 48);
            this.RSA_btnDecrypt.TabIndex = 55;
            this.RSA_btnDecrypt.Text = "Decrypt";
            this.RSA_btnDecrypt.UseVisualStyleBackColor = false;
            this.RSA_btnDecrypt.Click += new System.EventHandler(this.RSA_btnDecrypt_Click);
            // 
            // DES
            // 
            this.DES.AutoSize = true;
            this.DES.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DES.ForeColor = System.Drawing.Color.DarkCyan;
            this.DES.Location = new System.Drawing.Point(503, 292);
            this.DES.Name = "DES";
            this.DES.Size = new System.Drawing.Size(49, 28);
            this.DES.TabIndex = 57;
            this.DES.Text = "DES";
            // 
            // AES
            // 
            this.AES.AutoSize = true;
            this.AES.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AES.ForeColor = System.Drawing.Color.DarkCyan;
            this.AES.Location = new System.Drawing.Point(709, 292);
            this.AES.Name = "AES";
            this.AES.Size = new System.Drawing.Size(48, 28);
            this.AES.TabIndex = 58;
            this.AES.Text = "AES";
            // 
            // DiffieHellman
            // 
            this.DiffieHellman.AutoSize = true;
            this.DiffieHellman.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DiffieHellman.ForeColor = System.Drawing.Color.DarkCyan;
            this.DiffieHellman.Location = new System.Drawing.Point(867, 292);
            this.DiffieHellman.Name = "DiffieHellman";
            this.DiffieHellman.Size = new System.Drawing.Size(153, 28);
            this.DiffieHellman.TabIndex = 59;
            this.DiffieHellman.Text = "Diffie-Hellman";
            // 
            // MD5
            // 
            this.MD5.AutoSize = true;
            this.MD5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MD5.ForeColor = System.Drawing.Color.DarkCyan;
            this.MD5.Location = new System.Drawing.Point(1100, 292);
            this.MD5.Name = "MD5";
            this.MD5.Size = new System.Drawing.Size(58, 28);
            this.MD5.TabIndex = 60;
            this.MD5.Text = "MD5";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkCyan;
            this.panel1.Location = new System.Drawing.Point(301, 322);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(47, 5);
            this.panel1.TabIndex = 61;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DarkCyan;
            this.panel2.Location = new System.Drawing.Point(505, 322);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(47, 5);
            this.panel2.TabIndex = 62;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.DarkCyan;
            this.panel3.Location = new System.Drawing.Point(711, 322);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(47, 5);
            this.panel3.TabIndex = 63;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.DarkCyan;
            this.panel4.Location = new System.Drawing.Point(872, 322);
            this.panel4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(149, 5);
            this.panel4.TabIndex = 62;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.DarkCyan;
            this.panel5.Location = new System.Drawing.Point(1105, 322);
            this.panel5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(47, 5);
            this.panel5.TabIndex = 64;
            // 
            // DES_btnEncrypt
            // 
            this.DES_btnEncrypt.BackColor = System.Drawing.Color.LightSeaGreen;
            this.DES_btnEncrypt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.DES_btnEncrypt.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.DES_btnEncrypt.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.DES_btnEncrypt.Location = new System.Drawing.Point(477, 361);
            this.DES_btnEncrypt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DES_btnEncrypt.Name = "DES_btnEncrypt";
            this.DES_btnEncrypt.Size = new System.Drawing.Size(99, 48);
            this.DES_btnEncrypt.TabIndex = 65;
            this.DES_btnEncrypt.Text = "Encrypt";
            this.DES_btnEncrypt.UseVisualStyleBackColor = false;
            this.DES_btnEncrypt.Click += new System.EventHandler(this.DES_btnEncrypt_Click);
            // 
            // AES_btnEncrypt
            // 
            this.AES_btnEncrypt.BackColor = System.Drawing.Color.LightSeaGreen;
            this.AES_btnEncrypt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.AES_btnEncrypt.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.AES_btnEncrypt.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.AES_btnEncrypt.Location = new System.Drawing.Point(693, 361);
            this.AES_btnEncrypt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.AES_btnEncrypt.Name = "AES_btnEncrypt";
            this.AES_btnEncrypt.Size = new System.Drawing.Size(99, 48);
            this.AES_btnEncrypt.TabIndex = 66;
            this.AES_btnEncrypt.Text = "Encrypt";
            this.AES_btnEncrypt.UseVisualStyleBackColor = false;
            this.AES_btnEncrypt.Click += new System.EventHandler(this.AES_btnEncrypt_Click);
            // 
            // DH_btnEncrypt
            // 
            this.DH_btnEncrypt.BackColor = System.Drawing.Color.LightSeaGreen;
            this.DH_btnEncrypt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.DH_btnEncrypt.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.DH_btnEncrypt.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.DH_btnEncrypt.Location = new System.Drawing.Point(891, 361);
            this.DH_btnEncrypt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DH_btnEncrypt.Name = "DH_btnEncrypt";
            this.DH_btnEncrypt.Size = new System.Drawing.Size(99, 48);
            this.DH_btnEncrypt.TabIndex = 67;
            this.DH_btnEncrypt.Text = "Encrypt";
            this.DH_btnEncrypt.UseVisualStyleBackColor = false;
            this.DH_btnEncrypt.Click += new System.EventHandler(this.DH_btnEncrypt_Click);
            // 
            // MD5_btnEncrypt
            // 
            this.MD5_btnEncrypt.BackColor = System.Drawing.Color.LightSeaGreen;
            this.MD5_btnEncrypt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.MD5_btnEncrypt.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.MD5_btnEncrypt.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.MD5_btnEncrypt.Location = new System.Drawing.Point(1075, 361);
            this.MD5_btnEncrypt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MD5_btnEncrypt.Name = "MD5_btnEncrypt";
            this.MD5_btnEncrypt.Size = new System.Drawing.Size(99, 48);
            this.MD5_btnEncrypt.TabIndex = 68;
            this.MD5_btnEncrypt.Text = "Encrypt";
            this.MD5_btnEncrypt.UseVisualStyleBackColor = false;
            this.MD5_btnEncrypt.Click += new System.EventHandler(this.MD5_btnEncrypt_Click);
            // 
            // DES_btnDecrypt
            // 
            this.DES_btnDecrypt.BackColor = System.Drawing.Color.LightSeaGreen;
            this.DES_btnDecrypt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.DES_btnDecrypt.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.DES_btnDecrypt.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.DES_btnDecrypt.Location = new System.Drawing.Point(477, 528);
            this.DES_btnDecrypt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DES_btnDecrypt.Name = "DES_btnDecrypt";
            this.DES_btnDecrypt.Size = new System.Drawing.Size(99, 48);
            this.DES_btnDecrypt.TabIndex = 69;
            this.DES_btnDecrypt.Text = "Decrypt";
            this.DES_btnDecrypt.UseVisualStyleBackColor = false;
            this.DES_btnDecrypt.Click += new System.EventHandler(this.DES_btnDecrypt_Click);
            // 
            // AES_btnDecrypt
            // 
            this.AES_btnDecrypt.BackColor = System.Drawing.Color.LightSeaGreen;
            this.AES_btnDecrypt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.AES_btnDecrypt.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.AES_btnDecrypt.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.AES_btnDecrypt.Location = new System.Drawing.Point(693, 528);
            this.AES_btnDecrypt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.AES_btnDecrypt.Name = "AES_btnDecrypt";
            this.AES_btnDecrypt.Size = new System.Drawing.Size(99, 48);
            this.AES_btnDecrypt.TabIndex = 70;
            this.AES_btnDecrypt.Text = "Decrypt";
            this.AES_btnDecrypt.UseVisualStyleBackColor = false;
            this.AES_btnDecrypt.Click += new System.EventHandler(this.AES_btnDecrypt_Click);
            // 
            // DH_btnDecrypt
            // 
            this.DH_btnDecrypt.BackColor = System.Drawing.Color.LightSeaGreen;
            this.DH_btnDecrypt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.DH_btnDecrypt.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.DH_btnDecrypt.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.DH_btnDecrypt.Location = new System.Drawing.Point(891, 528);
            this.DH_btnDecrypt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DH_btnDecrypt.Name = "DH_btnDecrypt";
            this.DH_btnDecrypt.Size = new System.Drawing.Size(99, 48);
            this.DH_btnDecrypt.TabIndex = 71;
            this.DH_btnDecrypt.Text = "Decrypt";
            this.DH_btnDecrypt.UseVisualStyleBackColor = false;
            this.DH_btnDecrypt.Click += new System.EventHandler(this.DH_btnDecrypt_Click);
            // 
            // MD5_btnDecrypt
            // 
            this.MD5_btnDecrypt.BackColor = System.Drawing.Color.LightSeaGreen;
            this.MD5_btnDecrypt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.MD5_btnDecrypt.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold);
            this.MD5_btnDecrypt.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.MD5_btnDecrypt.Location = new System.Drawing.Point(1075, 528);
            this.MD5_btnDecrypt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MD5_btnDecrypt.Name = "MD5_btnDecrypt";
            this.MD5_btnDecrypt.Size = new System.Drawing.Size(99, 48);
            this.MD5_btnDecrypt.TabIndex = 72;
            this.MD5_btnDecrypt.Text = "Decrypt";
            this.MD5_btnDecrypt.UseVisualStyleBackColor = false;
            this.MD5_btnDecrypt.Click += new System.EventHandler(this.MD5_btnDecrypt_Click);
            // 
            // RSA_label
            // 
            this.RSA_label.AutoSize = true;
            this.RSA_label.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RSA_label.ForeColor = System.Drawing.Color.DarkCyan;
            this.RSA_label.Location = new System.Drawing.Point(296, 292);
            this.RSA_label.Name = "RSA_label";
            this.RSA_label.Size = new System.Drawing.Size(50, 28);
            this.RSA_label.TabIndex = 73;
            this.RSA_label.Text = "RSA";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1244, 709);
            this.Controls.Add(this.RSA_label);
            this.Controls.Add(this.MD5_btnDecrypt);
            this.Controls.Add(this.DH_btnDecrypt);
            this.Controls.Add(this.AES_btnDecrypt);
            this.Controls.Add(this.DES_btnDecrypt);
            this.Controls.Add(this.MD5_btnEncrypt);
            this.Controls.Add(this.DH_btnEncrypt);
            this.Controls.Add(this.AES_btnEncrypt);
            this.Controls.Add(this.DES_btnEncrypt);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.MD5);
            this.Controls.Add(this.DiffieHellman);
            this.Controls.Add(this.AES);
            this.Controls.Add(this.DES);
            this.Controls.Add(this.RSA_btnDecrypt);
            this.Controls.Add(this.RSA_btnEncrypt);
            this.Controls.Add(this.MD5_txtDecrypted);
            this.Controls.Add(this.DH_txtDecrypted);
            this.Controls.Add(this.AES_txtDecrypted);
            this.Controls.Add(this.DES_txtDecrypted);
            this.Controls.Add(this.RSA_txtDecrypted);
            this.Controls.Add(this.MD5_txtEncrypted);
            this.Controls.Add(this.DH_txtEncrypted);
            this.Controls.Add(this.AES_txtEncrypted);
            this.Controls.Add(this.DES_txtEncrypted);
            this.Controls.Add(this.RSA_txtEncrypted);
            this.Controls.Add(this.txtPlaintext);
            this.Controls.Add(this.decryptedtxt);
            this.Controls.Add(this.encryptedtxt);
            this.Controls.Add(this.plaintxt);
            this.Controls.Add(this.Title);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Title;
        private System.Windows.Forms.Label plaintxt;
        private System.Windows.Forms.Label encryptedtxt;
        private System.Windows.Forms.Label decryptedtxt;
        private System.Windows.Forms.TextBox txtPlaintext;
        private System.Windows.Forms.TextBox RSA_txtEncrypted;
        private System.Windows.Forms.TextBox DES_txtEncrypted;
        private System.Windows.Forms.TextBox AES_txtEncrypted;
        private System.Windows.Forms.TextBox DH_txtEncrypted;
        private System.Windows.Forms.TextBox MD5_txtEncrypted;
        private System.Windows.Forms.TextBox MD5_txtDecrypted;
        private System.Windows.Forms.TextBox DH_txtDecrypted;
        private System.Windows.Forms.TextBox AES_txtDecrypted;
        private System.Windows.Forms.TextBox DES_txtDecrypted;
        private System.Windows.Forms.TextBox RSA_txtDecrypted;
        private System.Windows.Forms.Button RSA_btnEncrypt;
        private System.Windows.Forms.Button RSA_btnDecrypt;
        private System.Windows.Forms.Label RSA;
        private System.Windows.Forms.Label DES;
        private System.Windows.Forms.Label AES;
        private System.Windows.Forms.Label DiffieHellman;
        private System.Windows.Forms.Label MD5;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button DES_btnEncrypt;
        private System.Windows.Forms.Button AES_btnEncrypt;
        private System.Windows.Forms.Button DH_btnEncrypt;
        private System.Windows.Forms.Button MD5_btnEncrypt;
        private System.Windows.Forms.Button DES_btnDecrypt;
        private System.Windows.Forms.Button AES_btnDecrypt;
        private System.Windows.Forms.Button DH_btnDecrypt;
        private System.Windows.Forms.Button MD5_btnDecrypt;
        private System.Windows.Forms.Label RSA_label;
    }
}

