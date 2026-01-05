using Microsoft.AspNetCore.Razor.TagHelpers;

namespace BlogManagementSystem.Components
{
    [HtmlTargetElement("app-status-badge")]
    public class StatusBadgeTagHelper : TagHelper
    {
        /// <summary>
        /// Post yayınlanmış mı? (true/false)
        /// </summary>
        [HtmlAttributeName("is-published")]
        public bool IsPublished { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;

            if (IsPublished)
            {
                output.Attributes.SetAttribute("class", "badge bg-success");
                output.Content.SetContent("✓ Yayınlandı");
            }
            else
            {
                output.Attributes.SetAttribute("class", "badge bg-warning text-dark");
                output.Content.SetContent("📝 Taslak");
            }
        }
    }
}