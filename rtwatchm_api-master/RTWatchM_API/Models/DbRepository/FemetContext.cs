using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace RTWatchM_API.Models.DbRepository;

public partial class FemetContext : DbContext
{
    public FemetContext(DbContextOptions<FemetContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ClinicalNote> ClinicalNotes { get; set; }

    public virtual DbSet<Device> Devices { get; set; }

    public virtual DbSet<DeviceMeasurement> DeviceMeasurements { get; set; }

    public virtual DbSet<DeviceMeasurementView> DeviceMeasurementViews { get; set; }

    public virtual DbSet<EmsfileRecord> EmsfileRecords { get; set; }

    public virtual DbSet<EmsmedicalRecord> EmsmedicalRecords { get; set; }

    public virtual DbSet<Emsrecord> Emsrecords { get; set; }

    public virtual DbSet<EmsrecordDetail> EmsrecordDetails { get; set; }

    public virtual DbSet<Measure> Measures { get; set; }

    public virtual DbSet<MeasureCode> MeasureCodes { get; set; }

    public virtual DbSet<MeasurementSummary> MeasurementSummaries { get; set; }

    public virtual DbSet<MedicalFileDetail> MedicalFileDetails { get; set; }

    public virtual DbSet<MedicalFileRecord> MedicalFileRecords { get; set; }

    public virtual DbSet<MemberRecord> MemberRecords { get; set; }

    public virtual DbSet<PatientCareRecord> PatientCareRecords { get; set; }

    public virtual DbSet<PatientCaseRecord> PatientCaseRecords { get; set; }

    public virtual DbSet<PatientFileRecord> PatientFileRecords { get; set; }

    public virtual DbSet<PiiRecord> PiiRecords { get; set; }

    public virtual DbSet<Setting> Settings { get; set; }

    public virtual DbSet<SportCode> SportCodes { get; set; }

    public virtual DbSet<SportDetail> SportDetails { get; set; }

    public virtual DbSet<SportRecord> SportRecords { get; set; }

    public virtual DbSet<VitalSignDetail> VitalSignDetails { get; set; }

    public virtual DbSet<VitalSignLimitRecord> VitalSignLimitRecords { get; set; }

    public virtual DbSet<VitalSignLimitType> VitalSignLimitTypes { get; set; }

    public virtual DbSet<VitalSignRecord> VitalSignRecords { get; set; }

    public virtual DbSet<VitalSingNotUploadView> VitalSingNotUploadViews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<ClinicalNote>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.Id)
                .HasMaxLength(32)
                .HasComment("MD5(CardId,GroupNo,RecordTime)");
            entity.Property(e => e.CardId)
                .HasMaxLength(48)
                .HasComment("卡片代碼(AES256加密)");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.GroupNo)
                .HasMaxLength(20)
                .HasComment("群組代碼");
            entity.Property(e => e.MemberId)
                .HasMaxLength(32)
                .HasComment("MD5(CardId&GroupNo)");
            entity.Property(e => e.Note)
                .HasComment("記錄內容")
                .HasColumnType("text");
            entity.Property(e => e.NoteType)
                .HasComment("0=不分類, 1=照護記錄, 2=護理紀錄, 3=臨床紀錄")
                .HasColumnType("int(11)");
            entity.Property(e => e.RecordTimestamp)
                .HasComment("紀錄時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("更新時間")
                .HasColumnType("bigint(20)");
        });

        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasKey(e => e.DeviceId).HasName("PRIMARY");

            entity.ToTable("Device");

            entity.Property(e => e.DeviceId)
                .HasMaxLength(17)
                .HasComment("設備代碼")
                .HasColumnName("DeviceID");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.DeviceName)
                .HasMaxLength(50)
                .HasComment("設備名稱");
            entity.Property(e => e.DeviceType)
                .HasComment("類別")
                .HasColumnType("int(11)");
            entity.Property(e => e.Enabled).HasComment("是否啟用 TRUE:1,FALSE:0");
            entity.Property(e => e.Platform)
                .HasMaxLength(50)
                .HasComment("平台");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("修改時間")
                .HasColumnType("bigint(20)");
        });

        modelBuilder.Entity<DeviceMeasurement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.DeviceId, "DeviceId");

            entity.Property(e => e.Id)
                .HasMaxLength(32)
                .HasComment("MD5(DeviceID + MeasureTIme)");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.DeviceId)
                .HasMaxLength(17)
                .HasComment("設備代碼(Mac Address)")
                .HasColumnName("DeviceID");
            entity.Property(e => e.MeasureTime)
                .HasComment("量測時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("修改時間")
                .HasColumnType("bigint(20)");

            entity.HasOne(d => d.Device).WithMany(p => p.DeviceMeasurements)
                .HasForeignKey(d => d.DeviceId)
                .HasConstraintName("DeviceId");
        });

        modelBuilder.Entity<DeviceMeasurementView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("DeviceMeasurementView");

            entity.Property(e => e.Count).HasColumnType("bigint(21)");
            entity.Property(e => e.DeviceId)
                .HasMaxLength(17)
                .HasDefaultValueSql("''")
                .HasColumnName("DeviceID");
            entity.Property(e => e.DeviceName)
                .HasMaxLength(50)
                .HasDefaultValueSql("''");
            entity.Property(e => e.MeasureDate).HasColumnType("bigint(21)");
            entity.Property(e => e.MeasureTime).HasColumnType("bigint(20)");
        });

        modelBuilder.Entity<EmsfileRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("EMSFileRecords", tb => tb.HasComment("存放檔案使用"));

            entity.HasIndex(e => e.RecordId, "FK_EMSFileRecord_BindId");

            entity.Property(e => e.Id)
                .HasComment("自動加號")
                .HasColumnType("int(11)");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.ExtensionName)
                .HasMaxLength(10)
                .HasComment("副檔名");
            entity.Property(e => e.FileName)
                .HasMaxLength(255)
                .HasComment("檔案名稱");
            entity.Property(e => e.RecordId)
                .HasMaxLength(32)
                .HasComment("綁定代碼(非唯一值)");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasComment("依自行指定檔案分類");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("修改時間")
                .HasColumnType("bigint(20)");

            entity.HasOne(d => d.Record).WithMany(p => p.EmsfileRecords)
                .HasForeignKey(d => d.RecordId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EMSFileRecord_BindId");
        });

        modelBuilder.Entity<EmsmedicalRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("EMSMedicalRecords");

            entity.HasIndex(e => e.RecordId, "FK_MedicalRecords_RecordId");

            entity.Property(e => e.Id)
                .HasComment("自動加號")
                .HasColumnType("int(11)");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.Name)
                .HasMaxLength(32)
                .HasComment("藥名");
            entity.Property(e => e.RecordId)
                .HasMaxLength(32)
                .HasComment("ERecord.Id");
            entity.Property(e => e.Unit)
                .HasMaxLength(12)
                .HasComment("用藥單位");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("更新時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.UsedTimestamp)
                .HasComment("紀錄時間")
                .HasColumnType("bigint(20)");

            entity.HasOne(d => d.Record).WithMany(p => p.EmsmedicalRecords)
                .HasForeignKey(d => d.RecordId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MedicalRecords_RecordId");
        });

        modelBuilder.Entity<Emsrecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("EMSRecords");

            entity.Property(e => e.Id)
                .HasMaxLength(32)
                .HasComment("MD5(IdNumber,RecordTimestamp)");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.IdNumber)
                .HasMaxLength(48)
                .HasComment("IdNumber代碼(AES256加密)");
            entity.Property(e => e.IdNumberHash)
                .HasMaxLength(32)
                .HasComment("MD5(IdNumber)");
            entity.Property(e => e.RecordTimestamp)
                .HasComment("紀錄時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.Tid)
                .HasMaxLength(30)
                .HasComment("救護 temsis id")
                .HasColumnName("TId");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("更新時間")
                .HasColumnType("bigint(20)");
        });

        modelBuilder.Entity<EmsrecordDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("EMSRecordDetails");

            entity.HasIndex(e => e.RecordId, "FK_RecordDetail_RecordId");

            entity.Property(e => e.Id)
                .HasComment("自動加號")
                .HasColumnType("int(11)");
            entity.Property(e => e.Key)
                .HasMaxLength(4)
                .HasComment("問卷Key");
            entity.Property(e => e.RecordId)
                .HasMaxLength(32)
                .HasComment("ERecords.Id");
            entity.Property(e => e.State).HasComment("是否勾選 或是 勾選 Y");
            entity.Property(e => e.StateN).HasComment("是否勾選 N");
            entity.Property(e => e.Value)
                .HasMaxLength(20)
                .HasComment("參數值");

            entity.HasOne(d => d.Record).WithMany(p => p.EmsrecordDetails)
                .HasForeignKey(d => d.RecordId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecordDetail_RecordId");
        });

        modelBuilder.Entity<Measure>(entity =>
        {
            entity.HasKey(e => e.Code).HasName("PRIMARY");

            entity.ToTable("Measure");

            entity.Property(e => e.Code).HasMaxLength(4);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<MeasureCode>(entity =>
        {
            entity.HasKey(e => e.Code).HasName("PRIMARY");

            entity.Property(e => e.Code)
                .HasMaxLength(4)
                .HasComment("量測代碼 A:一般使用, B:體脂，E: SDNN, P:血液報告");
            entity.Property(e => e.Alias)
                .HasMaxLength(150)
                .HasComment("量測別名");
            entity.Property(e => e.CreateTimestamp)
                .HasDefaultValueSql("'1749348205000'")
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasComment("量測名稱");
            entity.Property(e => e.Remark)
                .HasMaxLength(200)
                .HasComment("備註");
            entity.Property(e => e.UpdateTimestamp)
                .HasDefaultValueSql("'1749348205000'")
                .HasComment("修改時間")
                .HasColumnType("bigint(20)");
        });

        modelBuilder.Entity<MeasurementSummary>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("MeasurementSummary");

            entity.HasIndex(e => e.DeviceId, "device");

            entity.Property(e => e.Id)
                .HasMaxLength(32)
                .HasComment("MD5(DeviceID + MeasureDate)");
            entity.Property(e => e.Count)
                .HasComment("量測次數")
                .HasColumnType("int(11)");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.DeviceId)
                .HasMaxLength(17)
                .HasComment("設備代碼")
                .HasColumnName("DeviceID");
            entity.Property(e => e.MeasureDate)
                .HasComment("量測日期")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.MeasureTime)
                .HasComment("量測時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("修改時間")
                .HasColumnType("bigint(20)");

            entity.HasOne(d => d.Device).WithMany(p => p.MeasurementSummaries)
                .HasForeignKey(d => d.DeviceId)
                .HasConstraintName("device");
        });

        modelBuilder.Entity<MedicalFileDetail>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.FilePath })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.Property(e => e.Id)
                .HasMaxLength(48)
                .HasComment("MedicalFileRecordId");
            entity.Property(e => e.FilePath).HasComment("檔案原始路徑");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.FileContent).HasComment("Base64編碼內容");
            entity.Property(e => e.FileExtension)
                .HasMaxLength(20)
                .HasComment("副檔名");
            entity.Property(e => e.MeasureTimestamp)
                .HasComment("影像產生時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("更新時間")
                .HasColumnType("bigint(20)");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.MedicalFileDetails)
                .HasForeignKey(d => d.Id)
                .HasConstraintName("MedicalFileRecordId");
        });

        modelBuilder.Entity<MedicalFileRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("MedicalFileRecord");

            entity.Property(e => e.Id)
                .HasMaxLength(32)
                .HasComment("(cardId_measureTime_type)MD5");
            entity.Property(e => e.CardId)
                .HasMaxLength(48)
                .HasComment("卡號(AES256加密)");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.DepartmentId)
                .HasMaxLength(20)
                .HasComment("科別ID");
            entity.Property(e => e.GroupNo)
                .HasMaxLength(20)
                .HasComment("群組代碼");
            entity.Property(e => e.MeasureTimestamp)
                .HasComment("檢測時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.Type)
                .HasComment("醫療檢查類型 0:ECG, 1:xray, 2:Ultrasound, 3:EMR(緊急醫療救護), 4:BODYCOMP(身體組成)")
                .HasColumnType("int(11)");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("修改時間")
                .HasColumnType("bigint(20)");
        });

        modelBuilder.Entity<MemberRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("MemberRecord");

            entity.Property(e => e.Id)
                .HasMaxLength(32)
                .HasComment("MD5(CardId,GroupNo)");
            entity.Property(e => e.Address)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasComment("地址");
            entity.Property(e => e.BirthdayTimestamp)
                .HasComment("生日")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.CardId)
                .HasMaxLength(70)
                .HasComment("卡片代碼(AES256加密)");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.GroupNo)
                .HasMaxLength(20)
                .HasComment("群組代碼");
            entity.Property(e => e.IdNumber)
                .HasMaxLength(70)
                .HasComment("身份證號(AES256加密)");
            entity.Property(e => e.JoinTimestamp)
                .HasComment("加入時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.Mail)
                .HasMaxLength(80)
                .HasComment("Mail(AES256加密) ");
            entity.Property(e => e.Name)
                .HasMaxLength(70)
                .HasComment("使用者姓名(AES256加密)");
            entity.Property(e => e.Nationality)
                .HasMaxLength(50)
                .HasComment("國藉");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(70)
                .HasComment("電話(AES256加密)");
            entity.Property(e => e.Sex)
                .HasDefaultValueSql("'2'")
                .HasComment("0:Unknown,1:Male,2:Female(預設值)")
                .HasColumnType("int(3)");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("修改時間")
                .HasColumnType("bigint(20)");
        });

        modelBuilder.Entity<PatientCareRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("PatientCareRecord", tb => tb.HasComment("病人照護紀錄"));

            entity.Property(e => e.Id)
                .HasMaxLength(32)
                .HasComment("MD5(CardId,GroupNo,MaintainTime)");
            entity.Property(e => e.CardId)
                .HasMaxLength(48)
                .HasComment("卡號/病歷號(AES256)");
            entity.Property(e => e.Content)
                .HasComment("內容")
                .HasColumnType("mediumtext");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.GroupNo)
                .HasMaxLength(20)
                .HasComment("群組代碼");
            entity.Property(e => e.MaintainMethod)
                .HasComment("1=例行性電訪或家訪,2=專業人員訪視,3=量測值異常,4=逾時未回傳,5=檢驗異常,6=急診關懷,7=住院關懷,8=緊急處理,9=生理量測裝機,10=視訊應用,11=電郵,12=郵寄,13=設備故障,14=系統更新,15=簡訊,16=生活資源事宜,17=社區定點服務,18=機構住民訪視,19=門診協助,20=藥事安全,21=遠距衛教,22=視訊諮詢服務,23=視訊探視服務,24=遠距會診及照會,25=收案,26=結案,27=轉案,28=評估,29=生理量測,30=CallCenter,31=其它,32=電訪,33=家訪,34=來電處理,35=一般記錄")
                .HasColumnType("int(11)");
            entity.Property(e => e.MaintainRole)
                .HasComment("0=個管師,1=醫師")
                .HasColumnType("int(11)");
            entity.Property(e => e.Maintainer)
                .HasMaxLength(20)
                .HasComment("維護人員");
            entity.Property(e => e.RecordTimestamp)
                .HasComment("紀錄時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("更新時間")
                .HasColumnType("bigint(20)");
        });

        modelBuilder.Entity<PatientCaseRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.Id)
                .HasMaxLength(32)
                .HasComment("MD5(CardId,GroupNo)");
            entity.Property(e => e.AdmittingDoctor)
                .HasMaxLength(100)
                .HasComment("收案醫生");
            entity.Property(e => e.CaseCloseDate)
                .HasComment("結案日")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.CaseOpenDate)
                .HasComment("收案日")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("創建時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("更新時間")
                .HasColumnType("bigint(20)");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.PatientCaseRecord)
                .HasForeignKey<PatientCaseRecord>(d => d.Id)
                .HasConstraintName("fk_patient_member");
        });

        modelBuilder.Entity<PatientFileRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable(tb => tb.HasComment("存放檔案使用"));

            entity.Property(e => e.Id)
                .HasComment("自動加號")
                .HasColumnType("int(11)");
            entity.Property(e => e.CardId)
                .HasMaxLength(70)
                .HasComment("綁定代碼(非唯一值)");
            entity.Property(e => e.CardIdHash)
                .HasMaxLength(32)
                .HasComment("MD5(CardId)");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.ExtensionName)
                .HasMaxLength(10)
                .HasComment("副檔名");
            entity.Property(e => e.FileName)
                .HasMaxLength(255)
                .HasComment("檔案名稱");
            entity.Property(e => e.RecordTimestamp)
                .HasComment("檔案產出時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.SourceClient)
                .HasMaxLength(50)
                .HasComment("檔案取得來源");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasComment("依自行指定檔案分類");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("修改時間")
                .HasColumnType("bigint(20)");
        });

        modelBuilder.Entity<PiiRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("PiiRecord");

            entity.HasIndex(e => e.MemberId, "FK_PiiRecordMemberId");

            entity.Property(e => e.Id)
                .HasComment("流水號")
                .HasColumnType("int(11)");
            entity.Property(e => e.Content)
                .HasComment("PII 授權內容")
                .HasColumnType("text");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.IsUpload)
                .HasDefaultValueSql("'1'")
                .HasComment("是否上傳後端平台");
            entity.Property(e => e.MemberId)
                .HasMaxLength(32)
                .HasComment("MemberId(MD5 hash)");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("修改時間")
                .HasColumnType("bigint(20)");
        });

        modelBuilder.Entity<Setting>(entity =>
        {
            entity.HasKey(e => e.GroupNo).HasName("PRIMARY");

            entity.ToTable("Setting");

            entity.Property(e => e.GroupNo)
                .HasMaxLength(20)
                .HasComment("群組代碼");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.LicenseDescription)
                .HasComment("授權文件內容")
                .HasColumnType("text");
            entity.Property(e => e.PageTimeout)
                .HasComment("返回首頁的 Timeout ms")
                .HasColumnType("int(11)");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("修改時間")
                .HasColumnType("bigint(20)");
        });

        modelBuilder.Entity<SportCode>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Alias)
                .HasMaxLength(150)
                .HasComment("量測別名");
            entity.Property(e => e.Code)
                .HasMaxLength(4)
                .HasComment("代碼 S:一般使用");
            entity.Property(e => e.CreateTimestamp)
                .HasDefaultValueSql("'1749348205000'")
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasComment("量測名稱");
            entity.Property(e => e.Remark)
                .HasMaxLength(200)
                .HasComment("備註");
            entity.Property(e => e.UpdateTimestamp)
                .HasDefaultValueSql("'1749348205000'")
                .HasComment("修改時間")
                .HasColumnType("bigint(20)");
        });

        modelBuilder.Entity<SportDetail>(entity =>
        {
            entity.HasNoKey();

            entity.HasIndex(e => e.Id, "FK_SportDetail_SportId");

            entity.Property(e => e.Id)
                .HasMaxLength(32)
                .HasComment("Sport Id(MD5)");
            entity.Property(e => e.Key)
                .HasMaxLength(4)
                .HasComment("運動代碼");
            entity.Property(e => e.Value)
                .HasMaxLength(48)
                .HasComment("量測數值(AES256加密)");

            entity.HasOne(d => d.IdNavigation).WithMany()
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SportDetail_SportId");
        });

        modelBuilder.Entity<SportRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.Id)
                .HasMaxLength(32)
                .HasComment("MD5(CardId,GroupNo,MeasureTime)");
            entity.Property(e => e.CardId)
                .HasMaxLength(48)
                .HasComment("卡片代碼(AES256加密)");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.FileId)
                .HasMaxLength(32)
                .HasComment("存放在FileRecord中的檔案 ID");
            entity.Property(e => e.GroupNo)
                .HasMaxLength(20)
                .HasComment("群組代碼");
            entity.Property(e => e.MemberId)
                .HasMaxLength(32)
                .HasComment("MD5(CardId&GroupNo)");
            entity.Property(e => e.SourceClient)
                .HasMaxLength(100)
                .HasComment("資料來源");
            entity.Property(e => e.SportCategory)
                .HasComment("0=不分類")
                .HasColumnType("int(11)");
            entity.Property(e => e.SportDevice)
                .HasMaxLength(50)
                .HasComment("使用或上傳設備");
            entity.Property(e => e.SportTimestamp)
                .HasComment("紀錄時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.SportType)
                .HasComment("0=不分類")
                .HasColumnType("int(11)");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("更新時間")
                .HasColumnType("bigint(20)");
        });

        modelBuilder.Entity<VitalSignDetail>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.Key })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.Property(e => e.Id)
                .HasMaxLength(32)
                .HasComment("量測id(MD5)");
            entity.Property(e => e.Key)
                .HasMaxLength(4)
                .HasComment("收縮壓=A001,舒張壓=A002,脈博=A003,體溫 攝氏度=A004,體重=A005,身高=A006,BMI=A007,飯前血糖=A008,飯後血糖=A009,酒測值=A010,血氧=A011,呼吸=A012,Tinita專用模式=B001,Tinita專用性別=B002,Tinita專用年紀=B003,Tinita專用身高=B004,Tinita專用體重=B005,Tinita專用淨重=B006,Tinita專用體脂率=B007,Tinita專用體脂肪重量=B008,Tinita專用除脂肪重量=B009,Tinita專用肌肉重量=B010,Tinita專用骨頭重量=B012,Tinita專用水重量=B013,Tinita專用水重率=B014,Tinita專用BMI=B015,Tinita專用理想體重=B016,Tinita專用肥胖程度=B017,Tinita專用內臟脂肪指數=B018,Tinita專用新陳代謝(kj)=B019,Tinita專用新陳代謝(KCal)=B020,Tinita專用測理想體脂肪率=B021,Tinita專用體內年齡=B022,Tinita專用生物阻抗值(6.25Khz)=B023,Tinita專用生物阻抗值(50Khz)=B025");
            entity.Property(e => e.Value)
                .HasMaxLength(48)
                .HasComment("量測數值(AES256加密)");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.VitalSignDetails)
                .HasForeignKey(d => d.Id)
                .HasConstraintName("VitalSignData");
        });

        modelBuilder.Entity<VitalSignLimitRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("VitalSignLimitRecord", tb => tb.HasComment("量測數值上下限"));

            entity.HasIndex(e => e.Key, "Key");

            entity.HasIndex(e => e.CardId, "MemberRecord");

            entity.Property(e => e.Id)
                .HasMaxLength(32)
                .HasComment("MD5(CardId,Key)");
            entity.Property(e => e.CardId)
                .HasMaxLength(48)
                .HasComment("病歷號(AES256加密)");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.Key)
                .HasMaxLength(4)
                .HasComment("量測鍵值");
            entity.Property(e => e.Max).HasComment("最大值");
            entity.Property(e => e.Min).HasComment("最小值");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("更新時間")
                .HasColumnType("bigint(20)");

            entity.HasOne(d => d.KeyNavigation).WithMany(p => p.VitalSignLimitRecords)
                .HasForeignKey(d => d.Key)
                .HasConstraintName("VitalSignLimitRecord_ibfk_1");
        });

        modelBuilder.Entity<VitalSignLimitType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable(tb => tb.HasComment("量測數值上下限類別"));

            entity.HasIndex(e => e.Key, "Key");

            entity.Property(e => e.Id)
                .HasComment("流水號")
                .HasColumnType("int(11)");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.Key)
                .HasMaxLength(20)
                .HasComment("量測鍵值");
            entity.Property(e => e.Max).HasComment("最大值");
            entity.Property(e => e.Min).HasComment("最小值");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("修改時間")
                .HasColumnType("bigint(20)");

            entity.HasOne(d => d.KeyNavigation).WithMany(p => p.VitalSignLimitTypes)
                .HasForeignKey(d => d.Key)
                .HasConstraintName("VitalSignLimitTypes_ibfk_1");
        });

        modelBuilder.Entity<VitalSignRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("VitalSignRecord");

            entity.HasIndex(e => e.CardId, "MebmerRecord");

            entity.Property(e => e.Id)
                .HasMaxLength(32)
                .HasComment("MD5(CardId,GroupNo,MeasureTime)");
            entity.Property(e => e.CardId)
                .HasMaxLength(48)
                .HasComment("卡片代碼(AES256加密)");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.DeviceCode)
                .HasComment("量測設備代碼 Omron9020 = 1,ParamaFT205 = 2,KonghoHW3050 = 3,Nagata = 4,Microlife = 5,BionimeGM700SB = 6,InBody = 7,Tanita430 = 8,Tanita780 = 9,Tanita420 = 10,Omron9030 = 11,NagataBaby = 12,ForaGD40 = 13,Seca = 14,AlcoLifeAP4020 = 15,ForaIR42 = 16, Manual = 99")
                .HasColumnType("int(11)");
            entity.Property(e => e.GroupNo)
                .HasMaxLength(20)
                .HasComment("群組代碼");
            entity.Property(e => e.Latitude).HasComment("緯度");
            entity.Property(e => e.Longitude).HasComment("經度");
            entity.Property(e => e.MacAddress)
                .HasMaxLength(16)
                .HasComment("網卡資訊");
            entity.Property(e => e.MeasureTimestamp)
                .HasComment("量測時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.MemberId)
                .HasMaxLength(32)
                .HasComment("MD5(CardId&GroupNo)");
            entity.Property(e => e.Remark)
                .HasComment("照護記錄")
                .HasColumnType("text");
            entity.Property(e => e.SourceClient)
                .HasMaxLength(100)
                .HasComment("量測資料來源");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("更新時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.UploadState)
                .HasDefaultValueSql("'9'")
                .HasComment("8:上傳成功,9:未上傳, 7:上傳失敗")
                .HasColumnType("int(3)");
            entity.Property(e => e.VitalSignType)
                .HasComment("0=血壓, 1=血糖, 2=體脂, 3=體溫，4=酒測,5=身高體重計,99=手動輸入")
                .HasColumnType("int(11)");
        });

        modelBuilder.Entity<VitalSingNotUploadView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VitalSingNotUploadView");

            entity.Property(e => e.BirthdayTimestamp)
                .HasComment("生日")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.CardId)
                .HasMaxLength(48)
                .HasComment("卡片代碼(AES256加密)");
            entity.Property(e => e.DeviceCode)
                .HasComment("量測設備代碼 Omron9020 = 1,ParamaFT205 = 2,KonghoHW3050 = 3,Nagata = 4,Microlife = 5,BionimeGM700SB = 6,InBody = 7,Tanita430 = 8,Tanita780 = 9,Tanita420 = 10,Omron9030 = 11,NagataBaby = 12,ForaGD40 = 13,Seca = 14,AlcoLifeAP4020 = 15,ForaIR42 = 16, Manual = 99")
                .HasColumnType("int(11)");
            entity.Property(e => e.GroupNo)
                .HasMaxLength(20)
                .HasComment("群組代碼");
            entity.Property(e => e.Id)
                .HasMaxLength(32)
                .HasComment("MD5(CardId,GroupNo,MeasureTime)");
            entity.Property(e => e.IdNumber)
                .HasMaxLength(70)
                .HasComment("身份證號(AES256加密)");
            entity.Property(e => e.Key)
                .HasMaxLength(4)
                .HasComment("收縮壓=A001,舒張壓=A002,脈博=A003,體溫 攝氏度=A004,體重=A005,身高=A006,BMI=A007,飯前血糖=A008,飯後血糖=A009,酒測值=A010,血氧=A011,呼吸=A012,Tinita專用模式=B001,Tinita專用性別=B002,Tinita專用年紀=B003,Tinita專用身高=B004,Tinita專用體重=B005,Tinita專用淨重=B006,Tinita專用體脂率=B007,Tinita專用體脂肪重量=B008,Tinita專用除脂肪重量=B009,Tinita專用肌肉重量=B010,Tinita專用骨頭重量=B012,Tinita專用水重量=B013,Tinita專用水重率=B014,Tinita專用BMI=B015,Tinita專用理想體重=B016,Tinita專用肥胖程度=B017,Tinita專用內臟脂肪指數=B018,Tinita專用新陳代謝(kj)=B019,Tinita專用新陳代謝(KCal)=B020,Tinita專用測理想體脂肪率=B021,Tinita專用體內年齡=B022,Tinita專用生物阻抗值(6.25Khz)=B023,Tinita專用生物阻抗值(50Khz)=B025");
            entity.Property(e => e.Latitude).HasComment("緯度");
            entity.Property(e => e.Longitude).HasComment("經度");
            entity.Property(e => e.MacAddress)
                .HasMaxLength(16)
                .HasComment("網卡資訊");
            entity.Property(e => e.MeasureTimestamp)
                .HasComment("量測時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.MemberId)
                .HasMaxLength(32)
                .HasComment("MD5(CardId&GroupNo)");
            entity.Property(e => e.Name)
                .HasMaxLength(70)
                .HasComment("使用者姓名(AES256加密)");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(70)
                .HasComment("電話(AES256加密)");
            entity.Property(e => e.Sex)
                .HasDefaultValueSql("'2'")
                .HasComment("0:Unknown,1:Male,2:Female(預設值)")
                .HasColumnType("int(3)");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("更新時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.Value)
                .HasMaxLength(48)
                .HasComment("量測數值(AES256加密)");
            entity.Property(e => e.VitalSignType)
                .HasComment("0=血壓, 1=血糖, 2=體脂, 3=體溫，4=酒測,5=身高體重計,99=手動輸入")
                .HasColumnType("int(11)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
