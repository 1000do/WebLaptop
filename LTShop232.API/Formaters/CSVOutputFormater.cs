// LTShop232.API/Formaters/CSVOutputFormater.cs
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
using System.Collections;
using System.Reflection;
using System.Text;

namespace LTShop232.API.Formaters
{
        public class CSVOutputFormater : TextOutputFormatter
        {

            public CSVOutputFormater()
            {
                SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse("text/csv"));
                SupportedEncodings.Add(Encoding.UTF8);
                SupportedEncodings.Add(Encoding.Unicode);
            }

            protected override bool CanWriteType(Type? type)
                    => type != null && type != typeof(string);

            public override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding)
            {
                var response = context.HttpContext.Response;
                var obj = context.Object;

                if (obj == null) return;

                // Biến obj thành List<object> để xử lý chung
                var items = obj switch
                {
                    IEnumerable e when e is not string => e.Cast<object>().ToList(),
                    _ => new List<object> { obj }
                };

                if (items.Count == 0) return;

                var props = items[0].GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                var buffer = new StringBuilder();

                // Header
                buffer.AppendLine(string.Join(",", props.Select(p => p.Name)));

                // Dòng dữ liệu
                foreach (var item in items)
                    buffer.AppendLine(string.Join(",", props.Select(p => EscapeCsv(p.GetValue(item)))));

                await response.WriteAsync(buffer.ToString(), selectedEncoding);
            }

            // ✅ Xử lý escape ký tự đặc biệt trong CSV
            private static string EscapeCsv(object? value)
            {
                if (value == null) return "";
                var str = value.ToString() ?? "";
                if (str.Contains(",") || str.Contains("\"") || str.Contains("\n"))
                    str = $"\"{str.Replace("\"", "\"\"")}\"";
                return str;
            }
        }
    }
