using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.ENTITIES.Models
{
    public class Order:BaseEntity
    {
        public string ShippingAddress { get; set; }//Siparişin gönderileceği adres

        public string Email { get; set; }//Üye olmayan bir kullanıcının emaili özel olarak burada tutulur.Null geçildiyse anlayın ki kullanıcı üye olarak alışveriş yapmıştır
        public string NameDescription { get; set; }//Üye olmayan bir kullanıcının ismi açıklaması özel olarak burada tutulur.Null geçildiyse anlayın ki kullanıcı üye olarak alışveriş yapmıştır

        public decimal PriceOfOrder { get; set; } //Siparişin toplam fiyatı(yani sepetin onaylanan fiyatı)
        public int? AppUserID { get; set; } //null geçiliyorsa üye değildir

        //Relational Properties

        public virtual AppUser AppUser { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
