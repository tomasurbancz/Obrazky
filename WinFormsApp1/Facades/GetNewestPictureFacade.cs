using Database;
using Database.Entities;
using Database.Repositories;
using WinFormsApp1.Facades.Base;

namespace WinFormsApp1.Facades;

public class GetNewestPictureFacade : BaseFacade
{
    private PictureRepository _pictureRepository;
    
    public GetNewestPictureFacade(DatabaseContext context) : base(context)
    {
        _pictureRepository = new PictureRepository(context);
    }

    public async Task<PictureEntity> GetNewestPicture()
    {
        List<PictureEntity> entities = await _pictureRepository.GetAll();
        if (entities.Count == 0) return null;
        return entities.OrderByDescending(p => p.TimeChanged).ToList()[0];
    }
}