using MySql.Data.MySqlClient;
using System.Data;
using Todo_Application.Model;

namespace Todo_Application
{
    public class APILogic
    {
        private readonly string _connectionString;

        public APILogic(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("TODO_APP");
        }

        private MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        public void InsertUser(APIModel usersModelobj)
        {
            using (MySqlConnection con = GetConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand("InsertOfUser_SP", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("p_Tittle", usersModelobj.Tittle);
                    cmd.Parameters.AddWithValue("p_Description", usersModelobj.Description);
                    cmd.Parameters.AddWithValue("p_Link", usersModelobj.Link);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        public List<APIModel> ListOfUsers()
        {
            List<APIModel> listOfUsersObj = new List<APIModel>();
            try
            {
                using (MySqlConnection con = GetConnection())
                {
                    MySqlCommand cmd = new MySqlCommand("ListOfUser_SP", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    foreach (DataRow dr in dt.Rows)
                    {
                        APIModel user = new APIModel()
                        {
                            UserID = Convert.ToInt32(dr["UserID"]),
                            Tittle = Convert.ToString(dr["Tittle"]),
                            Description = Convert.ToString(dr["Description"]),
                            Link = Convert.ToString(dr["Link"])
                        };
                        listOfUsersObj.Add(user);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return listOfUsersObj;
        }

        public void UpdateUser(APIModel userObj)
        {
            using (MySqlConnection con = GetConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand("UpdateTrainer", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("p_UserID", userObj.UserID);
                    cmd.Parameters.AddWithValue("p_Title", userObj.Tittle);
                    cmd.Parameters.AddWithValue("p_Description", userObj.Description);
                    cmd.Parameters.AddWithValue("p_Link", userObj.Link);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        public void DeleteUser(int id)
        {
            using (MySqlConnection con = GetConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand("DeleteOfUsers", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("p_UserID", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }
    }
}
