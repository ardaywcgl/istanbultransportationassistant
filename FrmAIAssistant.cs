using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using System.Threading;

namespace IstanbulMapProjesi
{
    public partial class FrmAIAssistant : XtraForm
    {
        internal readonly HttpClient httpClient;
        private static readonly string GEMINI_API_KEY = Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? "";
        // Güncel Gemini API endpoint - gemini-1.5-flash veya gemini-1.5-pro kullanabilirsiniz
        private const string GEMINI_API_URL = "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent";

        public FrmAIAssistant()
        {
            InitializeComponent();
            httpClient = new HttpClient();
            InitializeWelcomeMessage();
        }

        private void InitializeWelcomeMessage()
        {
            string welcomeMessage = "Merhaba! İstanbul Ulaşım AI Asistanına hoş geldiniz.\n\n" +
                "Ben size İstanbul'un toplu taşıma sistemi hakkında yardımcı olabilirim:\n" +
                "• Otobüs, metro, tramvay ve vapur hatları\n" +
                "• Sefer saatleri ve duraklar\n" +
                "• Rota planlama\n" +
                "• İstanbulKart işlemleri\n" +
                "• Genel ulaşım bilgileri\n\n" +
                "Ne hakkında bilgi almak istersiniz? 😊\n\n" + 
                new string('─', 80) + "\n\n";
            
            memoChat.Text = welcomeMessage;
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(memoSoru.Text))
            {
                XtraMessageBox.Show("Lütfen bir soru girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string soru = memoSoru.Text.Trim();
            
            // Kullanıcı mesajını ekle
            AddMessageToChat("Kullanıcı", soru, true);
            memoSoru.Text = "";

            // AI'den cevap al
            btnGonder.Enabled = false;
            progressBar1.Visible = true;
            progressBar1.Style = ProgressBarStyle.Marquee;

            try
            {
                string cevap = await GetAIResponse(soru);
                AddMessageToChat("AI Asistan", cevap, false);
            }
            catch (Exception ex)
            {
                string fullError = ex.Message;
                if (ex.InnerException != null)
                {
                    fullError += "\n\nİç Hata: " + ex.InnerException.Message;
                }
                XtraMessageBox.Show($"Hata oluştu:\n\n{fullError}", "AI Asistan Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                // Hata mesajını chat'e de ekle
                AddMessageToChat("Sistem", $"❌ Hata: {ex.Message}", false);
            }
            finally
            {
                btnGonder.Enabled = true;
                progressBar1.Visible = false;
            }
        }

        private async Task<string> GetAIResponse(string soru)
        {
            if (string.IsNullOrWhiteSpace(GEMINI_API_KEY))
                return "Yapay zekâ asistanı için GEMINI_API_KEY ortam değişkenini tanımlayın.";

            try
            {
                // Gemini API için prompt hazırla (İstanbul ulaşım odaklı)
                string systemPrompt = "Sen İstanbul'un ulaşım sistemi hakkında yardımcı olan bir asistanısın. " +
                    "Otobüs hatları, metro, tramvay, vapur ve diğer ulaşım araçları hakkında bilgi verebilirsin. " +
                    "Türkçe yanıt ver ve kullanıcı dostu ol.";

                string promptText = systemPrompt + "\n\nKullanıcı: " + soru + "\n\nAsistan:";
                
                // JSON string'i manuel olarak oluştur
                string json = "{\"contents\":[{\"parts\":[{\"text\":\"" + 
                              EscapeJsonString(promptText) + "\"}]}]}";
                
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                string url = $"{GEMINI_API_URL}?key={GEMINI_API_KEY}";
                HttpResponseMessage response = await httpClient.PostAsync(url, content);
                
                if (response.IsSuccessStatusCode)
                {
                    string responseJson = await response.Content.ReadAsStringAsync();
                    string cevap = ParseGeminiResponse(responseJson);
                    
                    if (!string.IsNullOrEmpty(cevap))
                    {
                        return cevap;
                    }
                    else
                    {
                        return "Üzgünüm, bu soruyu yanıtlayamadım. Lütfen farklı bir soru deneyin.";
                    }
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    string errorMessage = $"API Hatası ({response.StatusCode})";
                    
                    // Hata mesajını parse etmeye çalış
                    if (errorContent.Contains("\"message\""))
                    {
                        try
                        {
                            int msgStart = errorContent.IndexOf("\"message\"");
                            if (msgStart > 0)
                            {
                                int colonIndex = errorContent.IndexOf(":", msgStart);
                                int quoteStart = errorContent.IndexOf("\"", colonIndex) + 1;
                                int quoteEnd = errorContent.IndexOf("\"", quoteStart);
                                if (quoteEnd > quoteStart)
                                {
                                    errorMessage = errorContent.Substring(quoteStart, quoteEnd - quoteStart);
                                }
                            }
                        }
                        catch { }
                    }
                    
                    // API anahtarı hatası kontrolü
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized || 
                        response.StatusCode == System.Net.HttpStatusCode.Forbidden ||
                        errorContent.Contains("API_KEY") || errorContent.Contains("api key"))
                    {
                        errorMessage = "API anahtarı geçersiz veya yetkilendirme hatası. Lütfen API anahtarınızı kontrol edin.";
                    }
                    else if (errorContent.Contains("model") || errorContent.Contains("Model"))
                    {
                        errorMessage = "Model bulunamadı. Lütfen model adını kontrol edin (gemini-1.5-flash veya gemini-1.5-pro).";
                    }
                    
                    throw new Exception($"{errorMessage}\n\nDetay: {errorContent}");
                }
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Bağlantı hatası: {ex.Message}\n\nİnternet bağlantınızı kontrol edin.");
            }
            catch (TaskCanceledException)
            {
                throw new Exception($"İstek zaman aşımına uğradı. Lütfen tekrar deneyin.");
            }
        }

        private void AddMessageToChat(string sender, string message, bool isUser)
        {
            string icon = isUser ? "👤" : "🤖";
            string time = DateTime.Now.ToString("HH:mm");
            string formattedMessage = $"{icon} [{time}] {sender}:\n{message}\n\n" + new string('─', 80) + "\n\n";
            
            memoChat.Text += formattedMessage;

            // En alta kaydır
            memoChat.SelectionStart = memoChat.Text.Length;
            memoChat.ScrollToCaret();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            memoChat.Text = "";
        }

        private string EscapeJsonString(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            return input.Replace("\\", "\\\\")
                       .Replace("\"", "\\\"")
                       .Replace("\r", "\\r")
                       .Replace("\n", "\\n")
                       .Replace("\t", "\\t");
        }

        private string ParseGeminiResponse(string json)
        {
            try
            {
                // Basit JSON parsing - "text" alanını bul
                int textIndex = json.IndexOf("\"text\"");
                if (textIndex == -1)
                    return null;

                // "text" değerini bul
                int valueStart = json.IndexOf("\"", textIndex + 7) + 1;
                if (valueStart == 0)
                    return null;

                int valueEnd = valueStart;
                bool escapeNext = false;
                for (int i = valueStart; i < json.Length; i++)
                {
                    if (escapeNext)
                    {
                        escapeNext = false;
                        continue;
                    }

                    if (json[i] == '\\')
                    {
                        escapeNext = true;
                        continue;
                    }

                    if (json[i] == '"')
                    {
                        valueEnd = i;
                        break;
                    }
                }

                if (valueEnd > valueStart)
                {
                    string text = json.Substring(valueStart, valueEnd - valueStart);
                    // JSON escape karakterlerini düzelt
                    text = text.Replace("\\n", "\n")
                               .Replace("\\r", "\r")
                               .Replace("\\t", "\t")
                               .Replace("\\\"", "\"")
                               .Replace("\\\\", "\\");
                    return text;
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        partial void OnDispose(bool disposing)
        {
            if (disposing)
            {
                httpClient?.Dispose();
            }
        }
    }
}


