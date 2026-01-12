using log4net;
using System.Reflection;

namespace ComplaintManagement.Web.Helpers
{
    /// <summary>
    /// Helper class for logging across the application
    /// </summary>
    public static class LogHelper
    {
        private static readonly ILog auditLog = LogManager.GetLogger("AuditLogger");
        private static readonly ILog performanceLog = LogManager.GetLogger("PerformanceLogger");

        /// <summary>
        /// Get logger for a specific class
        /// </summary>
        public static ILog GetLogger(System.Type type)
        {
            return LogManager.GetLogger(type);
        }

        /// <summary>
        /// Log audit trail information
        /// </summary>
        public static void LogAudit(string message)
        {
            auditLog.Info(message);
        }

        /// <summary>
        /// Log audit trail with user context
        /// </summary>
        public static void LogAudit(string username, string action, string details)
        {
            auditLog.Info($"User: {username} | Action: {action} | Details: {details}");
        }

        /// <summary>
        /// Log performance metrics
        /// </summary>
        public static void LogPerformance(string operation, long milliseconds)
        {
            performanceLog.Info($"Operation: {operation} | Duration: {milliseconds}ms");
        }

        /// <summary>
        /// Log performance with additional context
        /// </summary>
        public static void LogPerformance(string operation, long milliseconds, string additionalInfo)
        {
            performanceLog.Info($"Operation: {operation} | Duration: {milliseconds}ms | Info: {additionalInfo}");
        }
    }
}
