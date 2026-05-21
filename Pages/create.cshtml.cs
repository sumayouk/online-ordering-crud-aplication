using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class createModel : PageModel
{

    // Connect Database
    private readonly AppDbContext _context;

    public createModel(AppDbContext context)
    {
        _context = context;
    }

    // Binding Property 

    [BindProperty]
    public int Id { get; set; }

    [BindProperty]
    public string CustomerName { get; set; }

    [BindProperty]
    public string ProductName { get; set; }

    [BindProperty]
    public int Quantity { get; set; }

    [BindProperty]
    public decimal Price { get; set; }

    [BindProperty]
    public DateTime OrderDate { get; set; }

    public IActionResult OnPost()
    {

        var dalab = new dalab
        {
            Id = Id,
            CustomerName = CustomerName,
            ProductName = ProductName,
            Quantity = Quantity,
            Price = Price,
            OrderDate = OrderDate,
        };

        // Save Records

        _context.dalab.Add(dalab);
        _context.SaveChanges();

        // Redirect to Page

        return RedirectToPage("Home");
    }

}