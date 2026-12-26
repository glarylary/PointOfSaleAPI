using Microsoft.AspNetCore.Identity;
namespace PointOfSaleAPI.DomainLayer
{
    public class User : IdentityUser
    {
        public string FullName { get; set; } = "" ;
    }
}
