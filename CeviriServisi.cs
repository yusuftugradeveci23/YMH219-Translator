using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace YMH219_Translator
{
    public sealed class CeviriSonucu
    {
        public bool Basarili { get; init; }
        public string CevrilenMetin { get; init; } = string.Empty;
        public string Mesaj { get; init; } = string.Empty;
    }

    public sealed class CeviriServisi
    {
        private static readonly HttpClient HttpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        private const string ApiBaseUrl = "https://api.mymemory.translated.net/get";

        public async Task<CeviriSonucu> CevirAsync(string metin, string kaynakDil, string hedefDil)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                return new CeviriSonucu
                {
                    Basarili = false,
                    Mesaj = "Lütfen çevrilecek bir metin girin."
                };
            }

            if (string.Equals(kaynakDil, hedefDil, StringComparison.OrdinalIgnoreCase))
            {
                return new CeviriSonucu
                {
                    Basarili = true,
                    CevrilenMetin = metin.Trim(),
                    Mesaj = "Kaynak ve hedef dil aynı seçildi; metin doğrudan gösterildi."
                };
            }

            try
            {
                string encodedText = Uri.EscapeDataString(metin.Trim());
                string langPair = Uri.EscapeDataString($"{kaynakDil}|{hedefDil}");
                string requestUrl = $"{ApiBaseUrl}?q={encodedText}&langpair={langPair}";

                using HttpResponseMessage response = await HttpClient.GetAsync(requestUrl).ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                {
                    return new CeviriSonucu
                    {
                        Basarili = false,
                        Mesaj = $"Çeviri servisi yanıt veremedi (HTTP {(int)response.StatusCode}). Lütfen daha sonra tekrar deneyin."
                    };
                }

                string jsonContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                using JsonDocument doc = JsonDocument.Parse(jsonContent);
                JsonElement root = doc.RootElement;

                string translatedText = string.Empty;
                if (root.TryGetProperty("responseData", out JsonElement responseData) &&
                    responseData.TryGetProperty("translatedText", out JsonElement translatedElement))
                {
                    translatedText = translatedElement.GetString() ?? string.Empty;
                }

                if (string.IsNullOrWhiteSpace(translatedText))
                {
                    return new CeviriSonucu
                    {
                        Basarili = false,
                        Mesaj = "Servisten geçerli bir çeviri metni alınamadı."
                    };
                }

                return new CeviriSonucu
                {
                    Basarili = true,
                    CevrilenMetin = translatedText,
                    Mesaj = "Çeviri başarıyla tamamlandı."
                };
            }
            catch (HttpRequestException)
            {
                return new CeviriSonucu
                {
                    Basarili = false,
                    Mesaj = "İnternet bağlantısı kurulamadı veya çeviri sunucusuna erişilemiyor. Lütfen ağ bağlantınızı kontrol edin."
                };
            }
            catch (TaskCanceledException)
            {
                return new CeviriSonucu
                {
                    Basarili = false,
                    Mesaj = "Çeviri isteği zaman aşımına uğradı. Lütfen tekrar deneyin."
                };
            }
            catch (JsonException)
            {
                return new CeviriSonucu
                {
                    Basarili = false,
                    Mesaj = "Servisten dönen JSON yanıtı çözümlenirken hata oluştu."
                };
            }
            catch (Exception ex)
            {
                return new CeviriSonucu
                {
                    Basarili = false,
                    Mesaj = $"Beklenmeyen bir hata oluştu: {ex.Message}"
                };
            }
        }
    }
}