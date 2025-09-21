using System;

namespace Makitii.Domain.Common
{
    /// <summary>
    /// Utility class for consistent DateTime handling throughout the application.
    /// Ensures all DateTime operations are UTC-based to prevent PostgreSQL timezone issues.
    /// </summary>
    public static class DateTimeUtility
    {
        /// <summary>
        /// Gets the current UTC DateTime. Use this instead of DateTime.Now.
        /// </summary>
        public static DateTime UtcNow => DateTime.UtcNow;

        /// <summary>
        /// Gets the current UTC date (without time component). Use this instead of DateTime.Today.
        /// </summary>
        public static DateTime UtcToday => DateTime.UtcNow.Date;

        /// <summary>
        /// Converts a DateTime to UTC if it's not already UTC.
        /// Handles DateTimes with Kind=Unspecified by treating them as UTC.
        /// </summary>
        /// <param name="dateTime">The DateTime to convert</param>
        /// <returns>A DateTime in UTC</returns>
        public static DateTime EnsureUtc(DateTime dateTime)
        {
            return dateTime.Kind switch
            {
                DateTimeKind.Utc => dateTime,
                DateTimeKind.Local => dateTime.ToUniversalTime(),
                DateTimeKind.Unspecified => DateTime.SpecifyKind(dateTime, DateTimeKind.Utc),
                _ => DateTime.SpecifyKind(dateTime, DateTimeKind.Utc)
            };
        }

        /// <summary>
        /// Converts a nullable DateTime to UTC if it's not null and not already UTC.
        /// </summary>
        /// <param name="dateTime">The nullable DateTime to convert</param>
        /// <returns>A nullable DateTime in UTC</returns>
        public static DateTime? EnsureUtc(DateTime? dateTime)
        {
            return dateTime.HasValue ? EnsureUtc(dateTime.Value) : null;
        }

        /// <summary>
        /// Creates a DateTime from components and ensures it's marked as UTC.
        /// </summary>
        /// <param name="year">Year</param>
        /// <param name="month">Month</param>
        /// <param name="day">Day</param>
        /// <param name="hour">Hour (optional, defaults to 0)</param>
        /// <param name="minute">Minute (optional, defaults to 0)</param>
        /// <param name="second">Second (optional, defaults to 0)</param>
        /// <returns>A DateTime in UTC</returns>
        public static DateTime CreateUtc(int year, int month, int day, int hour = 0, int minute = 0, int second = 0)
        {
            return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
        }

        /// <summary>
        /// Checks if a DateTime is expired compared to the current UTC time.
        /// </summary>
        /// <param name="expirationDate">The expiration date to check</param>
        /// <returns>True if the date has passed</returns>
        public static bool IsExpired(DateTime expirationDate)
        {
            var utcExpiration = EnsureUtc(expirationDate);
            return utcExpiration < UtcNow;
        }

        /// <summary>
        /// Checks if a nullable DateTime is expired compared to the current UTC time.
        /// </summary>
        /// <param name="expirationDate">The expiration date to check</param>
        /// <returns>True if the date has passed, false if null</returns>
        public static bool IsExpired(DateTime? expirationDate)
        {
            if (!expirationDate.HasValue)
                return false;

            return IsExpired(expirationDate.Value);
        }

        /// <summary>
        /// Gets the start of the current UTC day (00:00:00).
        /// </summary>
        public static DateTime StartOfUtcToday => UtcToday;

        /// <summary>
        /// Gets the end of the current UTC day (23:59:59.999).
        /// </summary>
        public static DateTime EndOfUtcToday => UtcToday.AddDays(1).AddMilliseconds(-1);

        /// <summary>
        /// Gets the start of a specific UTC day (00:00:00).
        /// </summary>
        /// <param name="date">The date to get the start of</param>
        public static DateTime StartOfDay(DateTime date)
        {
            var utcDate = EnsureUtc(date);
            return utcDate.Date;
        }

        /// <summary>
        /// Gets the end of a specific UTC day (23:59:59.999).
        /// </summary>
        /// <param name="date">The date to get the end of</param>
        public static DateTime EndOfDay(DateTime date)
        {
            var utcDate = EnsureUtc(date);
            return utcDate.Date.AddDays(1).AddMilliseconds(-1);
        }

        /// <summary>
        /// Validates that a DateTime is properly set to UTC kind.
        /// Throws an exception if the DateTime has Kind=Unspecified.
        /// </summary>
        /// <param name="dateTime">The DateTime to validate</param>
        /// <param name="parameterName">Name of the parameter for exception</param>
        /// <exception cref="ArgumentException">Thrown when DateTime has Kind=Unspecified</exception>
        public static void ValidateUtcKind(DateTime dateTime, string parameterName = "dateTime")
        {
            if (dateTime.Kind == DateTimeKind.Unspecified)
            {
                throw new ArgumentException(
                    $"DateTime parameter '{parameterName}' has Kind=Unspecified. " +
                    "Use DateTimeUtility.EnsureUtc() or specify DateTimeKind.Utc to prevent PostgreSQL timezone errors.",
                    parameterName);
            }
        }

        /// <summary>
        /// Validates that a nullable DateTime is properly set to UTC kind.
        /// </summary>
        /// <param name="dateTime">The nullable DateTime to validate</param>
        /// <param name="parameterName">Name of the parameter for exception</param>
        public static void ValidateUtcKind(DateTime? dateTime, string parameterName = "dateTime")
        {
            if (dateTime.HasValue)
            {
                ValidateUtcKind(dateTime.Value, parameterName);
            }
        }
    }
}