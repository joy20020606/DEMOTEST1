namespace RTWatchM_API.Enums
{
    /// <summary>
    /// 維護方式1=例行性電訪或家訪,2=專業人員訪視,3=量測值異常,4=逾時未回傳,
    /// 5=檢驗異常,6=急診關懷,7=住院關懷,8=緊急處理,9=生理量測裝機,10=視訊應用,
    /// 11=電郵,12=郵寄,13=設備故障,14=系統更新,15=簡訊,16=生活資源事宜,17=社區定點服務,
    /// 18=機構住民訪視,19=門診協助,20=藥事安全,21=遠距衛教,22=視訊諮詢服務,23=視訊探視服務,
    /// 24=遠距會診及照會,25=收案,26=結案,27=轉案,28=評估,29=生理量測,30=CallCenter,31=其它,
    /// 32=電訪,33=家訪,34=來電處理,35=一般記錄
    /// </summary>
    public enum MaintainMethod
    {
        /// <summary>
        /// 例行性電訪或家訪
        /// </summary>
        RoutineVisit = 1,

        /// <summary>
        /// 專業人員訪視
        /// </summary>
        ProfessionalVisit = 2,

        /// <summary>
        /// 量測值異常
        /// </summary>
        AbnormalMeasurement = 3,

        /// <summary>
        /// 逾時未回傳
        /// </summary>
        TransmissionTimeout = 4,

        /// <summary>
        /// 檢驗異常
        /// </summary>
        AbnormalExamination = 5,

        /// <summary>
        /// 急診關懷
        /// </summary>
        EmergencyCare = 6,

        /// <summary>
        /// 住院關懷
        /// </summary>
        HospitalizedCare = 7,

        /// <summary>
        /// 緊急處理
        /// </summary>
        EmergencyHandling = 8,

        /// <summary>
        /// 生理量測裝機
        /// </summary>
        PhysiologicalEquipmentInstallation = 9,

        /// <summary>
        /// 視訊應用
        /// </summary>
        VideoApplication = 10,

        /// <summary>
        /// 電郵
        /// </summary>
        Email = 11,

        /// <summary>
        /// 郵寄
        /// </summary>
        Mail = 12,

        /// <summary>
        /// 設備故障
        /// </summary>
        EquipmentFailure = 13,

        /// <summary>
        /// 系統更新
        /// </summary>
        SystemUpdate = 14,

        /// <summary>
        /// 簡訊
        /// </summary>
        SMS = 15,

        /// <summary>
        /// 生活資源事宜
        /// </summary>
        LifeResourceMatters = 16,

        /// <summary>
        /// 社區定點服務
        /// </summary>
        CommunitySiteService = 17,

        /// <summary>
        /// 機構住民訪視
        /// </summary>
        InstitutionalResidentVisit = 18,

        /// <summary>
        /// 門診協助
        /// </summary>
        OutpatientAssistance = 19,

        /// <summary>
        /// 藥事安全
        /// </summary>
        MedicationSafety = 20,

        /// <summary>
        /// 遠距衛教
        /// </summary>
        TelehealthEducation = 21,

        /// <summary>
        /// 視訊諮詢服務
        /// </summary>
        VideoConsultationService = 22,

        /// <summary>
        /// 視訊探視服務
        /// </summary>
        VideoVisitService = 23,

        /// <summary>
        /// 遠距會診及照會
        /// </summary>
        TeleconsultationAndReferral = 24,

        /// <summary>
        /// 收案
        /// </summary>
        CaseOpening = 25,

        /// <summary>
        /// 結案
        /// </summary>
        CaseClosing = 26,

        /// <summary>
        /// 轉案
        /// </summary>
        CaseTransfer = 27,

        /// <summary>
        /// 評估
        /// </summary>
        Assessment = 28,

        /// <summary>
        /// 生理量測
        /// </summary>
        PhysiologicalMeasurement = 29,

        /// <summary>
        /// CallCenter
        /// </summary>
        CallCenter = 30,

        /// <summary>
        /// 其它
        /// </summary>
        Other = 31,

        /// <summary>
        /// 電訪
        /// </summary>
        PhoneVisit = 32,

        /// <summary>
        /// 家訪
        /// </summary>
        HomeVisit = 33,

        /// <summary>
        /// 來電處理
        /// </summary>
        IncomingCallHandling = 34,

        /// <summary>
        /// 一般記錄
        /// </summary>
        GeneralRecord = 35
    }
}