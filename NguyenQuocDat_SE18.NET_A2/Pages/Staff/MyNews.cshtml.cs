using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NguyenQuocDat_SE18C.NET_A2.Helpers;
using NguyenQuocDat_SE18C.NET_A2.Models;
using NguyenQuocDat_SE18C.NET_A2.Repositories;

namespace NguyenQuocDat_SE18C.NET_A2.Pages.Staff
{
    public class MyNewsModel : PageModel
    {
        private readonly INewsArticleRepository _newsRepository;

        public MyNewsModel(INewsArticleRepository newsRepository)
        {
            _newsRepository = newsRepository;
        }

        public List<NewsArticle> MyNewsArticles { get; set; } = new List<NewsArticle>();

        public IActionResult OnGet()
        {
            var role = HttpContext.Session.GetInt32(SessionHelper.SessionKeyAccountRole);
            if (role != UserRoles.Staff)
            {
                return RedirectToPage("/Login");
            }

            var accountId = (short)HttpContext.Session.GetInt32(SessionHelper.SessionKeyAccountId)!;
            MyNewsArticles = _newsRepository.GetNewsArticlesByCreator(accountId);

            return Page();
        }
    }
}
