using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.AxHost;

namespace FinalProject
{
    //Created by Sai Rama Chandra Rao Adavi and Kaveri
    internal class ItemsIntermediary
    {
        public string DbError { get; set; }

        public DataTable GetItems()
        {

            try
            {
                ECommerceDataClass ecData = new ECommerceDataClass();
                String sqlString = "Select p.ProductId,p.ProductName,p.Price,p.MDate,p.VendorId,v.VendorName,v.Country from Product p join Vendor v on p.VendorId=v.VendorId;";

                return ecData.GetDataTable(sqlString);
            }//try block
            catch (Exception ex)
            {
                DbError = ex.Message;
                return null;
            }//catch
        }//GetItems

        public int InsertProduct(String productName, int price, System.DateTime mDate, int vendorId)
        {
            try
            {
                string insertQuery = "Insert into Product(ProductName,Price,MDate,VendorId) values(@ProductName, @Price, @MDate, @VendorId)";

                SqlParameter[] sqlParameters =
                {
                    new SqlParameter("@ProductName",SqlDbType.VarChar),
                    new SqlParameter("@Price",SqlDbType.Int),
                    new SqlParameter("@MDate",SqlDbType.Date),
                    new SqlParameter("@VendorId",SqlDbType.Int)
                }; //sqlParameters
                sqlParameters[0].Value = productName;
                sqlParameters[1].Value = price;
                sqlParameters[2].Value = mDate;
                sqlParameters[3].Value = vendorId;

                ECommerceDataClass ecDataClass = new ECommerceDataClass();
                return ecDataClass.ExecNonQuery(insertQuery, CommandType.Text, sqlParameters);


            }//try block
            catch (Exception ex)
            {
                DbError = ex.Message;
                return 0;
            }//catch
        }//InsertProduct

        public int DeleteRow(String productName)
        {
            try
            {
                string deleteQuery = "Delete from Product where ProductName=@productName";

                SqlParameter[] sqlParameters =
                {
                    new SqlParameter("@productName",SqlDbType.VarChar),

                };//sqlParameters
                sqlParameters[0].Value = productName;


                ECommerceDataClass ecDataClass = new ECommerceDataClass();
                return ecDataClass.ExecNonQuery(deleteQuery, CommandType.Text, sqlParameters);

            }//try block
            catch (Exception ex)
            {
                DbError = ex.Message;
                return 0;
            }//catch
        }//DeleteRow


        public int UpdateProduct(int productId, String productName, int price, DateTime mDate, int vendorId)
        {
            try
            {
                string updateQuery =
                    "UPDATE Product SET ProductName=@productName, Price=@price, MDate=@mdate, VendorId=@vendorId WHERE ProductId=@id";

                SqlParameter[] sqlParameters =
                {
                    new SqlParameter("@productName", SqlDbType.Text) { Value = productName },
                    new SqlParameter("@price", SqlDbType.Int) { Value = price },
                    new SqlParameter("@mdate", SqlDbType.Date) { Value = mDate },
                    new SqlParameter("@vendorId", SqlDbType.Int) { Value = vendorId },
                    new SqlParameter("@id", SqlDbType.Int) { Value = productId }
                };

                ECommerceDataClass ec = new ECommerceDataClass();
                return ec.ExecNonQuery(updateQuery, CommandType.Text, sqlParameters);
            }
            catch (Exception ex)
            {
                DbError = ex.Message;
                return 0;
            }
        }
        //UpdateProduct


        public DataTable BuyQuery(String productName)
        {
            try
            {
                string buyQuery = "SELECT Price FROM Product WHERE ProductName = productName";

                SqlParameter[] param = { new SqlParameter("productName", SqlDbType.VarChar) };
                //param.Value = productName;

                ECommerceDataClass ecDataClass = new ECommerceDataClass();
                return ecDataClass.GetDataTable(buyQuery );
            }//try blcok
            catch (Exception ex)
            {
                DbError = ex.Message;
                return null;
            }//catch
        }//sqlParameters
    }//ItemsIntermediary
}//namespace

