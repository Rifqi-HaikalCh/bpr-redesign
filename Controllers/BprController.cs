using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using SHUNetMVC.Web.Models;

namespace redesign_ui_bpr.Controllers
{
    [Route("Bpr")]
    public class BprController : Controller
    {
        // Helper untuk convert IEnumerable ke List string
        private List<string> toStringList(IEnumerable<string> items)
        {
            return items.ToList();
        }

        // Mengembalikan daftar mock data transaksi BPR
        private List<BprTransaction> getMockTransactions()
        {
            var list = new List<BprTransaction>();

            // PROJECT 1: Eksplorasi Wilayah Timur
            list.Add(new BprTransaction {
                TransactionId   = 323201, PrevStatusId    = 0, TaskId = 1,
                Title           = "Inisiasi & Registrasi BPR", Description = "Pendaftaran awal Pra Pengusulan NBD — Eksplorasi Wilayah Timur.",
                Step            = 1, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "Data registrasi telah terverifikasi dan disetujui oleh Admin BPR.",
                CheckInDate     = new DateTime(2026, 1, 10), CompleteDate = new DateTime(2026, 1, 10), UpdatedBy = "Admin BPR", CreatedAt = new DateTime(2026, 1, 10),
                NextActionUsers = toStringList(new string[] { })
            });

            // Track A
            list.Add(new BprTransaction {
                TransactionId   = 323203, PrevStatusId    = 323201, TaskId = 2,
                Title           = "Form BPR — Aspek Geologis (Track A)", Description = "Pengisian formulir Pra Pengusulan beserta lampiran data geologis.",
                Step            = 2, Times = 2, StatusTask = BprTaskStatus.Done, Comment = "Form dilengkapi, lampiran data geologi telah terverifikasi.",
                CheckInDate     = new DateTime(2026, 1, 11), CompleteDate = new DateTime(2026, 1, 12), UpdatedBy = "Rifqi H.", CreatedAt = new DateTime(2026, 1, 11),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 323278, PrevStatusId    = 323203, TaskId = 3,
                Title           = "Verifikasi Data Geologis", Description = "Pengecekan validitas dan konsistensi data geologi yang dilampirkan pada Track A.",
                Step            = 3, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "Data geologis terverifikasi, tidak ada anomali ditemukan.",
                CheckInDate     = new DateTime(2026, 1, 15), CompleteDate = new DateTime(2026, 1, 16), UpdatedBy = "Tim Geologi", CreatedAt = new DateTime(2026, 1, 15),
                NextActionUsers = toStringList(new string[] { })
            });

            // Track B
            list.Add(new BprTransaction {
                TransactionId   = 323252, PrevStatusId    = 323201, TaskId = 4,
                Title           = "Form BPR — Aspek Administratif (Track B)", Description = "Pengisian formulir aspek administrasi, perizinan, dan aspek hukum.",
                Step            = 4, Times = 2, StatusTask = BprTaskStatus.Done, Comment = "Seluruh dokumen administratif dan perizinan telah dilengkapi.",
                CheckInDate     = new DateTime(2026, 1, 11), CompleteDate = new DateTime(2026, 1, 13), UpdatedBy = "Budi S.", CreatedAt = new DateTime(2026, 1, 11),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 323302, PrevStatusId    = 323252, TaskId = 5,
                Title           = "Review Dokumen Administratif", Description = "Pemeriksaan legalitas dan kelengkapan dokumen administratif BPR.",
                Step            = 5, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "Semua dokumen legal terverifikasi oleh Divisi Hukum.",
                CheckInDate     = new DateTime(2026, 2, 3), CompleteDate = new DateTime(2026, 2, 5), UpdatedBy = "Divisi Hukum", CreatedAt = new DateTime(2026, 2, 3),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 323303, PrevStatusId    = 323302, TaskId = 6,
                Title           = "Pemenuhan Dokumen Persyaratan", Description = "Verifikasi akhir kelengkapan seluruh dokumen persyaratan Pra Pengusulan NBD.",
                Step            = 6, Times = 1, StatusTask = BprTaskStatus.Progress, Comment = "Menunggu dokumen geologi terbaru dari tim lapangan.",
                CheckInDate     = new DateTime(2026, 2, 6), CompleteDate = null, UpdatedBy = "Ahmad R.", CreatedAt = new DateTime(2026, 2, 6),
                NextActionUsers = toStringList(new string[] { "Rendy - Analyst T2", "Dewi S. - Supervisor T3" })
            });
            list.Add(new BprTransaction {
                TransactionId   = 323304, PrevStatusId    = 323302, TaskId = 56,
                Title           = "Paralel Track B (Step 56)", Description = "Simulasi paralel Step 56 sesuai gambar referensi.",
                Step            = 56, Times = 1, StatusTask = BprTaskStatus.Progress, Comment = "Tahap 56 paralel dengan 6 dan 57.",
                CheckInDate     = new DateTime(2026, 2, 6), CompleteDate = null, UpdatedBy = "System", CreatedAt = new DateTime(2026, 2, 6),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 323305, PrevStatusId    = 323302, TaskId = 57,
                Title           = "Paralel Track B (Step 57)", Description = "Simulasi paralel Step 57 sesuai gambar referensi.",
                Step            = 57, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "Selesai. Dilanjutkan ke step 58.",
                CheckInDate     = new DateTime(2026, 2, 6), CompleteDate = new DateTime(2026, 2, 7), UpdatedBy = "System", CreatedAt = new DateTime(2026, 2, 6),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 323306, PrevStatusId    = 323305, TaskId = 58,
                Title           = "Child dari Step 57 (Step 58)", Description = "Simulasi turunan dari Step 57.",
                Step            = 58, Times = 1, StatusTask = BprTaskStatus.Progress, Comment = "Turunan langsung dari step 57.",
                CheckInDate     = new DateTime(2026, 2, 8), CompleteDate = null, UpdatedBy = "System", CreatedAt = new DateTime(2026, 2, 8),
                NextActionUsers = toStringList(new string[] { })
            });

            // Track C
            list.Add(new BprTransaction {
                TransactionId   = 323253, PrevStatusId    = 323201, TaskId = 7,
                Title           = "Form BPR — Aspek Teknis & HSSE (Track C)", Description = "Pengisian formulir aspek teknis engineering dan penilaian risiko HSSE.",
                Step            = 7, Times = 2, StatusTask = BprTaskStatus.Done, Comment = "Form teknis selesai, penilaian HSSE disetujui tim safety.",
                CheckInDate     = new DateTime(2026, 1, 12), CompleteDate = new DateTime(2026, 1, 14), UpdatedBy = "Ahmad R.", CreatedAt = new DateTime(2026, 1, 12),
                NextActionUsers = toStringList(new string[] { })
            });

            // Track D
            list.Add(new BprTransaction {
                TransactionId   = 323254, PrevStatusId    = 323201, TaskId = 8,
                Title           = "Form BPR — Aspek Finansial (Track D)", Description = "Pengisian formulir estimasi biaya, NPV, IRR, dan proyeksi finansial.",
                Step            = 8, Times = 2, StatusTask = BprTaskStatus.Done, Comment = "Estimasi biaya dan proyeksi finansial telah difinalisasi tim keuangan.",
                CheckInDate     = new DateTime(2026, 1, 12), CompleteDate = new DateTime(2026, 1, 15), UpdatedBy = "Tim Finance", CreatedAt = new DateTime(2026, 1, 12),
                NextActionUsers = toStringList(new string[] { })
            });

            // PROJECT 2: Pengembangan Sumur NBD - Blok Rokan Raya
            list.Add(new BprTransaction {
                TransactionId   = 400101, PrevStatusId    = 0, TaskId = 11,
                Title           = "Inisiasi Pengembangan Sumur Rokan", Description = "Pendaftaran usulan sumur pengembangan NBD di area Blok Rokan Raya.",
                Step            = 11, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "Disetujui oleh Kepala Regional Sumatera.",
                CheckInDate     = new DateTime(2026, 3, 1), CompleteDate = new DateTime(2026, 3, 2), UpdatedBy = "Admin Sumatera", CreatedAt = new DateTime(2026, 3, 1),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 400102, PrevStatusId    = 400101, TaskId = 12,
                Title           = "Analisis G&G (Track A)", Description = "Pengolahan data seismik 3D dan pemodelan reservoir.",
                Step            = 12, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "Model 3D menunjukkan potensi cadangan hidrokarbon yang masif.",
                CheckInDate     = new DateTime(2026, 3, 5), CompleteDate = new DateTime(2026, 3, 20), UpdatedBy = "Tim Subsurface", CreatedAt = new DateTime(2026, 3, 5),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 400103, PrevStatusId    = 400102, TaskId = 13,
                Title           = "Peer Review Eksplorasi", Description = "Evaluasi teknis oleh tim eksplorasi pusat mengenai data log sumur sekitar.",
                Step            = 13, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "Peer review selesai tanpa catatan mayor.",
                CheckInDate     = new DateTime(2026, 3, 22), CompleteDate = new DateTime(2026, 3, 25), UpdatedBy = "Expert Panel", CreatedAt = new DateTime(2026, 3, 22),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 400104, PrevStatusId    = 400103, TaskId = 14,
                Title           = "Sertifikasi Cadangan (LAPI ITB)", Description = "Pengesahan data cadangan P1, P2, P3 oleh lembaga independen LAPI ITB.",
                Step            = 14, Times = 2, StatusTask = BprTaskStatus.Progress, Comment = "Masih menunggu laporan akhir dari konsultan.",
                CheckInDate     = new DateTime(2026, 3, 28), CompleteDate = null, UpdatedBy = "Tim Cadangan", CreatedAt = new DateTime(2026, 3, 28),
                NextActionUsers = toStringList(new string[] { "Hendra - VP Exploration", "Consultant LAPI" })
            });
            list.Add(new BprTransaction {
                TransactionId   = 400105, PrevStatusId    = 400103, TaskId = 14,
                Title           = "Sertifikasi Cadangan (Lemigas)", Description = "Pengesahan data cadangan oleh lembaga independen Lemigas (Paralel).",
                Step            = 14, Times = 1, StatusTask = BprTaskStatus.Progress, Comment = "Lemigas sedang melakukan review model simulasi.",
                CheckInDate     = new DateTime(2026, 3, 29), CompleteDate = null, UpdatedBy = "Tim Cadangan", CreatedAt = new DateTime(2026, 3, 29),
                NextActionUsers = toStringList(new string[] { "Tim Analis Lemigas" })
            });

            list.Add(new BprTransaction {
                TransactionId   = 400110, PrevStatusId    = 400101, TaskId = 15,
                Title           = "Studi AMDAL (Track C)", Description = "Analisis Mengenai Dampak Lingkungan untuk rencana pemboran di area hutan lindung.",
                Step            = 15, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "Survei awal menunjukkan tidak ada satwa langka di radius 5km.",
                CheckInDate     = new DateTime(2026, 3, 5), CompleteDate = new DateTime(2026, 4, 1), UpdatedBy = "Tim HSSE", CreatedAt = new DateTime(2026, 3, 5),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 400111, PrevStatusId    = 400110, TaskId = 16,
                Title           = "Persetujuan KLHK", Description = "Rekomendasi dan izin pelepasan kawasan dari KLHK.",
                Step            = 16, Times = 1, StatusTask = BprTaskStatus.Progress, Comment = "Dokumen sedang di-review oleh Dirjen KLHK.",
                CheckInDate     = new DateTime(2026, 4, 2), CompleteDate = null, UpdatedBy = "Dept. Relations", CreatedAt = new DateTime(2026, 4, 2),
                NextActionUsers = toStringList(new string[] { "Kementerian LHK", "Gov Rel Officer" })
            });

            // PROJECT 3: Akuisisi Lahan & Fasilitas - Zona Mahakam
            list.Add(new BprTransaction {
                TransactionId   = 500201, PrevStatusId    = 0, TaskId = 21,
                Title           = "Pendaftaran Akuisisi Lahan Mahakam", Description = "Inisiasi proyek pengadaan lahan untuk pembangunan fasilitas pemrosesan gas.",
                Step            = 21, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "Proposal telah ditandatangani oleh BOD.",
                CheckInDate     = new DateTime(2026, 2, 10), CompleteDate = new DateTime(2026, 2, 12), UpdatedBy = "Admin BOD", CreatedAt = new DateTime(2026, 2, 10),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 500202, PrevStatusId    = 500201, TaskId = 22,
                Title           = "Survei Topografi & Batas (Track B)", Description = "Pengukuran ulang dan penetapan batas lahan oleh BPN.",
                Step            = 22, Times = 3, StatusTask = BprTaskStatus.Done, Comment = "Selesai. Terdapat sedikit revisi koordinat di sisi utara.",
                CheckInDate     = new DateTime(2026, 2, 15), CompleteDate = new DateTime(2026, 3, 10), UpdatedBy = "Tim Land Acq", CreatedAt = new DateTime(2026, 2, 15),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 500203, PrevStatusId    = 500202, TaskId = 23,
                Title           = "Pembebasan Hak Milik", Description = "Negosiasi harga lahan dengan warga setempat.",
                Step            = 23, Times = 4, StatusTask = BprTaskStatus.Done, Comment = "Semua warga setuju dengan harga appraisal KJPP.",
                CheckInDate     = new DateTime(2026, 3, 12), CompleteDate = new DateTime(2026, 4, 5), UpdatedBy = "Tim CSR", CreatedAt = new DateTime(2026, 3, 12),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 500204, PrevStatusId    = 500203, TaskId = 24,
                Title           = "Sertifikasi BPN", Description = "Penerbitan Sertifikat Hak Guna Bangunan (HGB) atas nama perusahaan.",
                Step            = 24, Times = 1, StatusTask = BprTaskStatus.Progress, Comment = "Dalam proses cetak blanko sertifikat di kantor BPN.",
                CheckInDate     = new DateTime(2026, 4, 10), CompleteDate = null, UpdatedBy = "Legal Officer", CreatedAt = new DateTime(2026, 4, 10),
                NextActionUsers = toStringList(new string[] { "BPN Kutai Kartanegara" })
            });
            
            list.Add(new BprTransaction {
                TransactionId   = 500210, PrevStatusId    = 500201, TaskId = 25,
                Title           = "Perencanaan CAPEX (Track D)", Description = "Penilaian kebutuhan CAPEX pengadaan lahan dan kompensasi.",
                Step            = 25, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "Anggaran telah di-reserve dalam AFE 2026.",
                CheckInDate     = new DateTime(2026, 2, 15), CompleteDate = new DateTime(2026, 2, 20), UpdatedBy = "Tim Finance", CreatedAt = new DateTime(2026, 2, 15),
                NextActionUsers = toStringList(new string[] { })
            });

            // PROJECT 4: Reaktivasi Sumur Tua - Lapangan Jambi
            list.Add(new BprTransaction {
                TransactionId   = 600301, PrevStatusId    = 0, TaskId = 31,
                Title           = "Reaktivasi Sumur Idle Jambi", Description = "Pengusulan workover sumur-sumur tua (idle well) untuk peningkatan produksi.",
                Step            = 31, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "Kick-off meeting telah dilakukan bersama VP Production.",
                CheckInDate     = new DateTime(2026, 5, 1), CompleteDate = new DateTime(2026, 5, 2), UpdatedBy = "Admin Production", CreatedAt = new DateTime(2026, 5, 1),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 600302, PrevStatusId    = 600301, TaskId = 32,
                Title           = "Review Integritas Sumur (Track A)", Description = "Pengecekan casing dan tubing pada sumur tua.",
                Step            = 32, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "Integritas casing masih sangat baik untuk tekanan produksi.",
                CheckInDate     = new DateTime(2026, 5, 3), CompleteDate = new DateTime(2026, 5, 10), UpdatedBy = "Well Intervention", CreatedAt = new DateTime(2026, 5, 3),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 600303, PrevStatusId    = 600301, TaskId = 33,
                Title           = "Review Regulasi Migas (Track B)", Description = "Pengecekan perizinan dari SKK Migas terkait reactivasi.",
                Step            = 33, Times = 1, StatusTask = BprTaskStatus.Progress, Comment = "Menunggu balasan surat permohonan dari SKK Migas pusat.",
                CheckInDate     = new DateTime(2026, 5, 3), CompleteDate = null, UpdatedBy = "Tim Regulatory", CreatedAt = new DateTime(2026, 5, 3),
                NextActionUsers = toStringList(new string[] { "SKK Migas - Divisi Operasi" })
            });
            list.Add(new BprTransaction {
                TransactionId   = 600304, PrevStatusId    = 600301, TaskId = 34,
                Title           = "Evaluasi Dampak Lingkungan (Track C)", Description = "Audit fasilitas pengelolaan air terproduksi lama.",
                Step            = 34, Times = 2, StatusTask = BprTaskStatus.Done, Comment = "Fasilitas water treatment perlu di-upgrade.",
                CheckInDate     = new DateTime(2026, 5, 3), CompleteDate = new DateTime(2026, 5, 12), UpdatedBy = "Tim HSSE", CreatedAt = new DateTime(2026, 5, 3),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 600305, PrevStatusId    = 600301, TaskId = 35,
                Title           = "Kajian Keekonomian (Track D)", Description = "Perhitungan biaya rig workover vs potensi revenue hidrokarbon.",
                Step            = 35, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "Kajian keekonomian menunjukkan IRR 25%, layak dijalankan.",
                CheckInDate     = new DateTime(2026, 5, 3), CompleteDate = new DateTime(2026, 5, 15), UpdatedBy = "Commercial Team", CreatedAt = new DateTime(2026, 5, 3),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 600306, PrevStatusId    = 600305, TaskId = 36,
                Title           = "Pengajuan AFE Workover", Description = "Penyusunan dokumen Authorization for Expenditure ke manajemen.",
                Step            = 36, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "AFE telah dikirimkan ke level SVP.",
                CheckInDate     = new DateTime(2026, 5, 16), CompleteDate = new DateTime(2026, 5, 18), UpdatedBy = "Cost Control", CreatedAt = new DateTime(2026, 5, 16),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 600307, PrevStatusId    = 600306, TaskId = 37,
                Title           = "Persetujuan AFE SVP", Description = "Review dari Senior Vice President mengenai biaya workover.",
                Step            = 37, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "SVP telah memberikan tanda tangan digital.",
                CheckInDate     = new DateTime(2026, 5, 19), CompleteDate = new DateTime(2026, 5, 21), UpdatedBy = "SVP Operation", CreatedAt = new DateTime(2026, 5, 19),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 600308, PrevStatusId    = 600307, TaskId = 38,
                Title           = "Tender Rig Workover", Description = "Pelaksanaan proses lelang pengadaan Rig 350HP.",
                Step            = 38, Times = 2, StatusTask = BprTaskStatus.Done, Comment = "Pemenang tender adalah PT Rig Indo Makmur.",
                CheckInDate     = new DateTime(2026, 5, 22), CompleteDate = new DateTime(2026, 6, 10), UpdatedBy = "Procurement SCM", CreatedAt = new DateTime(2026, 5, 22),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 600309, PrevStatusId    = 600308, TaskId = 39,
                Title           = "Mobilisasi Rig", Description = "Pengiriman rig ke lokasi sumur Jambi-01.",
                Step            = 39, Times = 1, StatusTask = BprTaskStatus.Progress, Comment = "Rig sedang dalam perjalanan darat.",
                CheckInDate     = new DateTime(2026, 6, 12), CompleteDate = null, UpdatedBy = "Logistics Team", CreatedAt = new DateTime(2026, 6, 12),
                NextActionUsers = toStringList(new string[] { "Vendor Transportasi" })
            });

            // PROJECT 5: Pembangunan Pipa Transmisi Gas - Gresik
            list.Add(new BprTransaction {
                TransactionId   = 700101, PrevStatusId    = 0, TaskId = 41,
                Title           = "Proyek Pipa Transmisi Gresik", Description = "Pembangunan pipa gas bertekanan tinggi sepanjang 150 km.",
                Step            = 41, Times = 1, StatusTask = BprTaskStatus.Progress, Comment = "Menunggu pengesahan kick-off dokumen studi kelayakan.",
                CheckInDate     = new DateTime(2026, 6, 15), CompleteDate = null, UpdatedBy = "Project Manager", CreatedAt = new DateTime(2026, 6, 15),
                NextActionUsers = toStringList(new string[] { "Board of Directors" })
            });

            // PROJECT 6: Pengembangan Fitur NBD
            list.Add(new BprTransaction {
                TransactionId   = 800101, PrevStatusId    = 0, TaskId = 51,
                Title           = "Inisiasi Fitur Paralel", Description = "Root project untuk demonstrasi child yang paralel.",
                Step            = 51, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "Kickoff selesai.",
                CheckInDate     = new DateTime(2026, 7, 1), CompleteDate = new DateTime(2026, 7, 2), UpdatedBy = "Admin IT", CreatedAt = new DateTime(2026, 7, 1),
                NextActionUsers = toStringList(new string[] { })
            });
            list.Add(new BprTransaction {
                TransactionId   = 800102, PrevStatusId    = 800101, TaskId = 52,
                Title           = "Desain Sistem NBD", Description = "Pembuatan arsitektur sistem baru.",
                Step            = 52, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "Arsitektur telah disetujui, siap untuk eksekusi paralel.",
                CheckInDate     = new DateTime(2026, 7, 3), CompleteDate = new DateTime(2026, 7, 5), UpdatedBy = "System Architect", CreatedAt = new DateTime(2026, 7, 3),
                NextActionUsers = toStringList(new string[] { })
            });
            // Parallel Child 1
            list.Add(new BprTransaction {
                TransactionId   = 800103, PrevStatusId    = 800102, TaskId = 53,
                Title           = "Pengembangan UI/UX", Description = "Implementasi desain antarmuka pengguna.",
                Step            = 53, Times = 1, StatusTask = BprTaskStatus.Progress, Comment = "Sedang mengembangkan komponen React.",
                CheckInDate     = new DateTime(2026, 7, 6), CompleteDate = null, UpdatedBy = "Frontend Engineer", CreatedAt = new DateTime(2026, 7, 6),
                NextActionUsers = toStringList(new string[] { "Designer" })
            });
            // Parallel Child 2
            list.Add(new BprTransaction {
                TransactionId   = 800104, PrevStatusId    = 800102, TaskId = 54,
                Title           = "Pengembangan Backend API", Description = "Pembuatan endpoint RESTful untuk NBD.",
                Step            = 54, Times = 1, StatusTask = BprTaskStatus.Done, Comment = "API Core sudah selesai di-deploy ke staging.",
                CheckInDate     = new DateTime(2026, 7, 6), CompleteDate = new DateTime(2026, 7, 15), UpdatedBy = "Backend Engineer", CreatedAt = new DateTime(2026, 7, 6),
                NextActionUsers = toStringList(new string[] { })
            });
            // Parallel Child 3
            list.Add(new BprTransaction {
                TransactionId   = 800105, PrevStatusId    = 800102, TaskId = 55,
                Title           = "Skema Database & Migrasi", Description = "Perancangan tabel dan indeks di PostgreSQL.",
                Step            = 55, Times = 2, StatusTask = BprTaskStatus.Progress, Comment = "Review performa query kompleks.",
                CheckInDate     = new DateTime(2026, 7, 6), CompleteDate = null, UpdatedBy = "DBA", CreatedAt = new DateTime(2026, 7, 6),
                NextActionUsers = toStringList(new string[] { "Senior DBA" })
            });

            // Compute IsParallel logic
            var groupedByPrev = list.Where(t => t.PrevStatusId != 0).GroupBy(t => t.PrevStatusId);
            foreach (var group in groupedByPrev)
            {
                if (group.Count() > 1)
                {
                    foreach (var item in group)
                    {
                        item.IsParallel = true;
                    }
                }
            }

            // Compute IsParentTask logic
            foreach (var trx in list)
            {
                trx.IsParentTask = list.Any(x => x.PrevStatusId == trx.TransactionId);
            }

            return list;
        }

        private List<BprColumnDetail> getMockColumnDetails()
        {
            var list = new List<BprColumnDetail>();

            list.Add(new BprColumnDetail { ColumnPropId = 1, ColumnProperty = "Kategori Dampak", ColumnPropFormName = "kategori_dampak", DataType = BprFieldType.Dropdown, Options = new List<string> { "Qualitative", "Quantitative", "Reputational" }, SectionName = "Deskripsi A \u2014 Identifikasi Risiko", SectionOrder = 1, IsArray = true, HeaderColor = "#106DB6" });
            list.Add(new BprColumnDetail { ColumnPropId = 2, ColumnProperty = "Kejadian Resiko", ColumnPropFormName = "kejadian_resiko", DataType = BprFieldType.Text, SectionName = "Deskripsi A \u2014 Identifikasi Risiko", SectionOrder = 1, IsArray = true, HeaderColor = "#106DB6" });
            list.Add(new BprColumnDetail { ColumnPropId = 3, ColumnProperty = "Penyebab Resiko", ColumnPropFormName = "penyebab_resiko", DataType = BprFieldType.LongText, SectionName = "Deskripsi A \u2014 Identifikasi Risiko", SectionOrder = 1, IsArray = true, HeaderColor = "#106DB6" });

            list.Add(new BprColumnDetail { ColumnPropId = 4, ColumnProperty = "Deskripsi Dampak", ColumnPropFormName = "deskripsi_dampak", DataType = BprFieldType.RichText, SectionName = "Deskripsi B \u2014 Penilaian Dampak", SectionOrder = 2, HeaderColor = "#ABC437" });
            list.Add(new BprColumnDetail { ColumnPropId = 5, ColumnProperty = "Pengisian LPO (bbls)", ColumnPropFormName = "pengisian_lpo", DataType = BprFieldType.Number, SectionName = "Deskripsi B \u2014 Penilaian Dampak", SectionOrder = 2, HeaderColor = "#ABC437" });
            list.Add(new BprColumnDetail { ColumnPropId = 6, ColumnProperty = "Nilai Dampak", ColumnPropFormName = "nilai_dampak", DataType = BprFieldType.Currency, SectionName = "Deskripsi B \u2014 Penilaian Dampak", SectionOrder = 2, HeaderColor = "#ABC437" });

            list.Add(new BprColumnDetail { ColumnPropId = 7, ColumnProperty = "Scale - Impact", ColumnPropFormName = "scale_impact", DataType = BprFieldType.Dropdown, Options = new List<string> { "1", "2", "3", "4", "5" }, SectionName = "Deskripsi C \u2014 Skala & Probabilitas Risiko", SectionOrder = 3, HeaderColor = "#5A595D" });
            list.Add(new BprColumnDetail { ColumnPropId = 8, ColumnProperty = "Scale - Probability", ColumnPropFormName = "scale_probability", DataType = BprFieldType.Dropdown, Options = new List<string> { "1", "2", "3", "4", "5" }, SectionName = "Deskripsi C \u2014 Skala & Probabilitas Risiko", SectionOrder = 3, HeaderColor = "#5A595D" });

            return list;
        }

        private List<BprInputan> getMockInputans()
        {
            var list = new List<BprInputan>();

            list.Add(new BprInputan { TransactionStatusId = 323201, ColumnPropId = 1, ColumnProperty = "Kategori Dampak", ColumnPropFormName = "kategori_dampak", Value = "Qualitative", Step = 1, Times = 1, LineIndex = 0 });
            list.Add(new BprInputan { TransactionStatusId = 323201, ColumnPropId = 1, ColumnProperty = "Kategori Dampak", ColumnPropFormName = "kategori_dampak", Value = "Quantitative", Step = 1, Times = 1, LineIndex = 1 });
            list.Add(new BprInputan { TransactionStatusId = 323201, ColumnPropId = 1, ColumnProperty = "Kategori Dampak", ColumnPropFormName = "kategori_dampak", Value = "Reputational", Step = 1, Times = 1, LineIndex = 2 });
            list.Add(new BprInputan { TransactionStatusId = 323201, ColumnPropId = 2, ColumnProperty = "Kejadian Resiko", ColumnPropFormName = "kejadian_resiko", Value = "Technical Failure", Step = 1, Times = 1, LineIndex = 0 });
            list.Add(new BprInputan { TransactionStatusId = 323201, ColumnPropId = 2, ColumnProperty = "Kejadian Resiko", ColumnPropFormName = "kejadian_resiko", Value = "Supply Chain Disruption", Step = 1, Times = 1, LineIndex = 1 });
            list.Add(new BprInputan { TransactionStatusId = 323201, ColumnPropId = 3, ColumnProperty = "Penyebab Resiko", ColumnPropFormName = "penyebab_resiko", Value = "Equipment Aging", Step = 1, Times = 1, LineIndex = 0 });
            list.Add(new BprInputan { TransactionStatusId = 323201, ColumnPropId = 3, ColumnProperty = "Penyebab Resiko", ColumnPropFormName = "penyebab_resiko", Value = "Human Error", Step = 1, Times = 1, LineIndex = 1 });
            list.Add(new BprInputan { TransactionStatusId = 323201, ColumnPropId = 4, ColumnProperty = "Deskripsi Dampak", ColumnPropFormName = "deskripsi_dampak", Value = "Production Loss", Step = 1, Times = 1, LineIndex = 0 });
            list.Add(new BprInputan { TransactionStatusId = 323201, ColumnPropId = 5, ColumnProperty = "Pengisian LPO (bbls)", ColumnPropFormName = "pengisian_lpo", Value = "500", Step = 1, Times = 1, LineIndex = 0 });
            list.Add(new BprInputan { TransactionStatusId = 323201, ColumnPropId = 6, ColumnProperty = "Nilai Dampak", ColumnPropFormName = "nilai_dampak", Value = "2500000", Step = 1, Times = 1, LineIndex = 0 });
            list.Add(new BprInputan { TransactionStatusId = 323201, ColumnPropId = 7, ColumnProperty = "Scale - Impact", ColumnPropFormName = "scale_impact", Value = "3", Step = 1, Times = 1, LineIndex = 0 });
            list.Add(new BprInputan { TransactionStatusId = 323201, ColumnPropId = 8, ColumnProperty = "Scale - Probability", ColumnPropFormName = "scale_probability", Value = "2", Step = 1, Times = 1, LineIndex = 0 });

            list.Add(new BprInputan { TransactionStatusId = 323303, ColumnPropId = 1, ColumnProperty = "Kategori Dampak", ColumnPropFormName = "kategori_dampak", Value = "Quantitative", Step = 15, Times = 1, LineIndex = 0 });
            list.Add(new BprInputan { TransactionStatusId = 323303, ColumnPropId = 2, ColumnProperty = "Kejadian Resiko", ColumnPropFormName = "kejadian_resiko", Value = "", Step = 15, Times = 1, LineIndex = 0 });
            list.Add(new BprInputan { TransactionStatusId = 323303, ColumnPropId = 3, ColumnProperty = "Penyebab Resiko", ColumnPropFormName = "penyebab_resiko", Value = "", Step = 15, Times = 1, LineIndex = 0 });
            list.Add(new BprInputan { TransactionStatusId = 323303, ColumnPropId = 4, ColumnProperty = "Deskripsi Dampak", ColumnPropFormName = "deskripsi_dampak", Value = "", Step = 15, Times = 1, LineIndex = 0 });
            list.Add(new BprInputan { TransactionStatusId = 323303, ColumnPropId = 5, ColumnProperty = "Pengisian LPO (bbls)", ColumnPropFormName = "pengisian_lpo", Value = "0", Step = 15, Times = 1, LineIndex = 0 });
            list.Add(new BprInputan { TransactionStatusId = 323303, ColumnPropId = 6, ColumnProperty = "Nilai Dampak", ColumnPropFormName = "nilai_dampak", Value = "0", Step = 15, Times = 1, LineIndex = 0 });
            list.Add(new BprInputan { TransactionStatusId = 323303, ColumnPropId = 7, ColumnProperty = "Scale - Impact", ColumnPropFormName = "scale_impact", Value = "2", Step = 15, Times = 1, LineIndex = 0 });
            list.Add(new BprInputan { TransactionStatusId = 323303, ColumnPropId = 8, ColumnProperty = "Scale - Probability", ColumnPropFormName = "scale_probability", Value = "3", Step = 15, Times = 1, LineIndex = 0 });

            return list;
        }

        // Endpoint utama untuk halaman Index BPR
        [Route("~/")]
        [Route("")]
        [Route("Index")]
        public IActionResult Index()
        {
            ViewData["Title"] = "BPR - Pra Pengusulan NBD";
            
            // Ambil semua mock data transaksi lalu pisahkan yang parent
            var allTransactions = getMockTransactions();
            var parents = allTransactions.Where(x => x.PrevStatusId == 0).ToList();
            var model = new BprIndexViewModel
            {
                ParentTransactions = parents,
                AllTransactions = allTransactions
            };
            return View(model);
        }

        // Mengambil rantai silsilah (ancestor) dari sebuah transaksi
        [HttpGet("GetAncestorChain")]
        public IActionResult GetAncestorChain([FromQuery] int transactionId)
        {
            var allTransactions = getMockTransactions();
            var target = allTransactions.FirstOrDefault(x => x.TransactionId == transactionId);
            if (target == null)
                return NotFound();

            var ancestors = new List<BprTransaction>();
            var current = target;
            while (current != null)
            {
                ancestors.Insert(0, current);
                if (current.PrevStatusId == 0)
                    break;
                current = allTransactions.FirstOrDefault(x => x.TransactionId == current.PrevStatusId);
            }

            var children = allTransactions
                .Where(x => x.PrevStatusId == transactionId)
                .OrderBy(x => x.TaskId)
                .ToList();

            return Json(new { ancestors = ancestors, children = children });
        }

        // Mengambil detail transaksi BPR untuk ditampilkan di sisi kanan UI (Partial View)
        [HttpGet("GetTransactionDetail")]
        public IActionResult GetTransactionDetail([FromQuery] int parentId)
        {
            var allTransactions = getMockTransactions();
            var parentOpt = allTransactions.FirstOrDefault(x => x.TransactionId == parentId);

            if (parentOpt == null)
            {
                return NotFound();
            }

            var children = allTransactions
                .Where(x => x.PrevStatusId == parentId)
                .OrderBy(x => x.TaskId)
                .ToList();

            var inputans = getMockInputans()
                .Where(i => i.TransactionStatusId == parentId)
                .ToList();

            var formSections = getMockColumnDetails()
                .GroupBy(c => new { c.SectionOrder, c.SectionName, c.HeaderColor })
                .OrderBy(g => g.Key.SectionOrder)
                .Select(g => new BprFormSection {
                    SectionName = g.Key.SectionName,
                    SectionOrder = g.Key.SectionOrder,
                    HeaderColor = g.Key.HeaderColor,
                    Columns = g.ToList()
                }).ToList();

            var model = new BprDetailViewModel {
                Parent = parentOpt,
                Children = children,
                FormSections = formSections,
                Inputans = inputans
            };

            return PartialView("_TransactionDetailPartial", model);
        }

        // Menyimpan submission data/komentar dari user
        [HttpPost("Submit")]
        public IActionResult Submit([FromForm] int parentId, [FromForm] string status, [FromForm] string comment)
        {
            var newStatus = status == "Approved" ? BprTaskStatus.Done : BprTaskStatus.Progress;
            DateTime? completeDate = status == "Approved" ? DateTime.Now : (DateTime?)null;

            var newTransaction = new BprTransaction {
                TransactionId = new Random().Next(100000, 999999),
                PrevStatusId = parentId,
                TaskId = 0,
                Title = "Update Transaksi",
                Description = comment,
                Step = 1,
                Times = 1,
                StatusTask = newStatus,
                Comment = comment,
                CheckInDate = DateTime.Now,
                CompleteDate = completeDate,
                UpdatedBy = "Current User",
                CreatedAt = DateTime.Now,
                NextActionUsers = new List<string>()
            };

            return Json(new { success = true, message = "Transaksi baru berhasil dibuat.", transactionId = newTransaction.TransactionId });
        }
    }
}
