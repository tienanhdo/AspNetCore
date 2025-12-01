using System.ComponentModel.DataAnnotations;

namespace Core.Attributes
{
    public class RequiredWithLabelAttribute : RequiredAttribute
    {
        public RequiredWithLabelAttribute(string fieldDisplayName)
        {
            ErrorMessage = $"{fieldDisplayName} không được để trống";
        }
    }
}