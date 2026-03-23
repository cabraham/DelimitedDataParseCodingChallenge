namespace DDP.Tests;

public class PatientDataParserTests
{

    private PatientDataParser sut;
    const string Header = "Firstname,Lastname,DateOfBirth,MedicalRecordNumber,VisitNumber,InsuranceProvider";
    public PatientDataParserTests()
    {
        sut = new PatientDataParser();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Rejects_EmptyRows(string row)
    {
        var lines = new[] { Header, row };
        var result = sut.ParseWithResults(lines);
        Assert.Equal(ParseFailureReason.EmptyRow, result.First().FailureReason);
        Assert.Null(result.First().Patient);
    }

    [Theory]
    [InlineData("John,1980-01-01,12345,98765,HealthCare Inc.")]
    [InlineData("John,Doe,12345,98765,HealthCare Inc.")]
    [InlineData("John,1980-01-01,12345,98765")]
    public void Rejects_Invalid_Number_Of_Fields(string row)
    {
        var lines = new[] { Header, row };
        var result = sut.ParseWithResults(lines);

        Assert.Equal(ParseFailureReason.InvalidFieldCount, result.First().FailureReason);
        Assert.Null(result.First().Patient);
    }

    [Theory]
    [InlineData("John,Doe,1980-01-01,12345,-500,HealthCare Inc.")]
    [InlineData("John,Doe,1980-01-01,12345,0,HealthCare Inc.")]
    [InlineData("John,Doe,1980-01-01,12345,9999,HealthCare Inc.")]
    [InlineData("John,Doe,1980-01-01,12345,100001,HealthCare Inc.")]
    public void Rejects_Invalid_VisitNumber(string row)
    {
        var lines = new[] { Header, row };
        var result = sut.ParseWithResults(lines);

        Assert.Equal(ParseFailureReason.InvalidVisitNumber, result.First().FailureReason);
        Assert.Null(result.First().Patient);
    }

    [Theory]
    [InlineData("Eve,Wilson,1995-0-25,33445,87653,HealthyLife")]
    [InlineData("Eve,Wilson,1995-13-25,33445,87653,HealthyLife")]
    [InlineData("Eve,Wilson,,33445,87653,HealthyLife")]
    [InlineData("Eve,Wilson,invaliddate,33445,87653,HealthyLife")]
    public void Rejects_Invalid_DateOfBirth(string row)
    {
        var lines = new[] { Header, row };
        var result = sut.ParseWithResults(lines);
        Assert.Equal(ParseFailureReason.InvalidDateOfBirth, result.First().FailureReason);
        Assert.Null(result.First().Patient);
    }

    [Theory]
    [InlineData("John,Doe,1980-01-01,12345,55455,HealthCare Inc.", "John", "Doe", "1980-01-01",12345u, 55455u, "HealthCare Inc.")]
    [InlineData("Frank,Garcia,1970-12-11,55667,99999,CareFirst", "Frank", "Garcia", "1970-12-11", 55667u, 99999u, "CareFirst")]
    public void Parses_Valid_Patient_Row(string row, string expectedFirstname, string expectedLastname, string expectedDateOfBirth, 
        uint expectedMedicalRecordNumber, uint expectedVisitNumber, string expectedInsuranceProvider)
    {
        var lines = new[] { Header, row };
        var result = sut.ParseWithResults(lines);

        Assert.True(result.First().Success);
        Assert.NotNull(result.First().Patient);
        var patient = result.First().Patient;

        Assert.Equal(expectedFirstname, patient.Firstname);
        Assert.Equal(expectedLastname, patient.Lastname);
        Assert.Equal(DateTime.Parse(expectedDateOfBirth), patient.DateOfBirth);
        Assert.Equal(expectedVisitNumber, patient.VisitNumber);
        Assert.Equal(expectedInsuranceProvider, patient.InsuranceProvider);

    }

    [Fact]
    public void ParseReturnsOnlyValidRecords()
    {
        var data = new string[]
        {
            Header, 
            "John,Doe,1980-01-01,12345,11111,HealthCare Inc.",
            "Jane,Smith,1990-05-15,67890,22222,Wellness Co.",
            "Alice,Johnson,1975-09-30,65432,33333,Medicare",
            "Bob,Brown,1985-12-20,98765,4444,HealthPlus", //invalid
            "Charlie,Davis,2000-07-07,11223,55231,GoodHealth",
            "Eve,Wilson,1980-0-01,12345,11111,HealthCare Inc.", //invalid
            "Frank,Garcia,1980-13-01,12345,11111,HealthCare Inc.", //invalid
            "Grace,1980-01-01,12345,11111,HealthCare Inc.", //invalid
            "Hank,Martinez,1992-02-14,99001,99999,HealthSecure"
        };

        var patients = sut.Parse(data);
        Assert.Equal(5, patients.Count);
    }
}
