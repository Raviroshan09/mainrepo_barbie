using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesigner.EditorTools
{
    public enum ReportEntryType { Success, Warning, Error }

    public struct ReportEntry
    {
        public ReportEntryType type;
        public string message;

        public ReportEntry(ReportEntryType type, string message)
        {
            this.type = type;
            this.message = message;
        }

        public override string ToString()
        {
            string prefix = type switch
            {
                ReportEntryType.Success => "✅",
                ReportEntryType.Warning => "⚠️",
                ReportEntryType.Error => "❌",
                _ => ""
            };
            return $"{prefix} {message}";
        }
    }

    public class ValidationReporter
    {
        private readonly List<ReportEntry> entries = new List<ReportEntry>();

        public int SuccessCount { get; private set; }
        public int WarningCount { get; private set; }
        public int ErrorCount { get; private set; }
        public bool HasErrors => ErrorCount > 0;
        public IReadOnlyList<ReportEntry> Entries => entries;

        public void Success(string message)
        {
            entries.Add(new ReportEntry(ReportEntryType.Success, message));
            SuccessCount++;
        }

        public void Warning(string message)
        {
            entries.Add(new ReportEntry(ReportEntryType.Warning, message));
            WarningCount++;
            Debug.LogWarning($"[AIContentPipeline] {message}");
        }

        public void Error(string message)
        {
            entries.Add(new ReportEntry(ReportEntryType.Error, message));
            ErrorCount++;
            Debug.LogError($"[AIContentPipeline] {message}");
        }

        public void Clear()
        {
            entries.Clear();
            SuccessCount = 0;
            WarningCount = 0;
            ErrorCount = 0;
        }

        public string GetSummary()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("=== AI Content Pipeline Report ===");
            sb.AppendLine();

            foreach (var entry in entries)
                sb.AppendLine(entry.ToString());

            sb.AppendLine();
            sb.AppendLine($"Summary: {SuccessCount} success, {WarningCount} warnings, {ErrorCount} errors");
            return sb.ToString();
        }
    }
}
