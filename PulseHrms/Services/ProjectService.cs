using System.Data;
using System.Data.SqlClient;
using Pulse360.Models;
using PulseHrms.Models;

namespace PulseHrms.Services
{
    public class ProjectService
    {
        private readonly string _connectionString;

        public ProjectService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DbConnection")
                ?? throw new InvalidOperationException("Connection string 'DbConnection' not found.");
        }

        private string NormalizePath(object dbValue)
        {
            if (dbValue == null || dbValue == DBNull.Value)
                return string.Empty;

            string path = dbValue.ToString()!.Trim().Replace("\\", "/");
            if (path.StartsWith("wwwroot/", StringComparison.OrdinalIgnoreCase))
                path = path.Substring("wwwroot/".Length);
            if (path.StartsWith("~/"))
                path = path.Substring(2);
            return path.TrimStart('/');
        }

        private static string GetString(SqlDataReader r, string col)
        {
            return r[col] == DBNull.Value ? string.Empty : r[col].ToString() ?? string.Empty;
        }

        private static int GetInt(SqlDataReader r, string col)
        {
            return r[col] == DBNull.Value ? 0 : Convert.ToInt32(r[col]);
        }

        private static double GetDouble(SqlDataReader r, string col)
        {
            return r[col] == DBNull.Value ? 0.0 : Convert.ToDouble(r[col]);
        }

        private static DateTime GetDate(SqlDataReader r, string col)
        {
            return r[col] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r[col]);
        }

        // ============================================================
        // 1. PROJECT OPERATIONS
        // ============================================================

        public List<Projects> GetAllProjects(
            string? search = null,
            string? priority = null,
            string? status = null,
            string sortBy = "ProjectId",
            string sortOrder = "ASC",
            int pageNumber = 1,
            int pageSize = int.MaxValue)
        {
            var list = new List<Projects>();

            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("dbo.sp_getAllProjects", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : search);
                cmd.Parameters.AddWithValue("@Priority", string.IsNullOrWhiteSpace(priority) ? DBNull.Value : priority);
                cmd.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(status) ? DBNull.Value : status);
                cmd.Parameters.AddWithValue("@SortBy", string.IsNullOrWhiteSpace(sortBy) ? "ProjectId" : sortBy);
                cmd.Parameters.AddWithValue("@SortOrder", string.Equals(sortOrder, "DESC", StringComparison.OrdinalIgnoreCase) ? "DESC" : "ASC");
                cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                cmd.Parameters.AddWithValue("@PageSize", pageSize);

                conn.Open();
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new Projects
                    {
                        ProjectId = GetInt(r, "ProjectId"),
                        ProjectName = GetString(r, "ProjectName"),
                        ClientName = GetString(r, "ClientName"),
                        Description = GetString(r, "Description"),
                        StartDate = GetDate(r, "StartDate"),
                        EndDate = GetDate(r, "EndDate"),
                        Priority = GetString(r, "Priority"),
                        ProjectValue = GetDouble(r, "ProjectValue"),
                        PriceType = GetString(r, "PriceType"),
                        FilePath = NormalizePath(r["FilePath"]),
                        LogoPath = NormalizePath(r["LogoPath"]),
                        Status = GetString(r, "Status"),
                        ManagerName = GetString(r, "ManagerName")
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading projects: " + ex.Message, ex);
            }

            return list;
        }

        public Projects? GetProjectById(int projectId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("dbo.sp_getProjectById", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProjectId", projectId);

                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    return new Projects
                    {
                        ProjectId = GetInt(r, "ProjectId"),
                        ProjectName = GetString(r, "ProjectName"),
                        ClientName = GetString(r, "ClientName"),
                        Description = GetString(r, "Description"),
                        StartDate = GetDate(r, "StartDate"),
                        EndDate = GetDate(r, "EndDate"),
                        Priority = GetString(r, "Priority"),
                        ProjectValue = GetDouble(r, "ProjectValue"),
                        PriceType = GetString(r, "PriceType"),
                        FilePath = NormalizePath(r["FilePath"]),
                        LogoPath = NormalizePath(r["LogoPath"]),
                        Status = GetString(r, "Status"),
                        ManagerName = GetString(r, "ManagerName")
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading project details: " + ex.Message, ex);
            }

            return null;
        }

        public int InsertProject(Projects p, List<int>? memberIds)
        {
            try
            {
                string? members = (memberIds != null && memberIds.Count > 0)
                    ? string.Join(",", memberIds)
                    : null;

                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("dbo.sp_insertProject", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ProjectName", p.ProjectName ?? string.Empty);
                cmd.Parameters.AddWithValue("@ClientName", p.ClientName ?? string.Empty);
                cmd.Parameters.AddWithValue("@Description", p.Description ?? string.Empty);
                cmd.Parameters.AddWithValue("@StartDate", p.StartDate);
                cmd.Parameters.AddWithValue("@EndDate", p.EndDate);
                cmd.Parameters.AddWithValue("@Priority", string.IsNullOrEmpty(p.Priority) ? "Medium" : p.Priority);
                cmd.Parameters.AddWithValue("@ProjectValue", Convert.ToDecimal(p.ProjectValue));
                cmd.Parameters.AddWithValue("@PriceType", p.PriceType ?? string.Empty);
                cmd.Parameters.AddWithValue("@FilePath", p.FilePath ?? string.Empty);
                cmd.Parameters.AddWithValue("@LogoPath", p.LogoPath ?? string.Empty);
                cmd.Parameters.AddWithValue("@Status", string.IsNullOrEmpty(p.Status) ? "Active" : p.Status);
                cmd.Parameters.AddWithValue("@ManagerName", p.ManagerName ?? string.Empty);
                cmd.Parameters.AddWithValue("@MemberIds", members == null ? DBNull.Value : members);

                conn.Open();
                object? result = cmd.ExecuteScalar();
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding project: " + ex.Message, ex);
            }
        }

        public void UpdateProject(Projects p, List<int>? memberIds, bool replaceMembers = true)
        {
            try
            {
                object memberParam = DBNull.Value;
                if (replaceMembers)
                {
                    memberParam = (memberIds != null && memberIds.Count > 0)
                        ? string.Join(",", memberIds)
                        : string.Empty;
                }

                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("dbo.sp_updateProject", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ProjectId", p.ProjectId);
                cmd.Parameters.AddWithValue("@ProjectName", p.ProjectName ?? string.Empty);
                cmd.Parameters.AddWithValue("@ClientName", p.ClientName ?? string.Empty);
                cmd.Parameters.AddWithValue("@Description", p.Description ?? string.Empty);
                cmd.Parameters.AddWithValue("@StartDate", p.StartDate);
                cmd.Parameters.AddWithValue("@EndDate", p.EndDate);
                cmd.Parameters.AddWithValue("@Priority", string.IsNullOrEmpty(p.Priority) ? "Medium" : p.Priority);
                cmd.Parameters.AddWithValue("@ProjectValue", Convert.ToDecimal(p.ProjectValue));
                cmd.Parameters.AddWithValue("@PriceType", p.PriceType ?? string.Empty);
                // Pass NULL to keep existing file/logo in DB
                cmd.Parameters.AddWithValue("@FilePath", string.IsNullOrEmpty(p.FilePath) ? DBNull.Value : p.FilePath);
                cmd.Parameters.AddWithValue("@LogoPath", string.IsNullOrEmpty(p.LogoPath) ? DBNull.Value : p.LogoPath);
                cmd.Parameters.AddWithValue("@Status", string.IsNullOrEmpty(p.Status) ? "Active" : p.Status);
                cmd.Parameters.AddWithValue("@ManagerName", p.ManagerName ?? string.Empty);
                cmd.Parameters.AddWithValue("@MemberIds", memberParam);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating project: " + ex.Message, ex);
            }
        }

        public void DeleteProject(int projectId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_deleteProject", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProjectId", projectId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void UpdateProjectStatus(int projectId, string status)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_updateProjectStatus", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProjectId", projectId);
            cmd.Parameters.AddWithValue("@Status", status);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ============================================================
        // 2. PROJECT MEMBERS & DROPDOWNS
        // ============================================================

        public Dictionary<int, List<string>> GetAllProjectMemberPictures()
        {
            var dict = new Dictionary<int, List<string>>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_getAllProjectMembers", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                int projectId = GetInt(r, "ProjectId");
                string pic = NormalizePath(r["ProfilePicture"]);

                if (!dict.ContainsKey(projectId))
                    dict[projectId] = new List<string>();

                if (!string.IsNullOrEmpty(pic))
                    dict[projectId].Add(pic);
            }

            return dict;
        }

        public List<UserModel> GetProjectMembers(int projectId)
        {
            var list = new List<UserModel>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_getProjectMembers", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProjectId", projectId);

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new UserModel
                {
                    UserId = GetInt(r, "UserId"),
                    FirstName = GetString(r, "FirstName"),
                    LastName = GetString(r, "LastName"),
                    ProfilePicture = NormalizePath(r["ProfilePicture"])
                });
            }

            return list;
        }

        public List<UserModel> GetUserDropdown()
        {
            var list = new List<UserModel>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_getUserDropdown", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new UserModel
                {
                    UserId = GetInt(r, "UserId"),
                    FirstName = GetString(r, "FirstName"),
                    LastName = GetString(r, "LastName"),
                    ProfilePicture = NormalizePath(r["ProfilePicture"])
                });
            }

            return list;
        }

        public List<string> GetManagers()
        {
            var list = new List<string>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.SP_ShowManagers", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                string name = GetString(r, "ManagerName");
                if (!string.IsNullOrWhiteSpace(name))
                    list.Add(name);
            }

            return list;
        }

        public List<Projects> GetProjectDropdown(string? search = null, string? status = "Active")
        {
            var list = new List<Projects>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_getProjectDropdown", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : search);
            cmd.Parameters.AddWithValue("@Status", status == null ? DBNull.Value : status);

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Projects
                {
                    ProjectId = GetInt(r, "ProjectId"),
                    ProjectName = GetString(r, "ProjectName")
                });
            }

            return list;
        }

        // ============================================================
        // 3. TASK OVERVIEW & TASK CRUD
        // ============================================================

        public List<dynamic> GetProjectTaskSummary(string? priority = null, DateTime? dueDate = null, string? status = null)
        {
            var list = new List<dynamic>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_getProjectTaskSummary", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Priority", string.IsNullOrWhiteSpace(priority) || priority == "All" ? DBNull.Value : priority);
            cmd.Parameters.AddWithValue("@DueDate", dueDate.HasValue ? dueDate.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(status) || status == "All" ? DBNull.Value : status);

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new
                {
                    ProjectId = GetInt(r, "ProjectId"),
                    ProjectName = GetString(r, "ProjectName"),
                    LogoPath = NormalizePath(r["LogoPath"]),
                    Priority = GetString(r, "Priority"),
                    Status = GetString(r, "Status"),
                    Deadline = GetDate(r, "Deadline"),
                    Value = GetDouble(r, "ProjectValue"),
                    PriceType = GetString(r, "PriceType"),
                    TotalTasks = GetInt(r, "TotalTasks"),
                    CompletedTasks = GetInt(r, "CompletedTasks"),
                    Percentage = GetInt(r, "PercentCompleted"),
                    TotalHours = GetInt(r, "TotalHours")
                });
            }

            return list;
        }

        public List<Tasks> GetTasksByProject(int projectId, string? priority = null, string? status = null)
        {
            var list = new List<Tasks>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_getTasksByProject", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProjectId", projectId);
            cmd.Parameters.AddWithValue("@Priority", string.IsNullOrWhiteSpace(priority) ? DBNull.Value : priority);
            cmd.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(status) ? DBNull.Value : status);

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Tasks
                {
                    TaskId = GetInt(r, "TaskId"),
                    ProjectId = GetInt(r, "ProjectId"),
                    Title = GetString(r, "Title"),
                    Description = GetString(r, "Description"),
                    Status = GetString(r, "Status"),
                    Priority = GetString(r, "Priority"),
                    FilePath = NormalizePath(r["FilePath"]),
                    Deadline = GetDate(r, "Deadline")
                });
            }

            return list;
        }

        public List<Tasks> GetAllTasksWithProject(string? priority = null, DateTime? dueDate = null)
        {
            var list = new List<Tasks>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_getAllTasksWithProject", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Priority", string.IsNullOrWhiteSpace(priority) || priority == "All" ? DBNull.Value : priority);
            cmd.Parameters.AddWithValue("@DueDate", dueDate.HasValue ? dueDate.Value.Date : DBNull.Value);

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Tasks
                {
                    TaskId = GetInt(r, "TaskId"),
                    ProjectId = GetInt(r, "ProjectId"),
                    Title = GetString(r, "Title"),
                    Status = GetString(r, "Status"),
                    Priority = GetString(r, "Priority"),
                    Deadline = GetDate(r, "Deadline"),
                    Project = new Projects
                    {
                        ProjectId = GetInt(r, "ProjectId"),
                        ProjectName = GetString(r, "ProjectName")
                    }
                });
            }

            return list;
        }

        public Tasks? GetTaskById(int taskId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_getTaskById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TaskId", taskId);

            conn.Open();
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                return new Tasks
                {
                    TaskId = GetInt(r, "TaskId"),
                    ProjectId = GetInt(r, "ProjectId"),
                    Title = GetString(r, "Title"),
                    Description = GetString(r, "Description"),
                    Status = GetString(r, "Status"),
                    Priority = GetString(r, "Priority"),
                    FilePath = NormalizePath(r["FilePath"]),
                    Deadline = GetDate(r, "Deadline"),
                    Project = new Projects
                    {
                        ProjectId = GetInt(r, "ProjectId"),
                        ProjectName = GetString(r, "ProjectName")
                    }
                };
            }

            return null;
        }

        public List<int> GetTaskMemberIds(int taskId)
        {
            var ids = new List<int>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_getTaskMembers", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TaskId", taskId);

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                ids.Add(GetInt(r, "UserId"));
            }

            return ids;
        }

        public int InsertTask(Tasks t, List<int>? memberIds, decimal percentage = 0)
        {
            string? members = (memberIds != null && memberIds.Count > 0)
                ? string.Join(",", memberIds)
                : null;

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_insertTask", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ProjectId", t.ProjectId);
            cmd.Parameters.AddWithValue("@Title", t.Title ?? string.Empty);
            cmd.Parameters.AddWithValue("@Description", t.Description ?? string.Empty);
            cmd.Parameters.AddWithValue("@Status", string.IsNullOrEmpty(t.Status) ? "Pending" : t.Status);
            cmd.Parameters.AddWithValue("@Priority", string.IsNullOrEmpty(t.Priority) ? "Medium" : t.Priority);
            cmd.Parameters.AddWithValue("@FilePath", string.IsNullOrEmpty(t.FilePath) ? DBNull.Value : t.FilePath);
            cmd.Parameters.AddWithValue("@Deadline", t.Deadline);
            cmd.Parameters.AddWithValue("@Percentage", percentage);
            cmd.Parameters.AddWithValue("@MemberIds", members == null ? DBNull.Value : members);

            conn.Open();
            object? result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        public void UpdateTask(Tasks t, List<int>? memberIds, decimal? percentage = null, bool replaceMembers = true)
        {
            object memberParam = DBNull.Value;
            if (replaceMembers)
            {
                memberParam = (memberIds != null && memberIds.Count > 0)
                    ? string.Join(",", memberIds)
                    : string.Empty;
            }

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_updateTask", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TaskId", t.TaskId);
            cmd.Parameters.AddWithValue("@ProjectId", t.ProjectId);
            cmd.Parameters.AddWithValue("@Title", t.Title ?? string.Empty);
            cmd.Parameters.AddWithValue("@Description", t.Description ?? string.Empty);
            cmd.Parameters.AddWithValue("@Status", string.IsNullOrEmpty(t.Status) ? "Pending" : t.Status);
            cmd.Parameters.AddWithValue("@Priority", string.IsNullOrEmpty(t.Priority) ? "Medium" : t.Priority);
            cmd.Parameters.AddWithValue("@FilePath", string.IsNullOrEmpty(t.FilePath) ? DBNull.Value : t.FilePath);
            cmd.Parameters.AddWithValue("@Deadline", t.Deadline);
            cmd.Parameters.AddWithValue("@Percentage", percentage.HasValue ? percentage.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@MemberIds", memberParam);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void DeleteTask(int taskId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_deleteTask", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TaskId", taskId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void UpdateTaskStatus(int taskId, string status)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_updateTaskStatus", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TaskId", taskId);
            cmd.Parameters.AddWithValue("@Status", status);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void UpdateTaskProgress(int taskId, decimal percentage)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_updateTaskProgress", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TaskId", taskId);
            cmd.Parameters.AddWithValue("@Percentage", percentage);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ============================================================
        // 4. TASK BOARD (KANBAN)
        // ============================================================

        public (int TotalTasks, int PendingTasks, int InprogressTasks, int OnholdTasks, int CompletedTasks) GetTaskBoardCounts(int projectId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_getTaskBoardCounts", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProjectId", projectId);

            conn.Open();
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                return (
                    GetInt(r, "TotalTasks"),
                    GetInt(r, "PendingTasks"),
                    GetInt(r, "InprogressTasks"),
                    GetInt(r, "OnholdTasks"),
                    GetInt(r, "CompletedTasks")
                );
            }

            return (0, 0, 0, 0, 0);
        }

        public Dictionary<int, List<string>> GetTaskMemberPicturesByProject(int projectId)
        {
            var dict = new Dictionary<int, List<string>>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_getTaskMembersByProject", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProjectId", projectId);

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                int taskId = GetInt(r, "TaskId");
                string pic = NormalizePath(r["ProfilePicture"]);

                if (!dict.ContainsKey(taskId))
                    dict[taskId] = new List<string>();

                if (!string.IsNullOrEmpty(pic))
                    dict[taskId].Add(pic);
            }

            return dict;
        }

        public List<dynamic> GetTaskBoardByProject(int projectId, string? priority = null, string? status = null)
        {
            var membersByTask = GetTaskMemberPicturesByProject(projectId);
            var list = new List<dynamic>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_getTaskBoardByProject", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProjectId", projectId);
            cmd.Parameters.AddWithValue("@Priority", string.IsNullOrWhiteSpace(priority) || priority == "All" ? DBNull.Value : priority);
            cmd.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(status) || status == "All" ? DBNull.Value : status);

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                int taskId = GetInt(r, "TaskId");
                list.Add(new
                {
                    TaskId = taskId,
                    ProjectId = GetInt(r, "ProjectId"),
                    Title = GetString(r, "Title"),
                    Description = GetString(r, "Description"),
                    Status = GetString(r, "Status"),
                    Priority = GetString(r, "Priority"),
                    Percentage = GetInt(r, "Percentage"),
                    DueDate = r["DueDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["DueDate"]),
                    Members = membersByTask.ContainsKey(taskId) ? membersByTask[taskId] : new List<string>()
                });
            }

            return list;
        }

        public int InsertTaskBoard(TaskBoards tb)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.sp_insertTaskBoard", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProjectId", tb.ProjectId);
            cmd.Parameters.AddWithValue("@TaskId", tb.TaskId);
            cmd.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(tb.Percentage));
            cmd.Parameters.AddWithValue("@DueDate", tb.DueDate);

            conn.Open();
            object? result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        // ============================================================
        // 5. REPORTS
        // ============================================================

        public (int TotalProjects, int CompletedProjects, int OverdueProjects, int OnholdProjects) GetProjectSummary()
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.Rpt_ProjectSummary", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                return (
                    GetInt(r, "TotalProjects"),
                    GetInt(r, "CompletedProjects"),
                    GetInt(r, "OverdueProjects"),
                    GetInt(r, "OnholdProjects")
                );
            }

            return (0, 0, 0, 0);
        }

        public List<object> GetProjectChart()
        {
            var list = new List<object>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.Rpt_ProjectChart", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new
                {
                    Status = GetString(r, "Label"),
                    Count = GetInt(r, "Value")
                });
            }

            return list;
        }

        public List<dynamic> GetProjectReportList(string status = "", string priority = "")
        {
            var membersByProject = GetAllProjectMemberPictures();
            var list = new List<dynamic>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.Rpt_ProjectList", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Status", status ?? string.Empty);
            cmd.Parameters.AddWithValue("@Priority", priority ?? string.Empty);

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                int projectId = GetInt(r, "ProjectId");
                string deadlineStr = GetString(r, "Deadline");
                DateTime deadline = DateTime.TryParseExact(
                    deadlineStr,
                    "dd-MM-yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out var parsed)
                    ? parsed
                    : DateTime.MinValue;

                int memberCount = membersByProject.ContainsKey(projectId) ? membersByProject[projectId].Count : 0;

                list.Add(new
                {
                    ProjectId = projectId,
                    ProjectName = GetString(r, "ProjectName"),
                    ManagerName = GetString(r, "Leader"),
                    Members = memberCount,
                    EndDate = deadline,
                    Priority = GetString(r, "Priority"),
                    Status = GetString(r, "Status")
                });
            }

            return list;
        }

        public (int TotalTasks, int CompletedTasks, int OnHoldTasks, int OverdueTasks) GetTaskSummary()
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.Rpt_TaskSummary", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                return (
                    GetInt(r, "TotalTasks"),
                    GetInt(r, "CompletedTasks"),
                    GetInt(r, "OnHoldTasks"),
                    GetInt(r, "OverdueTasks")
                );
            }

            return (0, 0, 0, 0);
        }

        public List<object> GetTaskChart()
        {
            var list = new List<object>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.Rpt_TaskChart", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new
                {
                    Status = GetString(r, "Label"),
                    Count = GetInt(r, "Value")
                });
            }

            return list;
        }

        public List<Tasks> GetTaskReportList(string status = "", string priority = "")
        {
            var list = new List<Tasks>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.Rpt_TaskList", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Status", status ?? string.Empty);
            cmd.Parameters.AddWithValue("@Priority", priority ?? string.Empty);

            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                string dueStr = GetString(r, "DueDate");
                DateTime deadline = DateTime.TryParseExact(
                    dueStr,
                    "dd-MM-yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out var parsed)
                    ? parsed
                    : DateTime.MinValue;

                list.Add(new Tasks
                {
                    TaskId = GetInt(r, "TaskId"),
                    Title = GetString(r, "TaskName"),
                    Priority = GetString(r, "Priority"),
                    Status = GetString(r, "Status"),
                    Deadline = deadline,
                    Project = new Projects
                    {
                        ProjectName = GetString(r, "ProjectName")
                    }
                });
            }

            return list;
        }
    }
}
