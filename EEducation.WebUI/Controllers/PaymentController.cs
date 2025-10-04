using EEducation.WebUI.Dtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace EEducation.WebUI.Controllers
{
    public class PaymentController : Controller
    {
        public async Task<IActionResult> Pay()
        {
            var sp = new SanalPos()
            {
                AdSoyad = "Sebahattin Çatal",
                KartNo = "123456789123456",
                Cvv = 111,
                Ay = 12,
                Yil = 2026,
                Tutar = 1000
            };

            var jsonData = JsonConvert.SerializeObject(sp); // jsona dönüştürdük

            var content = new StringContent(jsonData, Encoding.UTF8, "application/json"); // content hazırladık

            using (var client = new HttpClient())
            {
                var result = await client.PostAsync("https://localhost:7238/api/Pay/OdemeYap", content);

                if (result.IsSuccessStatusCode)
                {
                    var a = Convert.ToBoolean(await result.Content.ReadAsStringAsync());
                    if (a)
                    {
                        // Servise gitti ve Ödeme Alındı :)

                        // order tablosu yapacaksın

                        // ödeme başarılı alındıktan sonra order tablosuna session içindeki sepet bilgileri kayıt olarak atacaksın

                        // Adamı sipariş başarılı alındı sayfasına yönlendireceksin


                        return View("SuccessPay");
                    }
                    else
                    {
                        // Servise gitti ama ödeme alınamadı :(
                        return View();
                    }
                }
            }

            return View();
        }

        public IActionResult SuccessPay()
        {
            return View();
        }
    }
}
