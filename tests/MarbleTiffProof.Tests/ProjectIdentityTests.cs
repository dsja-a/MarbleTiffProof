using MarbleTiffProof.Core;

namespace MarbleTiffProof.Tests;

public sealed class ProjectIdentityTests
{
    [Fact]
    public void Name_ShouldMatchExpectedProjectName()
    {
        Assert.Equal("MarbleTiffProof", ProjectIdentity.Name);
    }

    [Fact]
    public void Stage_ShouldIdentifyTechnicalValidation()
    {
        Assert.Equal("TechnicalValidation", ProjectIdentity.Stage);
    }
}
