using System.Globalization;
using System.Text;
using CLibrary.Menus;
using CLibrary.Services;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var books = new BookService();
var customers = new CustomerService();
var orders = new OrderService(books, customers);
var auth = new AuthService();
var screens = new AuthScreens(auth, customers);

new WelcomeMenu(auth, screens, books, customers, orders).Start();
