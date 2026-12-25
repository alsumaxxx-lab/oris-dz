using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.HtmlTemplating.UnitTests.Renderers;

[TestClass]
public sealed class HtmlTemplateRendererTests
{
    

    [TestMethod]
    public void RenderFromString_ValidProperty_ReplacesPlaceholder()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string template = "<h1>${Name}</h1>";
        var model = new { Name = "Alex" };

        
        string result = renderer.RenderFromString(template, model);

        
        Assert.AreEqual("<h1>Alex</h1>", result);
    }

    [TestMethod]
    public void RenderFromString_MultipleProperties_ReplacesAllPlaceholders()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string template = "<p>${Name}, ${Age} лет</p>";
        var model = new { Name = "Alex", Age = 20 };

        
        string result = renderer.RenderFromString(template, model);

        
        Assert.AreEqual("<p>Alex, 20 лет</p>", result);
    }

    [TestMethod]
    public void RenderFromString_RepeatedProperty_ReplacesEveryOccurrence()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string template = "<p>${Name}</p><p>Повтор: ${Name}</p>";
        var model = new { Name = "Alex" };

        
        string result = renderer.RenderFromString(template, model);

        
        Assert.AreEqual("<p>Alex</p><p>Повтор: Alex</p>", result);
    }

    [TestMethod]
    public void RenderFromString_NestedProperty_ReplacesValueFromInnerObject()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string template = "<p>${User.Name}</p>";
        var model = new { User = new { Name = "Alex" } };

        
        string result = renderer.RenderFromString(template, model);

        
        Assert.AreEqual("<p>Alex</p>", result);
    }

    [TestMethod]
    public void RenderFromString_EmptyTemplate_ReturnsEmptyString()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        var model = new { Name = "Alex" };

        
        string result = renderer.RenderFromString("", model);

        
        Assert.AreEqual("", result);
    }

    

    [TestMethod]
    public void RenderFromString_IfTrueCondition_RendersIfBlock()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string template = "$if(IsActive)<p>Активен</p>$endif";
        var model = new { IsActive = true };

        
        string result = renderer.RenderFromString(template, model);

        
        Assert.AreEqual("<p>Активен</p>", result);
    }

    [TestMethod]
    public void RenderFromString_IfFalseConditionWithoutElse_RendersNothing()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string template = "$if(IsActive)<p>Активен</p>$endif";
        var model = new { IsActive = false };

        
        string result = renderer.RenderFromString(template, model);

        
        Assert.AreEqual("", result);
    }

    [TestMethod]
    public void RenderFromString_IfElseFalseCondition_RendersElseBlock()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string template = "$if(IsActive)<p>Активен</p>$else<p>Неактивен</p>$endif";
        var model = new { IsActive = false };

        
        string result = renderer.RenderFromString(template, model);

        
        Assert.AreEqual("<p>Неактивен</p>", result);
    }

    

    [TestMethod]
    public void RenderFromString_ForeachMultipleItems_RendersAllOfThem()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string template = "$foreach(var item in Items)<li>${item.Name}</li>$endfor";
        var model = new
        {
            Items = new[] { new { Name = "Pen" }, new { Name = "Book" } },
        };

        
        string result = renderer.RenderFromString(template, model);

        
        Assert.AreEqual("<li>Pen</li><li>Book</li>", result);
    }

    [TestMethod]
    public void RenderFromString_ForeachEmptyCollection_RendersNothing()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string template = "$foreach(var item in Items)<li>${item.Name}</li>$endfor";
        var model = new { Items = Array.Empty<object>() };

        
        string result = renderer.RenderFromString(template, model);

        
        Assert.AreEqual("", result);
    }

    

    [TestMethod]
    public void RenderFromString_NestedIfStatements_RendersInnerBranchMatchingBothConditions()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string template =
            "$if(IsActive)" +
                "outer-yes" +
                "$if(IsAdmin)inner-yes$else inner-no$endif" +
            "$else" +
                "outer-no" +
            "$endif";
        var model = new { IsActive = true, IsAdmin = true };

        
        string result = renderer.RenderFromString(template, model);

        
        Assert.AreEqual("outer-yesinner-yes", result);
    }

    [TestMethod]
    public void RenderFromString_NestedForeachLoops_RendersAllCombinations()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string template =
            "$foreach(var group in Groups)" +
                "[${group.Name}:" +
                "$foreach(var member in group.Members)" +
                    "${member.Name};" +
                "$endfor" +
                "]" +
            "$endfor";
        var model = new
        {
            Groups = new[]
            {
                new { Name = "A", Members = new[] { new { Name = "Alex" }, new { Name = "Ivan" } } },
                new { Name = "B", Members = new[] { new { Name = "Marina" } } },
            },
        };

        
        string result = renderer.RenderFromString(template, model);

        
        Assert.AreEqual("[A:Alex;Ivan;][B:Marina;]", result);
    }

    [TestMethod]
    public void RenderFromString_IfInsideForeach_RendersPerItemCondition()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string template =
            "$foreach(var user in Users)" +
                "$if(user.IsActive)" +
                    "${user.Name}:активен;" +
                "$else" +
                    "${user.Name}:неактивен;" +
                "$endif" +
            "$endfor";
        var model = new
        {
            Users = new[]
            {
                new { Name = "Alex", IsActive = true },
                new { Name = "Marina", IsActive = false },
            },
        };

        
        string result = renderer.RenderFromString(template, model);

        
        Assert.AreEqual("Alex:активен;Marina:неактивен;", result);
    }

    

    [TestMethod]
    public void RenderFromFile_ExistingTemplateFile_RendersItsContent()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string templatePath = Path.Combine(Path.GetTempPath(), "render-from-file-" + Guid.NewGuid() + ".html");
        File.WriteAllText(templatePath, "<p>${Name}</p>");
        var model = new { Name = "Alex" };

        try
        {
            
            string result = renderer.RenderFromFile(templatePath, model);

            
            Assert.AreEqual("<p>Alex</p>", result);
        }
        finally
        {
            File.Delete(templatePath);
        }
    }

    [TestMethod]
    public void RenderToFile_ValidTemplate_WritesResultToDiskAndReturnsIt()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string inputPath = Path.Combine(Path.GetTempPath(), "render-to-file-input-" + Guid.NewGuid() + ".html");
        string outputPath = Path.Combine(Path.GetTempPath(), "render-to-file-output-" + Guid.NewGuid() + ".html");
        File.WriteAllText(inputPath, "<p>${Name}</p>");
        var model = new { Name = "Alex" };

        try
        {
            
            string result = renderer.RenderToFile(inputPath, outputPath, model);

            
            Assert.AreEqual("<p>Alex</p>", result);
            Assert.IsTrue(File.Exists(outputPath));
            Assert.AreEqual("<p>Alex</p>", File.ReadAllText(outputPath));
        }
        finally
        {
            File.Delete(inputPath);
            if (File.Exists(outputPath))
                File.Delete(outputPath);
        }
    }

    

    [TestMethod]
    public void RenderFromString_MissingEndIf_ThrowsTemplateParseException()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string template = "$if(IsActive)<p>Активен</p>";
        var model = new { IsActive = true };

        
        Assert.ThrowsExactly<TemplateParseException>(() => renderer.RenderFromString(template, model));
    }

    [TestMethod]
    public void RenderFromString_MissingEndFor_ThrowsTemplateParseException()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string template = "$foreach(var item in Items)<li>${item.Name}</li>";
        var model = new { Items = new[] { new { Name = "Pen" } } };

        
        Assert.ThrowsExactly<TemplateParseException>(() => renderer.RenderFromString(template, model));
    }

    [TestMethod]
    public void RenderFromString_UnknownProperty_ThrowsTemplateParseException()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string template = "<p>${DoesNotExist}</p>";
        var model = new { Name = "Alex" };

        
        Assert.ThrowsExactly<TemplateParseException>(() => renderer.RenderFromString(template, model));
    }

    [TestMethod]
    public void RenderFromString_ForeachOnNonCollectionProperty_ThrowsTemplateParseException()
    {
        
        IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();
        string template = "$foreach(var item in Name)<li>${item}</li>$endfor";
        var model = new { Name = "Alex" };

        
        Assert.ThrowsExactly<TemplateParseException>(() => renderer.RenderFromString(template, model));
    }
}
