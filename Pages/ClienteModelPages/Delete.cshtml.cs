using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Web_Clientes.Models;
using Web_Clientes.Data;

namespace Web_Clientes.Pages.ClienteModelPages;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public ClienteModel ClienteModel { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var clientemodel = await _context.ClienteModel.FirstOrDefaultAsync(m => m.id == id);
        if (clientemodel is null)
        {
            return NotFound();
        }
        else
        {
            ClienteModel = clientemodel;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var clientemodel = await _context.ClienteModel.FindAsync(id);
        if (clientemodel != null)
        {
            ClienteModel = clientemodel;
            _context.ClienteModel.Remove(ClienteModel);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
