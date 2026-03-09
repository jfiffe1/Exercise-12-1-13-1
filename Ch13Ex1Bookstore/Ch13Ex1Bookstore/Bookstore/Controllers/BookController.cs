using Microsoft.AspNetCore.Mvc;
using Bookstore.Models;
using System.Xml.Linq;
using System.IO;
using System.Linq;

namespace Bookstore.Controllers
{
    public class BookController : Controller
    {
        private Repository<Book> data { get; set; }
        private const string XmlExportPath = "wwwroot/data/books.xml";

        public BookController(BookstoreContext ctx) => data = new Repository<Book>(ctx);

        public RedirectToActionResult Index() => RedirectToAction("List");

        public ViewResult List(BookGridData values)
        {
            var options = new QueryOptions<Book>
            {
                Includes = "Authors, Genre",
                OrderByDirection = values.SortDirection,
                PageNumber = values.PageNumber,
                PageSize = values.PageSize
            };

            if (values.IsSortByGenre)
                options.OrderBy = b => b.GenreId;
            else if (values.IsSortByPrice)
                options.OrderBy = b => b.Price;
            else
                options.OrderBy = b => b.Title;

            var vm = new BookListViewModel
            {
                Books = data.List(options),
                CurrentRoute = values,
                TotalPages = values.GetTotalPages(data.Count)
            };

            return View(vm);
        }

        public ViewResult Details(int id)
        {
            var book = data.Get(new QueryOptions<Book>
            {
                Where = b => b.BookId == id,
                Includes = "Authors, Genre"
            }) ?? new Book();
            return View(book);
        }

        [HttpPost]
        public RedirectToActionResult PageSize(BookGridData values, int pagesize)
        {
            values.PageSize = pagesize;
            values.PageNumber = 1;
            return RedirectToAction("List", values);
        }

        [HttpPost]
        public IActionResult ExportToXml()
        {
            var options = new QueryOptions<Book> { Includes = "Authors, Genre" };
            var books = data.List(options);

            XDocument doc = new XDocument(
                new XElement("Books",
                    from b in books
                    select new XElement("Book",
                        new XElement("ID", b.BookId),
                        new XElement("Title", b.Title),
                        new XElement("Price", b.Price),
                        new XElement("Genre", b.Genre?.Name),
                        new XElement("Authors",
                            from a in b.Authors
                            select new XElement("Author", a.FullName)
                        )
                    )
                )
            );

            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), XmlExportPath);
            string? folderPath = Path.GetDirectoryName(fullPath);

            if (folderPath != null && !Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            doc.Save(fullPath);

            TempData["message"] = "Books exported to XML successfully!";
            return RedirectToAction("List");
        }
    }
}