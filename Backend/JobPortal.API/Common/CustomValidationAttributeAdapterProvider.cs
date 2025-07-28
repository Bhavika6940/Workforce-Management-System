using JobPortal.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace JobPortal.API.Common
{
    public class CustomValidationAttributeAdapterProvider : IValidationAttributeAdapterProvider
    {
        private readonly ValidationAttributeAdapterProvider _baseProvider = new ValidationAttributeAdapterProvider() ;
        private readonly IXmlLocalizationProvider _localizationProvider;

        public CustomValidationAttributeAdapterProvider(IXmlLocalizationProvider localizationProvider) 
        {
            _localizationProvider = localizationProvider;
        }
        
        public IAttributeAdapter GetAttributeAdapter(ValidationAttribute attribute, IStringLocalizer stringLocalizer)
        {
            if (!string.IsNullOrWhiteSpace(attribute.ErrorMessage))
            {
                attribute.ErrorMessage = _localizationProvider.GetMessage(attribute.ErrorMessage);
            }

            return _baseProvider.GetAttributeAdapter(attribute, stringLocalizer);
        }
    }
}
