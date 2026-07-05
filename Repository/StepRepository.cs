// using CmdFlow.Data;

// namespace CmdFlow.Repository;

// public class StepRepository
// {
//     public (int id, string name) AddStepToWorkflow(int wfId, string cmd, string? stepName, int? delay)
//     {
//         if (String.IsNullOrWhiteSpace(cmd))
//             throw new ArgumentException("a command is required for each step");

//         // open db connection
//         using var connection = Database.GetConnection();
//         connection.Open();

//         // calculate the order of command
//         var orderCmd = connection.CreateCommand();
//         orderCmd.CommandText = @"
//             SELECT COALESCE(MAX(order_index), -1) + 1
//             FROM steps
//             WHERE workflow_id = $wfId;
//         ";
//         orderCmd.Parameters.AddWithValue("$wfId", wfId);

//         var orderIndex = Convert.ToInt32(orderCmd.ExecuteScalar());

//         // insert step
//         var stepInsert = connection.CreateCommand();
//         stepInsert.CommandText = @"
//             INSERT INTO steps (workflow_id, name, command, order_index, delay)
//             VALUES ($wfId, $name, $cmd, $orderIndex, $delay);
//             SELECT last_insert_rowid();
//         ";

//         stepInsert.Parameters.AddWithValue("$wfId", wfId);
//         stepInsert.Parameters.AddWithValue("$name", (object?)stepName ?? DBNull.Value);
//         stepInsert.Parameters.AddWithValue("$cmd", cmd);
//         stepInsert.Parameters.AddWithValue("$orderIndex", orderIndex);
//         stepInsert.Parameters.AddWithValue("$delay", (object?)delay ?? DBNull.Value);

//         var res = stepInsert.ExecuteScalar();

//         if (res is null)
//             throw new Exception("Insertion of step failed");

//         var id = Convert.ToInt32(res);
//         return ((int)id, stepName ?? "");
//     }
// }
