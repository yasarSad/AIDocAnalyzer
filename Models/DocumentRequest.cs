namespace AIDocAnalyzer.Models
{
    public class DocumentRequest
    {
        public string Text { get; set; } = string.Empty;
        public string Task { get; set; } = "summarize"; // summarize, sentiment, keywords
    }

    public class DocumentResponse
    {
        public string OriginalText { get; set; } = string.Empty;
        public string Result { get; set; } = string.Empty;
        public string Task { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public DateTime ProcessedAt { get; set; }
    }

    public class HuggingFaceRequest
    {
        public string[] Inputs { get; set; } = Array.Empty<string>();
    }

    public class HuggingFaceResponse
    {
        public string Summary_text { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public double Score { get; set; }
    }
}