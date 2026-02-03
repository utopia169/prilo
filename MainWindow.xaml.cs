using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using System.Data.Entity;
using System.Runtime.Remoting.Contexts;

namespace prilo
{
    public class Nook
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
    }

    class UserContext : DbContext
    {
        public UserContext() : base("prilo")
        { }

        public DbSet<Nook> Books { get; set; }
    }
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            using (UserContext db = new UserContext())
            {
                Nook book1 = new Nook { Name = "Граф Монтекристо", Price = 123 };
                Nook book2 = new Nook { Name = "Властелин колец", Price = 267 };
                Nook book3 = new Nook { Name = "Три кота", Price = 125 };

                db.Books.Add(book1);
                db.Books.Add(book2);
                db.Books.Add(book3);

                db.SaveChanges();
            }
        }
    }
}