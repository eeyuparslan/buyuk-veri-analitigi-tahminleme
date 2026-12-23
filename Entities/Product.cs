using Microsoft.CodeAnalysis.Scripting;
using System.Runtime.InteropServices;
using System.Xml.Linq;
using static System.Net.WebRequestMethods;

namespace SatisPazarlama_Tahmin.Entities
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public double UnitPrice { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryID { get; set; }
        public Category Category { get; set; }
        public string CategoryOfOrigin { get; set; }
        public string ProductImageURL { get; set; }
        public List<Order> Orders { get; set; }
        public List<Review> Reviews { get; set; }
    }
}
//< head >
//    < meta charset = "utf-8" >
//    < meta http - equiv = "X-UA-Compatible" content = "IE=Edge" >
//    < meta content = "width=device-width, initial-scale=1, maximum-scale=1, user-scalable=no" name = "viewport" >
//    < meta name = "description" content = "Responsive Bootstrap 4 and web Application ui kit." >

//    < title >: Big Data Dashboard :</ title >
//    < link rel = "icon" href = "favicon.ico" type = "image/x-icon" >
//    < !--Favicon-- >
//    < link rel = "stylesheet" href = "/html/assets/plugins/bootstrap/css/bootstrap.min.css" >
//    < !--Custom Css-- >
//    < link rel = "stylesheet" href = "/html/assets/css/main.css" >
//    < link rel = "stylesheet" href = "/html/assets/css/color_skins.css" >
//</ head >

//< script src = "/html/assets/bundles/libscripts.bundle.js" ></ script > < !--Lib Scripts Plugin Js -->
//<script src="/html/assets/bundles/vendorscripts.bundle.js"></script> <!-- Lib Scripts Plugin Js -->

//<script src="/html/assets/bundles/mainscripts.bundle.js"></script><!-- Custom Js -->