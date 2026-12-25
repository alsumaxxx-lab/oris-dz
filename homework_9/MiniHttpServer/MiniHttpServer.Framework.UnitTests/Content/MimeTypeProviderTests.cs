using MiniHttpServer.Framework.Content;

namespace MiniHttpServer.Framework.UnitTests.Content;

[TestClass]
public sealed class MimeTypeProviderTests
{
    [TestMethod]
    public void GetContentType_HtmlExtension_ReturnsTextHtml()
    {
        
        string extension = ".html";

        
        string result = MimeTypeProvider.GetContentType(extension);

        
        Assert.AreEqual("text/html; charset=utf-8", result);
    }

    [TestMethod]
    public void GetContentType_ExtensionWithoutLeadingDot_ReturnsSameMimeTypeAsWithDot()
    {
        
        string withDot = ".css";
        string withoutDot = "css";

        
        string resultWithDot = MimeTypeProvider.GetContentType(withDot);
        string resultWithoutDot = MimeTypeProvider.GetContentType(withoutDot);

        
        Assert.AreEqual(resultWithDot, resultWithoutDot);
    }

    [TestMethod]
    public void GetContentType_UnknownExtension_ReturnsOctetStream()
    {
        
        string extension = ".unknown-extension";

        
        string result = MimeTypeProvider.GetContentType(extension);

        
        Assert.AreEqual("application/octet-stream", result);
    }

    [TestMethod]
    public void GetContentType_UpperCaseExtension_IsTreatedCaseInsensitively()
    {
        
        string lowerCase = ".png";
        string upperCase = ".PNG";

        
        string lowerResult = MimeTypeProvider.GetContentType(lowerCase);
        string upperResult = MimeTypeProvider.GetContentType(upperCase);

        
        Assert.AreEqual(lowerResult, upperResult);
    }

    [TestMethod]
    public void GetContentType_EmptyExtension_ReturnsOctetStream()
    {
        
        string extension = "";

        
        string result = MimeTypeProvider.GetContentType(extension);

        
        Assert.AreEqual("application/octet-stream", result);
    }
}
