using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    //Created by Sai Rama Chandra Rao Adavi and Kaveri
    internal class ECommerceDataClass
    {
        private SqlConnection ECommerceConnection;

        string ECommerceConnString = ConfigurationManager.ConnectionStrings["FinalProject.Properties.Settings.ConnString"].ConnectionString;

        private SqlConnection GetConnection()
        {
            if (ECommerceConnection == null)
            {
                ECommerceConnection = new SqlConnection(ECommerceConnString);
            }//if block 
            return ECommerceConnection;
        }//GetConnection()

        private void OpenConnection()
        {
            if (ECommerceConnection.State == ConnectionState.Closed)
            {
                ECommerceConnection.Open();
            }//if block
        }//OpenConnection()

        public void CloseConnection()
        {
            ECommerceConnection.Close();
        }//CloseConnection()

        public DataTable GetDataTable(string selectQuery)
        {
            try
            {
                DataTable productTable = new DataTable();
                SqlCommand sqlCommand = new SqlCommand(selectQuery, this.GetConnection());
                using (SqlDataAdapter ecDA = new SqlDataAdapter(sqlCommand))
                {
                    ecDA.Fill(productTable);
                }
                return productTable;

            }//try block
            catch (Exception ex)
            {
                throw ex;
            }//catch block
            finally {
                this.CloseConnection(); 
            }//finally block

        }//GetDataTable()

        public int ExecNonQuery(string procNameOrQuery, CommandType cmdType,params SqlParameter[] sqlParams)
        {
            SqlCommand sqlCommand = new SqlCommand(procNameOrQuery, this.GetConnection());
            sqlCommand.CommandType = cmdType;

            foreach (SqlParameter param in sqlParams)
            {
                sqlCommand.Parameters.Add(param);
            }//foreach
            try
            {
                this.OpenConnection();
                return sqlCommand.ExecuteNonQuery();
            }//try block
            catch (Exception ex)
            {
                throw ex;
            }//catch
            finally 
            {
                this.CloseConnection();
            }//finally

        }//ExecNonQuery
    }// ECommerceDataClass
}//namespace
