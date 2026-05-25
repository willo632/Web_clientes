using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Web_Clientes.Models;
using Web_Clientes.Data;

namespace Web_Clientes.Pages.ClienteModelPages;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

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
}
