namespace RTWatchM_API.Models
{
    public static class Scopes
    {
        public const string ReadMemberRecords = "read:memberrecords";
        public const string ReadMemberByIdRecords = "read:memberByIdrecords";
        public const string CreateMemberRecords = "create:memberrecords";
        public const string UpdateMemberRecords = "update:memberrecords";
        public const string DeleteMemberRecords = "delete:memberrecords";

        public const string CreatePatientCaseRecords = "create:patientcaserecords";
        public const string UpdatePatientCaseRecords = "update:patientcaserecords";

        public const string ReadPiiRecords = "read:piirecords";
        public const string CreatePiiRecords = "create:piirecords";

        public const string ReadSetting = "read:setting";

        public const string ReadVitalSignRecords = "read:vitalsignrecords";
        public const string CreateVitalSignRecords = "create:vitalsignrecords";
        public const string UpdateVitalSignRecords = "update:vitalsignrecords";
        public const string READ_CATEGORY_VITAL_SIGN_RECORDS = "read:categoryvitalsignrecords";

        public const string READ_VITAL_SIGN_LIMIT_RECORDS = "read:vitalsignlimitrecords";
        public const string READ_VITAL_SIGN_LIMIT_RECORDS_BY_USER = "read:vitalsignlimitrecordsbyuser";
        public const string CREATE_VITAL_SIGN_LIMIT_RECORD = "create:vitalsignlimitrecord";
        public const string UPDATE_VITAL_SIGN_LIMIT_RECORD = "update:vitalsignlimitrecord";
        public const string DELETE_VITAL_SIGN_LIMIT_RECORD = "delete:vitalsignlimitrecord";
        public const string READ_VITAL_SIGN_DAILY_RECORDS = "read:vitalsigndailyrecords";

        public const string READ_DEVICES = "read:devices";
        public const string CREATE_DEVICE = "create:device";
        public const string UPDATE_DEVICE = "update:device";
        public const string DELETE_DEVICE = "delete:device";
        public const string BATCH_CREATE_DEVICES = "batch:create:devices";

        public const string GET_DEVICE_STATUS = "get:devicestatus";
        public const string GET_MEASUREMENT_COUNT_RECORD = "get:measurementcountrecord";

        public const string READ_MEDICAL_FILE_BY_ID = "get:medicalfilebyid";

        public const string READ_CARE_RECORD_BY_ID = "read:carerecordbyid";

        internal static string GetDeviceScope()
        {
            var scope = new List<string>
            {
                ReadMemberRecords,
                ReadPiiRecords,
                CreatePiiRecords,
                ReadSetting,
                CreateVitalSignRecords,
            };
            return string.Join(" ", scope);
        }

        internal static string GetUserScope()
        {
            var scope = new List<string>
            {
                ReadMemberRecords,
                ReadMemberByIdRecords,
                ReadPiiRecords,
                CreatePiiRecords,

                CreatePatientCaseRecords,
                UpdatePatientCaseRecords,

                ReadSetting,

                ReadVitalSignRecords,
                UpdateMemberRecords,
                CreateVitalSignRecords,
                UpdateVitalSignRecords,

                READ_VITAL_SIGN_LIMIT_RECORDS,
                READ_VITAL_SIGN_LIMIT_RECORDS_BY_USER,
                CREATE_VITAL_SIGN_LIMIT_RECORD,
                UPDATE_VITAL_SIGN_LIMIT_RECORD,
                DELETE_VITAL_SIGN_LIMIT_RECORD,
                READ_VITAL_SIGN_DAILY_RECORDS,

                READ_MEDICAL_FILE_BY_ID,
                READ_CARE_RECORD_BY_ID
            };
            return string.Join(" ", scope);
        }
        internal static string GetManageScope()
        {
            var scope = new List<string>
            {
                ReadMemberRecords,
                ReadMemberByIdRecords,
                CreateMemberRecords,
                UpdateMemberRecords,
                DeleteMemberRecords,

                CreatePatientCaseRecords,
                UpdatePatientCaseRecords,

                ReadPiiRecords,
                CreatePiiRecords,

                ReadSetting,

                ReadVitalSignRecords,
                CreateVitalSignRecords,
                UpdateVitalSignRecords,
                READ_CATEGORY_VITAL_SIGN_RECORDS,

                READ_VITAL_SIGN_LIMIT_RECORDS,
                READ_VITAL_SIGN_LIMIT_RECORDS_BY_USER,
                CREATE_VITAL_SIGN_LIMIT_RECORD,
                UPDATE_VITAL_SIGN_LIMIT_RECORD,
                DELETE_VITAL_SIGN_LIMIT_RECORD,
                READ_VITAL_SIGN_DAILY_RECORDS,
                READ_DEVICES,
                CREATE_DEVICE,
                UPDATE_DEVICE,
                DELETE_DEVICE,
                BATCH_CREATE_DEVICES,
                GET_DEVICE_STATUS,
                GET_MEASUREMENT_COUNT_RECORD,
                READ_MEDICAL_FILE_BY_ID,
                READ_CARE_RECORD_BY_ID
            };
            return string.Join(" ", scope);
        }

    }
}
