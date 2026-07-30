using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

public class ChatController : Controller
{
    private readonly string apiKey = "AIzaSyDE_Bltc5zUDciFzwyuYIygF65ePr6e5Y0"; // API Key của bạn

    [HttpPost]
    public async Task<IActionResult> SendMessage([FromBody] ChatRequest request)
    {
        if (string.IsNullOrEmpty(request?.Message))
        {
            return BadRequest(new { reply = "Tin nhắn không được để trống." });
        }

        string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

        var client = new HttpClient();
        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = "Bạn là trợ lý ảo hỗ trợ khách hàng của hệ thống đặt lịch khám bệnh. Hãy trả lời ngắn gọn, lịch sự câu hỏi sau: " + request.Message }
                    }
                }
            }
        };

        string jsonContent = Newtonsoft.Json.JsonConvert.SerializeObject(requestBody);
        var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        try
        {
            var response = await client.PostAsync(url, httpContent);
            if (response.IsSuccessStatusCode)
            {
                string jsonResponse = await response.Content.ReadAsStringAsync();
                JObject data = JObject.Parse(jsonResponse);

                string reply = data["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();
                return Json(new { reply = reply ?? "Xin lỗi, tôi chưa nhận được phản hồi từ AI." });
            }
        }
        catch
        {
            // Xử lý lỗi kết nối
        }

        return Json(new { reply = "Hiện tại hệ thống trợ lý ảo đang gặp sự cố kết nối." });
    }
}

public class ChatRequest
{
    public string Message { get; set; }
}