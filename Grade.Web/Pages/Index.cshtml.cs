using Grade.Shared.Models;
using Grade.Web.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Grade.Web.Pages;

public class IndexModel : PageModel
{
    private readonly GradeApiService _api;

    public IndexModel(GradeApiService api)
    {
        _api = api;
    }

    [BindProperty]
    public int Percentage { get; set; }

    public Grades? Result { get; set; }

    public async Task OnPost()
    {
        Result = await _api.GetGrade(Percentage);
    }
}
