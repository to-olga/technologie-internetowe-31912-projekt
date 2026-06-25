namespace PetHealthHistory.Data;

public class LabTestResult
{
    public int Id { get; set; }

    public string TestName { get; set; }

    public string Value { get; set; }

    public string? NormalRange { get; set; }

    public bool InNormalRange { get; set; }

    public int LabTestId { get; set; }

    public LabTestResult() { }

    public LabTestResult(string testName, string value, string? normalRange, bool inNormalRange)
    {
        TestName = testName;
        Value = value;
        NormalRange = normalRange;
        InNormalRange = inNormalRange;
    }
}
