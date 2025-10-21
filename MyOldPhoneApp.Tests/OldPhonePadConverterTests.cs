namespace MyOldPhoneApp.Tests;

public class OldPhonePadConverterTests
{
    [Fact]
    public void OldPhonePad_SimpleWord_ReturnsCorrectString()
    {
        // Arrange
        string input = "4433555 555666#";
        string expected = "HELLO";

        // Act
        string actual = OldPhonePadConverter.OldPhonePad(input);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void OldPhonePad_NullInput_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => OldPhonePadConverter.OldPhonePad(null!));
    }

    [Theory]
    [InlineData("33#", "E")]
    [InlineData("#", "")]
    [InlineData("227*#", "B")]
    [InlineData("8 88777444666*664#", "TURING")]
    [InlineData("222 22#", "CB")]
    [InlineData("222 22", "")] // Test for no '#'
    [InlineData("11144 111#", "(H)")] // Test for smart parenthesis
    [InlineData("1#", "&")]
    [InlineData("1111#", "&")] // Test wrap-around
    [InlineData("44 *#", "")]         // delete the 'H' after the space
    [InlineData("4433*#", "H")]        // delete the 'E' after the different key press
    [InlineData("44* *#", "")]        // delete 'H', then do nothing
    [InlineData("44044#", "H H")]     // Tests the '0' key for a space
    
    public void OldPhonePad_VariousInputs_ReturnsExpectedOutput(string input, string expected)
    {

        // Act
        string actual = OldPhonePadConverter.OldPhonePad(input);

        // Assert
        Assert.Equal(expected, actual);
    }
}
