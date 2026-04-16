using Database;
using Database.Entities;
using Database.Repositories;
using WinFormsApp1.Facades.Base;

namespace WinFormsApp1.Facades;

public class PictureFacade : BaseFacade
{
    private PictureRepository _pictureRepository;
    
    public PictureFacade(DatabaseContext context) : base(context)
    {
        _pictureRepository = new PictureRepository(context);
    }

    public async Task<List<PictureEntity>> GetAll()
    {
        return await _pictureRepository.GetAll();
    }
    
    public async Task<PictureEntity?> GetById(Guid id)
    {
        return await _pictureRepository.GetById(id);
    }

    public async Task<PictureEntity> Create(string path)
    {
        PictureEntity entity = new PictureEntity();
        if (string.IsNullOrEmpty(path)) return null;
        entity.Path = path;
        await _pictureRepository.Create(entity);
        return entity;
    }

    public async void Update(PictureEntity entity)
    {
        await _pictureRepository.Update(entity);
    }

    public async void Delete(PictureEntity entity)
    {
        await _pictureRepository.Delete(entity);
    }
}