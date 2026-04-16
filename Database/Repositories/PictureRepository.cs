using Database.Entities;
using Database.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Database.Repositories;

public class PictureRepository : IRepository<PictureEntity>
{
    private DatabaseContext _context;
    
    public PictureRepository(DatabaseContext context)
    {
        _context = context;
    }
    
    public Task<List<PictureEntity>> GetAll()
    {
        return _context.Pictures.ToListAsync();
    }

    public Task<PictureEntity?> GetById(Guid id)
    {
        return _context.Pictures.FindAsync(id).AsTask();
    }

    public Task Create(PictureEntity entity)
    {
        _context.Pictures.AddAsync(entity);
        return _context.SaveChangesAsync();
    }

    public Task Update(PictureEntity entity)
    {
        _context.Pictures.Update(entity);
        return _context.SaveChangesAsync();
    }

    public Task Delete(PictureEntity entity)
    {
        _context.Pictures.Remove(entity);
        return _context.SaveChangesAsync();
    }
}