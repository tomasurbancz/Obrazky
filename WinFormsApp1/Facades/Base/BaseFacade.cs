using Database;

namespace WinFormsApp1.Facades.Base;

public abstract class BaseFacade
{
    protected DatabaseContext _context;
    
    public BaseFacade(DatabaseContext context)
    {
        _context = context;
    }
}