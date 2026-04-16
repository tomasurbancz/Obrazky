using Database;
using Database.Entities;
using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Facades;

namespace WinFormsApp1;

public partial class Form1 : Form
{
    private DatabaseContext _context;
    
    public Form1()
    {
        InitializeComponent();
        _context = new DatabaseContext();
        _context.Database.Migrate();
        new FacadeManager(_context);
        
        Load();
    }

    private async void Load()
    {
        GetNewestPictureFacade getNewestPictureFacade = FacadeManager.Instance.Get<GetNewestPictureFacade>();
            
        PictureEntity last =  await getNewestPictureFacade.GetNewestPicture();
        if (last != null)
        {
            pictureBox1.Image = Image.FromFile(last.Path);
        }
    }


    private void choosePicture_Click_1(object sender, EventArgs e)
    {
        OpenFileDialog ofd = new OpenFileDialog();
        if (ofd.ShowDialog() == DialogResult.OK)
        {
            string file = ofd.FileName;
            
            string saveDirectory = Path.Combine(Application.StartupPath, "Images");
            Directory.CreateDirectory(saveDirectory);

            string save = Path.Combine(saveDirectory, Path.GetFileName(file));
            
            File.Copy(file, save, true);
            
            PictureFacade pictureFacade = FacadeManager.Instance.Get<PictureFacade>();
            pictureFacade.Create(save);
            Load();
        }
    }
}