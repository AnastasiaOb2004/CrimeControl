using System.Diagnostics;

namespace CrimeControl.Forms;

public partial class PhotoShowForm : Form
{
    public PhotoShowForm(string selectedCriminalPhotoUrl)
    {
        SelectedCriminalPhotoUrl = selectedCriminalPhotoUrl;
        InitializeComponent();
    }

    private string SelectedCriminalPhotoUrl { get; set; }

    private async void PhotoShowForm_Load(object sender, EventArgs e)
    {
        var image = await GetImage();
        if (image is null)
        {
            MessageBox.Show(@"Failed to load image", @"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            await Task.Yield();
            Close();
        }
        else
        {
            pictureBox1.Image = image;
        }

        pictureBox1.Image = image;
    }

    private async Task<Image?> GetImage()
    {
        try
        {
            using var client = new HttpClient();
            var response = await client.GetAsync(SelectedCriminalPhotoUrl, HttpCompletionOption.ResponseHeadersRead);
            if (!response.IsSuccessStatusCode)
                return null;
            var stream = await response.Content.ReadAsStreamAsync();
            return Image.FromStream(stream);
        }
        catch (Exception e)
        {
            Debug.WriteLine(e);
            return null;
        }
    }
}