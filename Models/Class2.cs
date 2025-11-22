using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace WebApplication20.Models
{
    public class EmpRepository
    {
        string constr = ConfigurationManager.ConnectionStrings["getcon"].ToString();
        public void AddEmp(EmpModel obj)
        {
            SqlConnection con = new SqlConnection(constr);
            try
            {
                con.Open();
                SqlCommand com = new SqlCommand("sp_add", con);
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@empid", obj.EmpId);
                /*EmpId property in the modelclass      @empid is the parameter in the stored procedure*/
                com.Parameters.AddWithValue("@name", obj.Name);
                /*Name property in the modelclass       @name is the parameter in the stored procedure*/
                com.Parameters.AddWithValue("@city", obj.City);
                /*City property in the modelclass       @city is the parameter in the stored procedure*/
                com.Parameters.AddWithValue("@address", obj.Address);
                /*Address property in the modelclass    @address is the parameter in the stored procedure*/
                com.ExecuteNonQuery();
            }
            catch(SqlException ex)
            {
                throw new Exception("Record already exists", ex);
            }
            finally
            {
                con.Close();
            }
        }

        public List<EmpModel>GetAllEmployees()
        {
            SqlConnection con = new SqlConnection(constr);
            List<EmpModel> obj = new List<EmpModel>();
            SqlCommand com = new SqlCommand("sp_view", con);
            com.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(com);
            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            con.Close();
            foreach(DataRow dr in dt.Rows)
            {
                obj.Add(new EmpModel() { 
                    EmpId=Convert.ToInt32(dr["ID"]),            /*[ID]-Colomn name in the database table*/
                    Name =Convert.ToString(dr["EmpName"]),      /*[EmpName]-Colomn name in the database table*/
                    City =Convert.ToString(dr["City"]),         /*[City]-Colomn name in the database table*/
                    Address =Convert.ToString(dr["Address"])    /*[Address]-Colomn name in the database table*/
                });
            }
            return obj;
        }
        
        public void UpdateEmployee(EmpModel obj)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand com = new SqlCommand("sp_update", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@empid", obj.EmpId);
            com.Parameters.AddWithValue("@name", obj.Name);
            com.Parameters.AddWithValue("@city", obj.City);
            com.Parameters.AddWithValue("@address", obj.Address);
            con.Open();
            com.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteEmployee(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand com = new SqlCommand("sp_delete", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@empid", id);
            con.Open();
            com.ExecuteNonQuery();
            con.Close();
        }

        public bool CheckUser(string tusername,string tpassword)
        {
            string contr = ConfigurationManager.ConnectionStrings["getcon"].ToString();
            bool flag = false;
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand com = new SqlCommand("prc_users", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@uid", tusername);
            com.Parameters.AddWithValue("@pwd", tpassword);
            flag = Convert.ToBoolean(com.ExecuteScalar());
            con.Close();
            return flag;
        }

        public void AddUser(RegisterModel obj)
        {
            string constr = ConfigurationManager.ConnectionStrings["getcon"].ToString();
            SqlConnection con = new SqlConnection(constr);
            SqlCommand com = new SqlCommand("prc_add", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@uid", obj.UserName);
            com.Parameters.AddWithValue("@pwd", obj.Password);
            com.Parameters.AddWithValue("@email", obj.Email);
            com.Parameters.AddWithValue("@phone", obj.Phone);
            con.Open();
            com.ExecuteNonQuery();
            con.Close();
        }
    }
}