using Microsoft.AspNetCore.Mvc;
using Razorpay.Api;
using RazorPaymentIntegration.Models;

namespace RazorPaymentIntegration.Controllers
{
    public class OrderController : Controller
    {
        [BindProperty]
        public OrderEntity OrderEntity { get; set; }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult InitiateOrder() 
        {
            string key = "rzp_test_S64S44FhqkHnhq";
            string secret = "wBvvFACnU9Bu7UJTc4Qc075d";

           

            Random _random=new Random();
            string transactionId = _random.Next(0,10000).ToString();



            Dictionary<string, object> input = new Dictionary<string, object>();
            input.Add("amount",Convert.ToDecimal(OrderEntity.TotalAmount)*100); // Amount is in currency subunits.
            input.Add("currency", "INR");
            input.Add("receipt", transactionId);


            RazorpayClient client = new RazorpayClient(key, secret);
            Razorpay.Api.Order order = client.Order.Create(input);


            ViewBag.orderid = order["id"].ToString();

            return View("Payment",OrderEntity);
        }



        public IActionResult Payment(string razorpay_payment_id,string razorpay_order_id,string razorpay_signature)
        {
            Dictionary<string, string> attributes = new Dictionary<string, string>();
            attributes.Add("razorpay_payment_id", razorpay_payment_id);
            attributes.Add("razorpay_order_id", razorpay_order_id);
            attributes.Add("razorpay_signature", razorpay_signature);

            Utils.verifyPaymentSignature(attributes);

            OrderEntity orderdetails = new OrderEntity();
            orderdetails.TransactionId = razorpay_payment_id;
            orderdetails.OrderId= razorpay_order_id;


            return View("PaymentSuccess",orderdetails);

        }






            


    }
}
