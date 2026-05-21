using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;

public class ListModel : PageModel
{
    private readonly AppDbContext _context;

    public ListModel(AppDbContext context)
    {
        _context = context;
    }

    public List<dalab> dalab { get; set; }

    public void OnGet()
    {
        dalab = _context.dalab.ToList();
    }
}