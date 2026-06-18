using System;
using System.Collections.Generic;
using System.Linq;

namespace SHUNetMVC.Web.Models
{

    public class BprIndexViewModel
    {
        public List<BprTransaction> ParentTransactions { get; set; }
        public List<BprTransaction> AllTransactions { get; set; }

        public BprIndexViewModel()
        {
            ParentTransactions = new List<BprTransaction>();
            AllTransactions = new List<BprTransaction>();
        }
    }

    public class BprDetailViewModel
    {
        public BprTransaction Parent { get; set; }
        public List<BprTransaction> Children { get; set; }
        public List<BprFormSection> FormSections { get; set; }
        public List<BprInputan> Inputans { get; set; }

        public BprDetailViewModel()
        {
            Children     = new List<BprTransaction>();
            FormSections = new List<BprFormSection>();
            Inputans     = new List<BprInputan>();
        }
    }
    public class BprFormSection
    {
        public string SectionName { get; set; }
        public int SectionOrder { get; set; }
        public List<BprColumnDetail> Columns { get; set; }

        public BprFormSection()
        {
            Columns = new List<BprColumnDetail>();
        }
    }

    public class BprTransaction
    {
        public int TransactionId { get; set; }

        public int PrevStatusId { get; set; }

        public int TaskId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Step { get; set; }
        public int Times { get; set; }
        public string StatusTask { get; set; }
        public string Comment { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CompleteDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<string> NextActionUsers { get; set; }

        public string GetStatusBorderClass()
        {
            switch (StatusTask?.ToLower())
            {
                case "progress": return "bpr-task-progress";
                case "done": return "bpr-task-done";
                default: return "bpr-task-default";
            }
        }


        public string GetStatusBadgeClass()
        {
            switch (StatusTask?.ToLower())
            {
                case "progress": return "badge-progress";
                case "done": return "badge-done";
                default: return "badge-default";
            }
        }
    }


    public class BprInputan
    {

        public int TransactionStatusId { get; set; }
        public int ColumnPropId { get; set; }
        public string ColumnProperty { get; set; }
        public string ColumnPropFormName { get; set; }
        public string Value { get; set; }
        public int Step { get; set; }
        public int Times { get; set; }
        public int LineIndex { get; set; }
    }

    public class BprColumnDetail
    {
        public int ColumnPropId { get; set; }
        public string ColumnProperty { get; set; }
        public string ColumnPropFormName { get; set; }
        public string ColumnPropType { get; set; }
        public string SectionName { get; set; }
        public int SectionOrder { get; set; }
        public bool IsMultiLine { get; set; }
        public int MaxLines { get; set; } = 99;
    }

    public class BprTaskMaster
    {
        public int TaskId { get; set; }
        public string TaskName { get; set; }
        public string TaskDescription { get; set; }
        public int TotalSteps { get; set; }
    }

    public static class BprTaskStatus
    {
        public const string Progress = "Progress";
        public const string Done = "Done";
    }

    public class BprSelectOption
    {
        public string Text { get; set; }
        public string Value { get; set; }
    }
}
