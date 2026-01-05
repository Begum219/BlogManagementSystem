using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Encodings.Web;

namespace BlogManagementSystem.Extensions
{
    public static class HtmlHelpers
    {
        /// <summary>
        /// Uzun metni belirtilen uzunluktan sonra kısaltır
        /// </summary>
        public static IHtmlContent TruncateText(this IHtmlHelper helper, string? text, int maxLength = 50)
        {
            if (string.IsNullOrEmpty(text))
                return HtmlString.Empty;

            if (text.Length <= maxLength)
                return new HtmlString(HtmlEncoder.Default.Encode(text));

            var truncated = text.Substring(0, maxLength) + "...";
            return new HtmlString(HtmlEncoder.Default.Encode(truncated));
        }

        /// <summary>
        /// Post durumuna göre badge gösterir (Yayınlandı/Taslak)
        /// </summary>
        public static IHtmlContent StatusBadge(this IHtmlHelper helper, bool isPublished)
        {
            if (isPublished)
            {
                return new HtmlString("<span class=\"badge bg-success\">✓ Yayınlandı</span>");
            }
            else
            {
                return new HtmlString("<span class=\"badge bg-warning\">📝 Taslak</span>");
            }
        }

        /// <summary>
        /// Kategori adını badge şeklinde gösterir
        /// </summary>
        public static IHtmlContent CategoryBadge(this IHtmlHelper helper, string? categoryName)
        {
            if (string.IsNullOrEmpty(categoryName))
                return HtmlString.Empty;

            var encoded = HtmlEncoder.Default.Encode(categoryName);
            return new HtmlString($"<span class=\"badge bg-info\">{encoded}</span>");
        }

        /// <summary>
        /// Kullanıcı profil kartı gösterir
        /// </summary>
        public static IHtmlContent UserProfileCard(this IHtmlHelper helper, string? userName, string? email, string? phoneNumber = null)
        {
            var html = $@"
                <div class='card'>
                    <div class='card-header bg-primary text-white'>
                        <h5 class='mb-0'>👤 Profil Bilgilerim</h5>
                    </div>
                    <div class='card-body'>
                        <p><strong>Kullanıcı Adı:</strong> {HtmlEncoder.Default.Encode(userName ?? "")}</p>
                        <p><strong>Email:</strong> {HtmlEncoder.Default.Encode(email ?? "")}</p>
                        {(string.IsNullOrEmpty(phoneNumber) ? "<p><strong>Telefon:</strong> <span class='text-muted'>Belirtilmemiş</span></p>" : $"<p><strong>Telefon:</strong> {HtmlEncoder.Default.Encode(phoneNumber)}</p>")}
                    </div>
                </div>
            ";
            return new HtmlString(html);
        }

        /// <summary>
        /// Profil düzenleme butonu gösterir
        /// </summary>
        public static IHtmlContent ProfileEditButton(this IHtmlHelper helper, string? userName)
        {
            var html = $@"
                <div class='mt-3'>
                    <a href='/Account/Edit' class='btn btn-warning'>Profili Düzenle</a>
                    <a href='/Account/ChangePassword' class='btn btn-info'>Şifre Değiştir</a>
                </div>
            ";
            return new HtmlString(html);
        }
    }
}