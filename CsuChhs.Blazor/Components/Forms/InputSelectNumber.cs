using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components.Forms;

namespace CsuChhs.Blazor.Components.Forms
{
    public class InputSelectNumber<T> : InputSelect<T>
    {
        private const string InvalidNumberMessage = "The chosen value is not a valid number.";

        private delegate bool TryParser<TNumber>(string? s, out TNumber result);

        protected override bool TryParseValueFromString(
            string? value,
            [MaybeNullWhen(false)] out T result,
            [NotNullWhen(false)] out string? validationErrorMessage)
        {
            var type = typeof(T);

            if (type == typeof(int)) return Parse<int>(value, int.TryParse, false, out result, out validationErrorMessage);
            if (type == typeof(int?)) return Parse<int>(value, int.TryParse, true, out result, out validationErrorMessage);
            if (type == typeof(double)) return Parse<double>(value, double.TryParse, false, out result, out validationErrorMessage);
            if (type == typeof(double?)) return Parse<double>(value, double.TryParse, true, out result, out validationErrorMessage);
            if (type == typeof(long)) return Parse<long>(value, long.TryParse, false, out result, out validationErrorMessage);
            if (type == typeof(long?)) return Parse<long>(value, long.TryParse, true, out result, out validationErrorMessage);
            if (type == typeof(float)) return Parse<float>(value, float.TryParse, false, out result, out validationErrorMessage);
            if (type == typeof(float?)) return Parse<float>(value, float.TryParse, true, out result, out validationErrorMessage);
            if (type == typeof(decimal)) return Parse<decimal>(value, decimal.TryParse, false, out result, out validationErrorMessage);
            if (type == typeof(decimal?)) return Parse<decimal>(value, decimal.TryParse, true, out result, out validationErrorMessage);

            return base.TryParseValueFromString(value, out result, out validationErrorMessage);
        }

        /// <summary>
        /// Parses <paramref name="value"/> as <typeparamref name="TNumber"/>. When the target type is
        /// nullable (<paramref name="isNullable"/>), an unparsable value is treated as a valid
        /// "no selection" and yields <c>null</c>.
        /// </summary>
        private static bool Parse<TNumber>(
            string? value,
            TryParser<TNumber> parser,
            bool isNullable,
            out T result,
            out string? validationErrorMessage) where TNumber : struct
        {
            if (parser(value, out var number))
            {
                result = (T)(object)number;
                validationErrorMessage = null;
                return true;
            }

            // default(T) is null for the Nullable<TNumber> case, which is the intended result.
            result = default!;

            if (isNullable)
            {
                validationErrorMessage = null;
                return true;
            }

            validationErrorMessage = InvalidNumberMessage;
            return false;
        }
    }
}
