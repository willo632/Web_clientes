using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Web_Clientes.Models;
using Web_Clientes.Data;

namespace Web_Clientes.Pages.ClienteModelPages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<ClienteModel> ClienteModel { get; set; } = default!;

    public async Task OnGetAsync()
    {
        ClienteModel = await _context.ClienteModel.ToListAsync();
    }
}
