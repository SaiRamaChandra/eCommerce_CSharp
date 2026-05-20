using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    //Created by Sai Rama Chandra Rao Adavi and Kaveri
    internal class VendorIntermediary
    {
        public String LastError {  get; set; }
        public DataTable GetVendor(){
            ECommerceDataClass eCommerceDataClass = new ECommerceDataClass();
            String vendorQuery = "Select VendorId,VendorName from Vendor;";
            try
            {
                return eCommerceDataClass.GetDataTable(vendorQuery);

            }//try block
            catch (Exception ex)
            {
                LastError = ex.Message;
                return null;
            }//catch
        }//GetVendor

        public int DeleteRow(String vendorName)
        {
            try
            {
                string deleteQuery = "Delete from Vendor where VendorName=@vendorName";

                SqlParameter[] sqlParameters =
                {
                    new SqlParameter("@vendorName",SqlDbType.VarChar),

                };//sqlParameters
                sqlParameters[0].Value = vendorName;


                ECommerceDataClass ecDataClass = new ECommerceDataClass();
                return ecDataClass.ExecNonQuery(deleteQuery, CommandType.Text, sqlParameters);

            }//try block
            catch (Exception ex)
            {
                LastError = ex.Message;
                return 0;
            }//catch
        }//DeleteRow
    }//VendorIntermediary
}//namespace
