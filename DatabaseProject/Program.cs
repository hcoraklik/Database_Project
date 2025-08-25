using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseProject
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region
            //Ado.net

            //Console.WriteLine("***** C# VERİ TABANLI ÜRÜN KATEGORİ BİLGİ SİSTEMİ *****");
            //Console.WriteLine();
            //Console.WriteLine();

            //string number;

            //Console.WriteLine("---------------------------------------------");
            //Console.WriteLine("1- Kategoriler");
            //Console.WriteLine("2- Ürünler");
            //Console.WriteLine("3- Siparişler");
            //Console.WriteLine("4- Çıkış Yap");
            //Console.Write("Lütfen getirmek istediğiniz tablo numarasını giriniz: ");
            //number = Console.ReadLine();
            //Console.WriteLine("---------------------------------------------");

            //SqlConnection connection = new SqlConnection("Data Source = localhost\\SQLEXPRESS; initial Catalog = Sql -1; integrated security = true");

            //connection.Open();
            //SqlCommand command = new SqlCommand("Select * From TblCategory", connection);
            //SqlDataAdapter adapter = new SqlDataAdapter(command);
            //DataTable dataTable = new DataTable();
            //adapter.Fill(dataTable);

            //connection.Close();
            //foreach(DataRow row in dataTable.Rows)
            //{
            //    foreach (var item in row.ItemArray)
            //    {
            //        Console.WriteLine(item.ToString());
            //    }
            //    Console.WriteLine();
            //}



            #endregion

            //CRUD --> CREATE-READ-UPDATE-DELETE 

            #region Kategori Ekleme İşlemi


            //Console.WriteLine("******Menü Sipariş İşlem Paneli******");
            //Console.WriteLine();

            //Console.WriteLine("-----------------------------------");
            //Console.WriteLine("Eklemek İstediğiniz Kategori Adı: ");
            //string categoryname = Console.ReadLine();

            //SqlConnection connection = new SqlConnection("Server=localhost\\SQLEXPRESS;Database=Sql -1;integrated security=true;");

            //connection.Open();

            //SqlCommand command = new SqlCommand("insert into TblCategory (CategoryName) values (@p1)", connection);

            //command.Parameters.AddWithValue("@p1", categoryname);
            //command.ExecuteNonQuery();
            //connection.Close();

            //Console.WriteLine("Kategori başarıyla eklendi!");

            #endregion

            #region Ürün Ekleme İşlemi

            //string productName;
            //decimal productPrice;
            ////bool productStatus;

            //Console.WriteLine("Ürün Adı: ");
            //productName = Console.ReadLine();
            //Console.WriteLine("Ürün Fiyatı: ");
            //productPrice = decimal.Parse(Console.ReadLine());

            //SqlConnection connection = new SqlConnection("Data Source =localhost\\SQLEXPRESS; Initial catalog =Sql -1;integrated security=true");
            //connection.Open();
            //SqlCommand command = new SqlCommand("insert into TblProduct (ProductName, ProductPrice,ProductStatus) values (@productName,@productPrice,@productStatus)", connection);
            //command.Parameters.AddWithValue("@productName", productName);
            //command.Parameters.AddWithValue("@productPrice", productPrice);
            //command.Parameters.AddWithValue("@productStatus", true);
            //command.ExecuteNonQuery();
            //connection.Close();
            //Console.WriteLine("Ürün eklemesi başarılı!");








            #endregion


            #region Ürün listeleme İşlemi

            //SqlConnection connection = new SqlConnection("Data Source =localhost\\SQLEXPRESS; Initial catalog =Sql -1;integrated security=true");

            //connection.Open();
            //SqlCommand command = new SqlCommand("Select * From tblProduct", connection);
            //SqlDataAdapter adapter = new SqlDataAdapter(command);
            //DataTable dataTable = new DataTable();
            //adapter.Fill(dataTable);
            //foreach (DataRow row in dataTable.Rows)
            //{
            //    foreach (var item in row.ItemArray)
            //    {
            //        Console.WriteLine(item.ToString() + " ");

            //    }
            //    Console.WriteLine();
            //}
            //connection.Close();



            #endregion

            #region Ürün Silme İşlemi

            //SqlConnection connection = new SqlConnection("Data Source =localhost\\SQLEXPRESS; Initial catalog =Sql -1;integrated security=true");
            //connection.Open();
            //SqlCommand command = new SqlCommand("Delete From TblProduct Where ProductId=@productId", connection);
            //command.Parameters.AddWithValue("@productId", productId);
            //command.ExecuteNonQuery();


            //connection.Close();
            //Console.WriteLine("Silme işlemi yapıldı.! ");

            #endregion

            #region Ürün Güncelleme İşlemi
              
            //Console.WriteLine(" Güncellenecek ürün ID: ");
            //int productId = int.Parse(Console.ReadLine());
            //Console.WriteLine("Güncellenecek Ürün Adı: ");
            //string productName = Console.ReadLine();
            //Console.WriteLine("Güncellenecek Ürün Fiyatı: ");
            //decimal productPrice = decimal.Parse(Console.ReadLine());

            //SqlConnection connection = new SqlConnection("Data Source =localhost\\SQLEXPRESS; Initial catalog =Sql -1;integrated security=true");
            //connection.Open();
            //SqlCommand command = new SqlCommand("Update TblProduct Set ProductName = @productName, ProductPrice=@productprice where ProductId=@productId", connection);
            //command.Parameters.AddWithValue("@productName", productName);
            //command.Parameters.AddWithValue("@productPrice", productPrice);
            //command.Parameters.AddWithValue("@productId", productId);
            //command.ExecuteNonQuery();

            //connection.Close();

            //Console.WriteLine("Güncelleme Başarılı");


            #endregion

            Console.Read();
        }
    }
}
