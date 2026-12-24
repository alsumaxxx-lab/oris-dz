using System.Text;
using ConsoleApp.Models;
using MiniTemplateEngine;


Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

IHtmlTemplateRenderer renderer = new HtmlTemplateRenderer();

var user = new User("Алсу", "11-541", 19, false);
string userTemplate =
    "<p>Имя: ${Name}</p><p>группа: ${Group}</p><p>возраст: ${Age}</p><p>пол: ${IsActive}</p>";
Console.WriteLine(renderer.RenderFromString(userTemplate, user));

var pen = new Pen("pen", "синяя", "155мм", 35);
string penTemplate =
    "<p>Название: ${Name}</p><p>цвет: ${Colour}</p><p>размер: ${Size}</p><p>цена ${Price}</p>";
Console.WriteLine(renderer.RenderFromString(penTemplate, pen));

var pen2 = new Pen("pen2", "красный", "146мм", 46);
var order = new Order(user, new List<Pen> { pen, pen2 }, isPaid: true);
string orderTemplate =
    "<p>Имя: ${Buyer.Name}</p>" +
    "$if(IsPaid)<p>Заказ оплачен</p>$else<p>Ожидает оплаты</p>$endif" +
    "$foreach(var item in Items)<p>Товар: ${item.Name}, цена: ${item.Price}</p>$endfor";
Console.WriteLine(renderer.RenderFromString(orderTemplate, order));
