using System;
using System.Collections.Generic;
using System.Linq;

namespace SHUNetMVC.Web.Models
{

    // View model untuk halaman utama index BPR, menyimpan list transaksi parent dan semua transaksi
    public class BprIndexViewModel
    {
        // Menyimpan daftar transaksi utama (root)
        public List<BprTransaction> ParentTransactions { get; set; }
        
        // Menyimpan semua transaksi termasuk child untuk keperluan hierarchy
        public List<BprTransaction> AllTransactions { get; set; }

        public BprIndexViewModel()
        {
            ParentTransactions = new List<BprTransaction>();
            AllTransactions = new List<BprTransaction>();
        }
    }

    // View model untuk detail transaksi BPR beserta child dan form section-nya
    public class BprDetailViewModel
    {
        public BprTransaction Parent { get; set; }
        public List<BprTransaction> Children { get; set; }
        public List<BprFormSection> FormSections { get; set; }
        
        // Menyimpan nilai inputan dari form
        public List<BprInputan> Inputans { get; set; }

        public BprDetailViewModel()
        {
            Children     = new List<BprTransaction>();
            FormSections = new List<BprFormSection>();
            Inputans     = new List<BprInputan>();
        }
    }
    // Mewakili setiap bagian (section) pada form dinamis BPR
    public class BprFormSection
    {
        public string SectionName { get; set; }
        public int SectionOrder { get; set; }
        public string HeaderColor { get; set; }
        
        // Kolom-kolom yang ada di dalam section ini
        public List<BprColumnDetail> Columns { get; set; }

        public BprFormSection()
        {
            Columns = new List<BprColumnDetail>();
        }
    }

    // Model utama untuk data transaksi BPR
    public class BprTransaction
    {
        public int TransactionId { get; set; }
        public int PrevStatusId { get; set; } // ID transaksi sebelumnya untuk tracking hirarki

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
        public bool IsParallel { get; set; }
        public bool IsParentTask { get; set; }

        // Fungsi untuk mengambil kelas border berdasarkan status task
        public string GetStatusBorderClass()
        {
            switch (StatusTask?.ToLower())
            {
                case "progress": return "bpr-task-progress";
                case "done": return "bpr-task-done";
                default: return "bpr-task-default";
            }
        }

        // Fungsi untuk mengambil kelas badge dari UI berdasarkan status task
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


    // Model untuk menyimpan data hasil inputan dari form dinamis
    public class BprInputan
    {
        public int TransactionStatusId { get; set; }
        public int ColumnPropId { get; set; }
        public string ColumnProperty { get; set; }
        public string ColumnPropFormName { get; set; }
        public string Value { get; set; } // Nilai input yang diisi user
        public int Step { get; set; }
        public int Times { get; set; }
        public int LineIndex { get; set; } // Index baris kalau inputannya berupa array/multiple line
    }

    public enum BprFieldType
    {
        Text,
        Number,
        Currency,
        LongText,
        RichText,
        Dropdown,
        File
    }

    public class BprColumnDetail
    {
        public int ColumnPropId { get; set; }
        public string ColumnProperty { get; set; }
        public string ColumnPropFormName { get; set; }
        
        public BprFieldType DataType { get; set; }
        public List<string> Options { get; set; } = new List<string>();
        public bool IsArray { get; set; }
        
        public string SectionName { get; set; }
        public int SectionOrder { get; set; }
        public string HeaderColor { get; set; }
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
