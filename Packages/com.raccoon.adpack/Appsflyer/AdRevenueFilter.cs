using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Raccoon
{
    /// <summary>Value Threshold: chỉ bắn event impression lên AppsFlyer khi giá trị (USD) >= ngưỡng của quốc gia.
    /// Impression dưới ngưỡng bị bỏ qua hoàn toàn.</summary>
    public static class AdRevenueFilter
    {
        // Ngưỡng sàn tuyệt đối, mọi config thấp hơn đều bị kẹp lên mức này để đảm bảo chất lượng tín hiệu.
        public const double MinThreshold = 0.005;
        public const string Currency = "USD";

        public static readonly string[] DefaultTier1Countries =
            { "US", "GB", "JP", "CA", "AU", "NZ", "DE", "FR", "KR", "CH", "NO", "SE", "DK", "NL" };
        public const double DefaultTier1Threshold = 0.01;

        public static string EventName { get; set; } = "SubmitApplication";

        // Ngưỡng cho quốc gia không có trong _countryThresholds (Tier 3 / Đông Nam Á...).
        public static double DefaultThreshold { get; private set; } = MinThreshold;

        private static readonly Dictionary<string, double> _countryThresholds =
            new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

        private static string _countryCode;

        static AdRevenueFilter()
        {
            foreach (var country in DefaultTier1Countries)
                _countryThresholds[country] = DefaultTier1Threshold;
        }

        /// <summary>Ghi đè toàn bộ config (vd từ Inspector hoặc Remote Config).
        /// countryThresholds: ISO 3166 alpha-2 (vd "US", "GB") -> ngưỡng USD.</summary>
        public static void Configure(double defaultThreshold, IDictionary<string, double> countryThresholds)
        {
            DefaultThreshold = Clamp(defaultThreshold);
            _countryThresholds.Clear();
            if (countryThresholds == null) return;
            foreach (var pair in countryThresholds)
            {
                if (string.IsNullOrEmpty(pair.Key)) continue;
                _countryThresholds[pair.Key.Trim()] = Clamp(pair.Value);
            }
        }

        /// <summary>Config nhanh 2 mức: tier1Countries dùng tier1Threshold, còn lại dùng defaultThreshold.</summary>
        public static void Configure(double defaultThreshold, double tier1Threshold, IEnumerable<string> tier1Countries)
        {
            var map = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            if (tier1Countries != null)
                foreach (var country in tier1Countries)
                    if (!string.IsNullOrEmpty(country)) map[country.Trim()] = tier1Threshold;
            Configure(defaultThreshold, map);
        }

        public static double GetThreshold(string countryCode)
        {
            if (!string.IsNullOrEmpty(countryCode) && _countryThresholds.TryGetValue(countryCode, out var threshold))
                return threshold;
            return DefaultThreshold;
        }

        /// <summary>Mã quốc gia 2 ký tự theo region của thiết bị, rỗng nếu không lấy được.</summary>
        public static string CountryCode
        {
            get
            {
                if (_countryCode != null) return _countryCode;
                try { _countryCode = RegionInfo.CurrentRegion.TwoLetterISORegionName; }
                catch (Exception) { _countryCode = string.Empty; }
                return _countryCode;
            }
        }

        /// <summary>True nếu impression đủ điều kiện log. value là giá trị thực (đã chia micros).</summary>
        public static bool ShouldLog(double value, string currencyCode)
        {
            // Không có tỷ giá để quy đổi -> chỉ nhận USD, tránh so ngưỡng USD với tiền tệ khác.
            if (!string.Equals(currencyCode, Currency, StringComparison.OrdinalIgnoreCase))
            {
                Debug.LogWarning($"[AppsFlyer] Skip {EventName}: currency {currencyCode} không phải {Currency}.");
                return false;
            }

            var threshold = GetThreshold(CountryCode);
            if (value < threshold)
            {
                Debug.Log($"[AppsFlyer] Skip {EventName}: {value} {Currency} < threshold {threshold} ({CountryCode}).");
                return false;
            }
            return true;
        }

        private static double Clamp(double threshold) => Math.Max(threshold, MinThreshold);
    }
}
