using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    // connect database 
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context=context;
    }

    // property

    public List<Order> Orders {get; set;}

    public void OnGet()
    {
        Orders=_context.Orders.ToList();
    }

}