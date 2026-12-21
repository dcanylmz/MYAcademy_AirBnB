using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MYAcademy_AirBnB.Infrastructure
{
    // Tarayıcıların type="number" alanları ve harita koordinatları ondalık ayırıcı olarak HER ZAMAN "." gönderir.
    // Türkçe/Almanca kültürde "." binlik ayırıcı olduğu için 41.0082 → 410082 olarak okunurdu.
    // Bu binder önce kültürden bağımsız (InvariantCulture) okur, olmazsa seçili dili dener.
    public class InvariantNumberModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var result = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            if (result == ValueProviderResult.None) return Task.CompletedTask;

            bindingContext.ModelState.SetModelValue(bindingContext.ModelName, result);
            var text = result.FirstValue?.Trim();
            var type = Nullable.GetUnderlyingType(bindingContext.ModelType) ?? bindingContext.ModelType;

            if (string.IsNullOrEmpty(text))
            {
                if (Nullable.GetUnderlyingType(bindingContext.ModelType) != null)
                    bindingContext.Result = ModelBindingResult.Success(null);
                return Task.CompletedTask;
            }

            object? value = null;
            if (type == typeof(decimal))
            {
                if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var d) ||
                    decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out d)) value = d;
            }
            else if (type == typeof(double))
            {
                if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ||
                    double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out d)) value = d;
            }

            if (value == null)
            {
                bindingContext.ModelState.TryAddModelError(bindingContext.ModelName,
                    bindingContext.ModelMetadata.ModelBindingMessageProvider.ValueIsInvalidAccessor(text));
                return Task.CompletedTask;
            }
            bindingContext.Result = ModelBindingResult.Success(value);
            return Task.CompletedTask;
        }
    }

    public class InvariantNumberModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext context)
        {
            var type = Nullable.GetUnderlyingType(context.Metadata.ModelType) ?? context.Metadata.ModelType;
            return type == typeof(decimal) || type == typeof(double) ? new InvariantNumberModelBinder() : null;
        }
    }
}
