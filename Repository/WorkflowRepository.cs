// using CmdFlow.Data;
// using CmdFlow.Models;
// using Microsoft.Data.Sqlite;

// namespace CmdFlow.Repository;

// public class WorkflowRepository
// {
//     public (int id, string name) Create(string name)
//     {
//         using var connection = Database.GetConnection();
//         connection.Open();

//         var cmd = connection.CreateCommand();
//         cmd.CommandText = @"
//             INSERT INTO workflows (name)
//             VALUES ($name)
//             RETURNING id;
//         ";

//         cmd.Parameters.AddWithValue("$name", name);

//         try
//         {
//             var id = (long)(cmd.ExecuteScalar() ?? throw new Exception("Insert failed"));
//             return ((int)id, name);
//         }
//         catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
//         {
//             Console.WriteLine("\nException: ");
//             Console.WriteLine($"Workflow '{name}' already exists.");
//             return (-1, "");
//         }

//     }

//     public List<Workflow> GetWorkflows()
//     {

//         using var connection = Database.GetConnection();
//         connection.Open();

//         var cmd = connection.CreateCommand();
//         cmd.CommandText = @"
//             SELECT * FROM workflows;
//         ";

//         List<Workflow> workflows = new();
//         var reader = cmd.ExecuteReader();
//         while (reader.Read())
//         {
//             var workflow = new Workflow
//             {
//                 Id = reader.GetInt32(0),
//                 Name = reader.GetString(1),
//             };

//             workflows.Add(workflow);
//         }
//         return workflows;
//     }

//     public List<Step> GetStepsForWorkFlow(string workflowName)
//     {
//         using var connection = Database.GetConnection();
//         connection.Open();

//         var cmd = connection.CreateCommand();

//         if (!string.IsNullOrEmpty(workflowName))
//         {
//             cmd.CommandText = @"
//             SELECT s.id, s.name, s.command, s.order_index, s.delay
//             FROM steps s
//             JOIN workflows w ON s.workflow_id = w.id
//             WHERE w.name = $workflowName;
//         ";
//         }

//         cmd.Parameters.AddWithValue("$workflowName", workflowName);

//         var reader = cmd.ExecuteReader();
//         List<Step> steps = new();
//         while (reader.Read())
//         {
//             var step = new Step
//             {
//                 Id = reader.GetInt32(0),
//                 Name = reader.IsDBNull(1)
//                     ? null
//                     : reader.GetString(1),

//                 Command = reader.GetString(2),

//                 OrderNum = reader.GetInt32(3),

//                 Delay = reader.IsDBNull(4)
//                     ? null
//                     : reader.GetInt32(4),
//             };

//             steps.Add(step);
//         }
//         return steps;
//     }

//     // TODO: implment delete workflow
//     public (int id, string name) DeleteWorkFlow(string name)
//     {
//         Console.WriteLine("\nDelete workflow function not implemented yet");
//         return (-1, "");
//     }

//     public int? GetWorkflowIdByName(string wfName)
//     {
//         using var conn = Database.GetConnection();
//         conn.Open();

//         var cmd = conn.CreateCommand();
//         cmd.CommandText = @"
//         SELECT id
//         FROM workflows
//         WHERE name = $name
//         LIMIT 1;
//     ";

//         cmd.Parameters.AddWithValue("$name", wfName);

//         var result = cmd.ExecuteScalar();

//         if (result == null || result == DBNull.Value)
//             return null;

//         return Convert.ToInt32(result);
//     }
// }
