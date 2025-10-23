using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Project.BLL.ManagerServices.Abstracts;
using Project.ENTITIES.Models;
using Project.UI.Models.Orders;
using Project.UI.Models.PageVMs;
using Project.UI.Models.SessionService;
using Project.UI.Models.ShoppingTools;
using System.Text;
using X.PagedList.Extensions;

namespace Project.UI.Controllers
{
    public class ShoppingController : Controller
    {
        readonly IProductManager _productManager;
        readonly ICategoryManager _categoryManager;
        readonly IOrderManager _orderManager;
        readonly IOrderDetailManager _orderDetailManager;
        readonly IHttpClientFactory _httpClientFactory;
        readonly UserManager<AppUser> _userManager;

        public ShoppingController(IProductManager productManager, ICategoryManager categoryManager, IOrderManager orderManager, IOrderDetailManager orderDetailManager, IHttpClientFactory httpClientFactory, UserManager<AppUser> userManager)
        {
            _productManager = productManager;
            _categoryManager = categoryManager;
            _orderManager = orderManager;
            _orderDetailManager = orderDetailManager;
            _httpClientFactory = httpClientFactory;
            _userManager = userManager;
        }
        public IActionResult Index(int? page, int? categoryID)
        {
           
            ShoppingPageVM spVm = new ShoppingPageVM()
            {
                Products = categoryID == null ? _productManager.GetActives().ToPagedList(page ?? 1, 5) : _productManager.Where(x => x.CategoryID == categoryID).ToPagedList(page ?? 1, 5),

                Categories = _categoryManager.GetActives()
            };

            if (categoryID != null) TempData["catID"] = categoryID;


            return View(spVm);
        }


        public async Task<IActionResult> AddToCart(int id)
        {
            Cart c = GetCartFromSession("scart") == null ? new Cart() : GetCartFromSession("scart");
            Product productToBeAdded = await _productManager.FindAsync(id);
            CartItem ci = new()
            {
                ID = productToBeAdded.ID,
                ProductName = productToBeAdded.ProductName,
                UnitPrice = productToBeAdded.UnitPrice,
                ImagePath = productToBeAdded.ImagePath,
                CategoryName = productToBeAdded.Category.CategoryName,
                CategoryID = productToBeAdded.CategoryID
            };
            c.AddToCart(ci);

            SetCart(c);

            TempData["message"] = $"{ci.ProductName} isimli ürün sepete eklenmiştir";
            return RedirectToAction("Index");
        }

        private void SetCart(Cart c)
        {
            HttpContext.Session.SetObject("scart", c);
        }

        public IActionResult CartPage()
        {
            if (GetCartFromSession("scart") == null)
            {
                TempData["message"] = "Sepetiniz su anda bos";
                return RedirectToAction("Index");
            }
            Cart c = HttpContext.Session.GetObject<Cart>("scart");
            return View(c); 
        }

        public IActionResult DeleteFromCart(int id)
        {
            if (GetCartFromSession("scart") != null)
            {
                Cart c = GetCartFromSession("scart");
                c.RemoveFromCart(id);
                SetCart(c);

                ControlCart(c);


            }

            return RedirectToAction("CartPage");
        }

        void ControlCart(Cart c)
        {
            if (c.GetCartItems.Count == 0) HttpContext.Session.Remove("scart");
        }

        public IActionResult DecreaseFromCart(int id)
        {
            if (GetCartFromSession("scart") != null)
            {
                Cart c = GetCartFromSession("scart");
                c.Decrease(id);
                SetCart(c);
                ControlCart(c);

            }
            return RedirectToAction("CartPage");
        }



        Cart GetCartFromSession(string key)
        {
            return HttpContext.Session.GetObject<Cart>(key);
        }


        public IActionResult ConfirmOrder()
        {


            return View();
        }




        
        [HttpPost]
        public async Task<IActionResult> ConfirmOrder(OrderRequestPageVM ovm)
        {

            Cart c = GetCartFromSession("scart");
            ovm.Order.PriceOfOrder = ovm.PaymentRequestModel.ShoppingPrice = c.TotalPrice;



            //API Entegrasyonu    
            #region APIIntegration

            HttpClient client = _httpClientFactory.CreateClient();
            string jsonData = JsonConvert.SerializeObject(ovm.PaymentRequestModel);

            //Content : Icerik

            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");


            HttpResponseMessage responseMessage = await client.PostAsync("http://localhost:5016/api/Transaction", content);

            if (responseMessage.IsSuccessStatusCode)
            {
                if (User.Identity.IsAuthenticated)
                {
                    AppUser appUser = await _userManager.FindByNameAsync(User.Identity.Name);
                    ovm.Order.AppUserID = appUser.Id; 
                    ovm.Order.Email = appUser.Email;
                    ovm.Order.NameDescription = appUser.UserName;
                }
                await _orderManager.AddAsync(ovm.Order);
                foreach (CartItem item in c.GetCartItems)
                {
                    OrderDetail od = new();
                    od.OrderID = ovm.Order.ID;
                    od.ProductID = item.ID;
                    od.Quantity = item.Amount;
                    od.UnitPrice = item.UnitPrice;
                   
                    await _orderDetailManager.AddAsync(od);

                   

                    Product stoktanDusurulecek = await _productManager.FindAsync(item.ID);
                    stoktanDusurulecek.UnitsInStock -= item.Amount;
                    await _productManager.UpdateAsync(stoktanDusurulecek);

                    
                }

                TempData["message"] = "Siparişiniz bize basarıyla ulasmıstır.Tesekkür ederiz";
              
                HttpContext.Session.Remove("scart");
                return RedirectToAction("Index");
            }

            #endregion

            string result = await responseMessage.Content.ReadAsStringAsync();
            TempData["message"] = result;
            return RedirectToAction("Index");


        }
    }
}
