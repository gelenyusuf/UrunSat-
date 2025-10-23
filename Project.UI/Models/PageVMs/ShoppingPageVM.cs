using Project.ENTITIES.Models;
using X.PagedList;

namespace Project.UI.Models.PageVMs
{
    public class ShoppingPageVM
    {
        public IPagedList<Product> Products { get; set; }
        public List<Category> Categories { get; set; }
    }
}
