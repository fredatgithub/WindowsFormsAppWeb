namespace WindowsFormsAppWeb
{
  partial class FormMain
  {
    /// <summary>
    /// Variable nécessaire au concepteur.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Nettoyage des ressources utilisées.
    /// </summary>
    /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Code généré par le Concepteur Windows Form

    /// <summary>
    /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
    /// le contenu de cette méthode avec l'éditeur de code.
    /// </summary>
    private void InitializeComponent()
    {
      this.webBrowser1 = new System.Windows.Forms.WebBrowser();
      this.textBoxUrlAddress = new System.Windows.Forms.TextBox();
      this.buttonNavigate = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // webBrowser1
      // 
      this.webBrowser1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.webBrowser1.Location = new System.Drawing.Point(12, 57);
      this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
      this.webBrowser1.Name = "webBrowser1";
      this.webBrowser1.Size = new System.Drawing.Size(1098, 338);
      this.webBrowser1.TabIndex = 0;
      // 
      // textBoxUrlAddress
      // 
      this.textBoxUrlAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.textBoxUrlAddress.Location = new System.Drawing.Point(12, 26);
      this.textBoxUrlAddress.Name = "textBoxUrlAddress";
      this.textBoxUrlAddress.Size = new System.Drawing.Size(650, 26);
      this.textBoxUrlAddress.TabIndex = 1;
      this.textBoxUrlAddress.Text = "https://www.google.com/";
      // 
      // buttonNavigate
      // 
      this.buttonNavigate.Location = new System.Drawing.Point(700, 26);
      this.buttonNavigate.Name = "buttonNavigate";
      this.buttonNavigate.Size = new System.Drawing.Size(75, 23);
      this.buttonNavigate.TabIndex = 2;
      this.buttonNavigate.Text = "Go";
      this.buttonNavigate.UseVisualStyleBackColor = true;
      this.buttonNavigate.Click += new System.EventHandler(this.ButtonNavigate_Click);
      // 
      // FormMain
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(1113, 396);
      this.Controls.Add(this.buttonNavigate);
      this.Controls.Add(this.textBoxUrlAddress);
      this.Controls.Add(this.webBrowser1);
      this.Name = "FormMain";
      this.Text = "Web";
      this.Load += new System.EventHandler(this.FormMain_Load);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.WebBrowser webBrowser1;
    private System.Windows.Forms.TextBox textBoxUrlAddress;
    private System.Windows.Forms.Button buttonNavigate;
  }
}

