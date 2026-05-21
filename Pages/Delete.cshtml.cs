using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context;

    public DeleteModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public dalab Dalab { get; set; }

    public void OnGet(int id)
    {
        Dalab = _context.dalab.Find(id);
    }

    public IActionResult OnPost()
    {
        var dalab = _context.dalab.Find(Dalab.Id);

        if (dalab != null)
        {
            _context.dalab.Remove(dalab);
            _context.SaveChanges();
        }

        return RedirectToPage("index");
    }
}