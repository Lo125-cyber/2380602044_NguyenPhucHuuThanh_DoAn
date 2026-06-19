using System.Globalization;
using System.Text;

namespace _2380602044_NguyenPhucHuuThanh_BTCN
{
    public static class SearchTextHelper
    {
        public static string Normalize(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            var normalized = input.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(normalized.Length);

            foreach (var character in normalized)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(character);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(character);
                }
            }

            return builder
                .ToString()
                .Normalize(NormalizationForm.FormC)
                .Replace('đ', 'd');
        }

        public static bool ContainsNormalized(string? source, string? searchTerm)
        {
            var normalizedSource = Normalize(source);
            var normalizedSearchTerm = Normalize(searchTerm);

            return !string.IsNullOrWhiteSpace(normalizedSearchTerm)
                && normalizedSource.Contains(normalizedSearchTerm, StringComparison.Ordinal);
        }

        public static IQueryable<T> WhereContainsNormalized<T>(
            this IQueryable<T> source,
            Func<T, string?> selector,
            string? searchTerm)
        {
            var normalizedSearchTerm = Normalize(searchTerm);
            if (string.IsNullOrWhiteSpace(normalizedSearchTerm))
            {
                return source;
            }

            return source.AsEnumerable()
                .Where(item => ContainsNormalized(selector(item), normalizedSearchTerm))
                .AsQueryable();
        }
    }
}
