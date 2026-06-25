using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

// Part 3 - TaskManager class - handles all database operations for cybersecurity tasks
// connects to MySQL , creates the table if needed , and handles add / view / delete / complete

namespace CyberChatbot__Part2
{// start of namespace

    public class TaskManager
    {// start of class

        // global variable - MySQL connection string
        // update the server , database , username and password to match your MySQL setup
        private string connectionString = "Server=localhost;Database=cypher_db;Uid=root;Pwd=;";

        // constructor - creates the database table if it does not exist yet
        public TaskManager()
        {// start of constructor

            // create the table when the class is first created
            CreateTableIfNotExists();

        }// end of constructor

        // private method - creates the tasks table in MySQL if it does not already exist
        private void CreateTableIfNotExists()
        {// start of method CreateTableIfNotExists

            try
            {// start of try

                // create a new MySQL connection using the connection string
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {// start of using

                    // open the connection to the database
                    conn.Open();

                    // SQL to create the table with all needed columns
                    // IF NOT EXISTS means it wont fail if the table is already there
                    string sql = @"CREATE TABLE IF NOT EXISTS cyber_tasks (
                                    task_id INT AUTO_INCREMENT PRIMARY KEY,
                                    username VARCHAR(100) NOT NULL,
                                    title VARCHAR(255) NOT NULL,
                                    description TEXT,
                                    reminder_date DATE NULL,
                                    is_completed TINYINT(1) DEFAULT 0
                                  );";

                    // create a MySQL command with the SQL and the open connection
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {// start of using
                        // execute the SQL - no result needed
                        cmd.ExecuteNonQuery();
                    }// end of using

                }// end of using - connection auto closes here

            }// end of try
            catch (Exception ex)
            {// start of catch
                // log the error - app still runs even if DB fails
                System.Diagnostics.Debug.WriteLine("DB create table error: " + ex.Message);
            }// end of catch

        }// end of method CreateTableIfNotExists

        // public method - adds a new task to the database
        // returns true if successful , false if it fails
        public bool AddTask(CyberTask task)
        {// start of method AddTask

            try
            {// start of try

                // create a new MySQL connection
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {// start of using

                    // open the connection
                    conn.Open();

                    // SQL INSERT with parameters to prevent SQL injection
                    string sql = "INSERT INTO cyber_tasks (username, title, description, reminder_date, is_completed) " +
                                 "VALUES (@username, @title, @description, @reminder_date, @is_completed);";

                    // create the command
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {// start of using

                        // add parameters - this is safer than string concatenation
                        cmd.Parameters.AddWithValue("@username", task.Username);
                        cmd.Parameters.AddWithValue("@title", task.Title);
                        cmd.Parameters.AddWithValue("@description", task.Description);

                        // handle nullable reminder date
                        if (task.ReminderDate.HasValue)
                        {// start of if
                            cmd.Parameters.AddWithValue("@reminder_date", task.ReminderDate.Value);
                        }// end of if
                        else
                        {// start of else
                            cmd.Parameters.AddWithValue("@reminder_date", DBNull.Value);
                        }// end of else

                        cmd.Parameters.AddWithValue("@is_completed", task.IsCompleted ? 1 : 0);

                        // execute the insert
                        cmd.ExecuteNonQuery();

                        // return true - task saved successfully
                        return true;

                    }// end of using cmd

                }// end of using conn

            }// end of try
            catch (Exception ex)
            {// start of catch
                System.Diagnostics.Debug.WriteLine("DB add task error: " + ex.Message);
                return false;
            }// end of catch

        }// end of method AddTask

        // public method - gets all tasks for a specific user from the database
        // returns a list of CyberTask objects
        public List<CyberTask> GetTasksForUser(string username)
        {// start of method GetTasksForUser

            // create an empty list to hold the results
            List<CyberTask> tasks = new List<CyberTask>();

            try
            {// start of try

                // create a new MySQL connection
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {// start of using

                    // open the connection
                    conn.Open();

                    // SQL SELECT to get all tasks for this user ordered by id
                    string sql = "SELECT task_id, username, title, description, reminder_date, is_completed " +
                                 "FROM cyber_tasks WHERE username = @username ORDER BY task_id DESC;";

                    // create the command
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {// start of using

                        // add the username parameter
                        cmd.Parameters.AddWithValue("@username", username);

                        // execute and get a reader to loop through results
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {// start of using reader

                            // loop through each row in the result
                            while (reader.Read())
                            {// start of while

                                // create a new CyberTask object for each row
                                CyberTask task = new CyberTask();

                                // fill in the properties from the database columns
                                task.TaskId = reader.GetInt32("task_id");
                                task.Username = reader.GetString("username");
                                task.Title = reader.GetString("title");

                                // description might be null so check first
                                if (!reader.IsDBNull(reader.GetOrdinal("description")))
                                {// start of if
                                    task.Description = reader.GetString("description");
                                }// end of if
                                else
                                {// start of else
                                    task.Description = string.Empty;
                                }// end of else

                                // reminder date might be null so check first
                                if (!reader.IsDBNull(reader.GetOrdinal("reminder_date")))
                                {// start of if
                                    task.ReminderDate = reader.GetDateTime("reminder_date");
                                }// end of if
                                else
                                {// start of else
                                    task.ReminderDate = null;
                                }// end of else

                                // convert tinyint to bool
                                task.IsCompleted = reader.GetInt32("is_completed") == 1;

                                // add task to the list
                                tasks.Add(task);

                            }// end of while

                        }// end of using reader

                    }// end of using cmd

                }// end of using conn

            }// end of try
            catch (Exception ex)
            {// start of catch
                System.Diagnostics.Debug.WriteLine("DB get tasks error: " + ex.Message);
            }// end of catch

            // return the list - empty if nothing was found or error occurred
            return tasks;

        }// end of method GetTasksForUser

        // public method - marks a task as completed in the database
        // returns true if successful , false if it fails
        public bool MarkTaskCompleted(int taskId)
        {// start of method MarkTaskCompleted

            try
            {// start of try

                // create a new MySQL connection
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {// start of using

                    // open the connection
                    conn.Open();

                    // SQL UPDATE to set is_completed to 1 for this task id
                    string sql = "UPDATE cyber_tasks SET is_completed = 1 WHERE task_id = @task_id;";

                    // create the command
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {// start of using

                        // add the task id parameter
                        cmd.Parameters.AddWithValue("@task_id", taskId);

                        // execute the update
                        cmd.ExecuteNonQuery();

                        // return true - task marked as done
                        return true;

                    }// end of using

                }// end of using

            }// end of try
            catch (Exception ex)
            {// start of catch
                System.Diagnostics.Debug.WriteLine("DB mark complete error: " + ex.Message);
                return false;
            }// end of catch

        }// end of method MarkTaskCompleted

        // public method - deletes a task from the database permanently
        // returns true if successful , false if it fails
        public bool DeleteTask(int taskId)
        {// start of method DeleteTask

            try
            {// start of try

                // create a new MySQL connection
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {// start of using

                    // open the connection
                    conn.Open();

                    // SQL DELETE to remove the task with this id
                    string sql = "DELETE FROM cyber_tasks WHERE task_id = @task_id;";

                    // create the command
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {// start of using

                        // add the task id parameter
                        cmd.Parameters.AddWithValue("@task_id", taskId);

                        // execute the delete
                        cmd.ExecuteNonQuery();

                        // return true - task deleted
                        return true;

                    }// end of using

                }// end of using

            }// end of try
            catch (Exception ex)
            {// start of catch
                System.Diagnostics.Debug.WriteLine("DB delete task error: " + ex.Message);
                return false;
            }// end of catch

        }// end of method DeleteTask

        // public method - checks if the database connection works
        // returns true if connection is ok , false if it fails
        public bool TestConnection()
        {// start of method TestConnection

            try
            {// start of try

                // try to open a connection
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {// start of using
                    conn.Open();
                    return true;
                }// end of using

            }// end of try
            catch
            {// start of catch
                return false;
            }// end of catch

        }// end of method TestConnection

    }// end of class

}// end of namespace
