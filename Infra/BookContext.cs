using Core;
using Microsoft.EntityFrameworkCore;

namespace Infra
{
    public class BookContext:DbContext
    {
        public BookContext(DbContextOptions<BookContext> opt) : base(opt) { }
        public DbSet<BookStore> BookStores { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<MainCategory> MainCategories { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Book> Books { get; set; }

        public DbSet<Author> Authors { get; set; }
        public DbSet<DispatchAgency> DispatchAgencies { get; set; }
        public DbSet<OrderDet> OrderDets { get; set; }
        public DbSet<OrderDispatch> OrderDispatches { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<OrderPayment> OrderPayments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BookStore>().HasData(
                new BookStore()
                {
                    BookStoreId=1,
                    StoreName="Book",
                    Address="Akurdi Pune",
                    EmailId="Sevika@gmail.com",
                    MobileNo="9820599012",
                    Password="abcd",
                    WebsiteUrl="https://www.ritechpune.com"
                });
            modelBuilder.Entity<MainCategory>().HasData(
                new MainCategory()
                {
                    MainCategoryId = 1,
                    MainCategoryName = "History",
                },
                 new MainCategory()
                 {
                     MainCategoryId = 2,
                     MainCategoryName = "Religious",
                 },
                  new MainCategory()
                  {
                      MainCategoryId = 3,
                      MainCategoryName = "Maths",
                  });
            modelBuilder.Entity<SubCategory>().HasData(
                new SubCategory() { SubCategoryId=1,MainCategoryId=1,SubCategoryName="India after Gandhi"},
                new SubCategory() { SubCategoryId = 2, MainCategoryId = 1, SubCategoryName = "Our-Pasts" },
                new SubCategory() { SubCategoryId = 3, MainCategoryId = 2, SubCategoryName = " Ramayan" },
                new SubCategory() { SubCategoryId = 4, MainCategoryId = 2, SubCategoryName = "MahaBharat"},
                new SubCategory() { SubCategoryId = 5, MainCategoryId = 3, SubCategoryName = "Statics" },
                new SubCategory() { SubCategoryId = 6, MainCategoryId = 3, SubCategoryName = "Algebra" }

                );
        }






    }
}
