using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace pblib {
	/// <summary>
	/// Decimal Extension class to handle formating of price string for specific currency.
	/// </summary>
	public static class FloatExtention {

		private static readonly Dictionary<string, CultureInfo> ISOCurrenciesToACultureMap =
			CultureInfo.GetCultures(CultureTypes.SpecificCultures)
			.Select(c => new { c, new RegionInfo(c.LCID).ISOCurrencySymbol })
			.GroupBy(x => x.ISOCurrencySymbol)
			.ToDictionary(g => g.Key, g => g.First().c, StringComparer.OrdinalIgnoreCase);

		/// <summary>
		/// FormatCurrency to form a proper price string with proper currency.
		/// </summary>
		/// <param name="amount">The price of a specific product.</param>
		/// <param name="currencyCode">Currency code of a specific region. Ex. For USA the currency code is USD</param>
		/// <returns></returns>
		public static string FormatCurrency(this float amount, string currencyCode) {
			string decimalformat = "{0:C}";
			if (amount > 99.99)
				decimalformat = "{0:C0}";
			CultureInfo culture;
			if (ISOCurrenciesToACultureMap.TryGetValue(currencyCode, out culture))
				return string.Format(culture, decimalformat, amount);
			return amount.ToString("0.00"); // TODO: append currency
		}
	}
}

