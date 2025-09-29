using Microsoft.Maui.Controls;
namespace MauiRGB
{
    public partial class MainPage : ContentPage
    {

       
        public MainPage()
        {
            InitializeComponent();
            
        }
        private void ColorOnChange(object sender, EventArgs e)
        {
            int cR = Convert.ToInt32(colorR.Value);
            texR.Text = cR.ToString();
            int cG = Convert.ToInt32(colorG.Value);
            texG.Text = cG.ToString();
            int cB = Convert.ToInt32(colorB.Value);
            texB.Text = cB.ToString();
            quoteLabel.Color = Color.FromRgb(cR, cG, cB);
        }
        private void pob(object sender, EventArgs e)
        {
            int cR = Convert.ToInt32(colorR.Value);
            texR.Text = cR.ToString();
            int cG = Convert.ToInt32(colorG.Value);
            texG.Text = cG.ToString();
            int cB = Convert.ToInt32(colorB.Value);
            texB.Text = cB.ToString();
            wyn.BackgroundColor = Color.FromRgb(cR, cG, cB);
            wyn.Text ="("+ cR.ToString()+" "+ cG.ToString() + " " + cB.ToString() + ")";
        }
    }
}
