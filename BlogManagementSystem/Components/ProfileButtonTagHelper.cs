using Microsoft.AspNetCore.Razor.TagHelpers;

namespace BlogManagementSystem.Components
{
    [HtmlTargetElement("app-profile-button")]
    public class ProfileButtonTagHelper : TagHelper
    {
        [HtmlAttributeName("user-name")]
        public string ?UserName { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "dropdown");

            var html = $@"
                <button class='btn btn-outline-light dropdown-toggle' type='button' data-bs-toggle='dropdown'>
                    👤 {UserName}
                </button>
                <ul class='dropdown-menu dropdown-menu-end'>
                    <li><a class='dropdown-item' href='/Account/Profile'>Profilim</a></li>
                    <li><a class='dropdown-item' href='/Account/Edit'>Hesap Ayarları</a></li>
                    <li><a class='dropdown-item' href='/Account/ChangePassword'>Şifre Değiştir</a></li>
                    <li><hr class='dropdown-divider'></li>
                    <li>
                        <form asp-controller='Account' asp-action='Logout' method='post' style='display:inline;'>
                            <button type='submit' class='dropdown-item' style='cursor:pointer;'>🚪 Çıkış Yap</button>
                        </form>
                    </li>
                </ul>
            ";

            output.Content.SetHtmlContent(html);
        }
    }
}