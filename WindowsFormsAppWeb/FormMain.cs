using System;
using System.Windows.Forms;

namespace WindowsFormsAppWeb
{
  public partial class FormMain: Form
  {
    public FormMain()
    {
      InitializeComponent();
    }

    private void ButtonNavigate_Click(object sender, System.EventArgs e)
    {
      if (string.IsNullOrEmpty(textBoxUrlAddress.Text))
      {
        MessageBox.Show("L'URL ne peut pas être vide");
        return;
      }

      try
      {
        webBrowser1.Navigate(textBoxUrlAddress.Text);
      }
      catch (UriFormatException)
      {
        MessageBox.Show("L'URL n'est pas valide");
      }
    }

    private void FormMain_Load(object sender, EventArgs e)
    {
      webBrowser1.Navigate("https://www.google.com/");
    }
  }
}
