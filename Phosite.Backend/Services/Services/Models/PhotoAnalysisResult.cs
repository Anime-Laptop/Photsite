
namespace Phosite.Backend.Models;

public class PhotoAnalysisResult
{
    public int OverallScore { get; set; }

    public string Conclusion { get; set; } = string.Empty;

    public IndicatorResult Focus { get; set; } = new();
    public IndicatorResult Exposure { get; set; } = new();
    public IndicatorResult Geometry { get; set; } = new();
    public IndicatorResult Perspective { get; set; } = new();
    public IndicatorResult Composition { get; set; } = new();
    public IndicatorResult Atmosphere { get; set; } = new();
    public IndicatorResult Concept { get; set; } = new();
}

public class IndicatorResult
{
    public int Score { get; set; }

    public string Comment { get; set; } = string.Empty;

    public List<string> Strengths { get; set; } = new();

    public List<string> Improvements { get; set; } = new();
}
