using Database;

namespace WinFormsApp1.Facades;

public class FacadeManager
{
    private DatabaseContext _context;
    private static FacadeManager _instance;
    private Dictionary<Type, object> _facades;
    
    public FacadeManager(DatabaseContext context)
    {
        _instance = this;
        _facades = new Dictionary<Type, object>();
        _context = context;
    }
    
    public static FacadeManager Instance => _instance ?? throw new InvalidOperationException("FacadeManager is not inicialized");

    public T Get<T>() where T : class
    {
        var type = typeof(T);

        if (!_facades.ContainsKey(type))
        {
            _facades.Add(type, Activator.CreateInstance(type, _context));
        }
        
        return (T)_facades[type];
    }
}