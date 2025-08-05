using Hanson.Common.Utils;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MySqlConnector;
using RTWatchM_API.Models;
using RTWatchM_API.Services;
using StackExchange.Redis;
using System.Reflection;
using System.Text;
using DB = RTWatchM_API.Models.DbRepository;
using System.Security.Claims;
using System.Threading.RateLimiting;

namespace RTWatchM_API
{
    public class Program
    {
        private const string DB_NAME_MEMBER = "Members";
        private const string DB_NAME_FEMET = "RTWatchM";
        // Rate Limiting 常數
        private const int RATE_LIMIT_TOKEN_LIMIT = 100;
        private const int RATE_LIMIT_TOKENS_PER_PERIOD = 100;
        private static readonly TimeSpan _timeSpanFor1s = TimeSpan.FromSeconds(1);
        private const int RATE_LIMIT_QUEUE_LIMIT = 0; //允許排隊的請求數量, 0表示不允許排隊
        public const int MAX_API_RETURN_LIMIT = 100;  // API 回傳數量限制常數
        static NLog.ILogger _logger = NLog.LogManager.GetCurrentClassLogger();
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // first run
            // dotnet tool install --global dotnet-ef

            // Add services to the container.
            // dotnet ef dbcontext scaffold "server=192.168.240.235;port=3306;database=RTWatchM;user=root;password=Femet-24246617" "Pomelo.EntityFrameworkCore.MySql" -o Models/DbRepository -f -c FemetContext --no-onconfiguring
            //dotnet ef dbcontext scaffold "server=192.168.240.235;port=3306;database=Members;user=root;password=Femet-24246617" "Pomelo.EntityFrameworkCore.MySql" -o Models/DbRepository -f -c MemberContext --no-onconfiguring

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            // 註冊 Redis 服務
            var redisConnection = GetRedisConnection();
            builder.Services.AddSingleton<IConnectionMultiplexer>(provider =>
                ConnectionMultiplexer.Connect(redisConnection));
            builder.Services.AddSingleton<IRedisService, RedisService>();

            var basePath = Path.GetDirectoryName(typeof(Program).Assembly.Location) ?? AppContext.BaseDirectory;

            var membersConnStr = GetDbConnect(DB_NAME_MEMBER);
            builder.Services.AddDbContext<DB.MemberContext>(options => options.UseMySql(new MySqlConnection(membersConnStr), ServerVersion.AutoDetect(membersConnStr)));

            var dbConnStr = GetDbConnect(DB_NAME_FEMET);
            builder.Services.AddDbContext<DB.FemetContext>(options => options.UseMySql(new MySqlConnection(dbConnStr), ServerVersion.AutoDetect(dbConnStr)));

            builder.Services.AddAutoMapper(typeof(Program).Assembly);
            builder.Services.AddScoped<IRepositoryWrapper, RepositoryWrapper>();

            // 添加 Rate Limiting 服務
            builder.Services.AddRateLimiter(options =>
            {
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                {
                    string key = GetRateLimiterKey(httpContext);
                    {
                        return RateLimitPartition.GetTokenBucketLimiter(
                            key,
                            _ => new TokenBucketRateLimiterOptions
                            {
                                TokenLimit = RATE_LIMIT_TOKEN_LIMIT,
                                TokensPerPeriod = RATE_LIMIT_TOKENS_PER_PERIOD,
                                ReplenishmentPeriod = _timeSpanFor1s,
                                QueueLimit = RATE_LIMIT_QUEUE_LIMIT,
                                AutoReplenishment = true
                            });
                    }
                });
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            });

            builder.Services.AddSwaggerGen(x =>
            {
                var appName = Assembly.GetExecutingAssembly().GetName().Name;
                var version = Assembly.GetExecutingAssembly().GetName().Version;

                x.SwaggerDoc($"v{version.Major}", new OpenApiInfo { Title = appName, Version = $"v{version.Major}.{version.Minor}.{version.Build}" });

                x.AddSecurityDefinition("Bearer",
                    new OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        Type = SecuritySchemeType.Http,
                        Scheme = "Bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Description = "JWT Authorization"
                    });

                x.AddSecurityRequirement(
                    new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            new string[] {}
                        }
                    });

                var xmlFile = $"{appName}.xml";
                var basePath = Path.GetDirectoryName(typeof(Program).Assembly.Location) ?? AppContext.BaseDirectory;
                var xmlPath = Path.Combine(basePath, xmlFile);
                x.IncludeXmlComments(xmlPath, true);
            });
            builder.Services.AddSwaggerGenNewtonsoftSupport();
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                var setting = GetTokenSetting();
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateAudience = true,
                    ValidateIssuer = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = setting.Issuer,
                    ValidAudience = setting.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(setting.Key)),
                    ClockSkew = TimeSpan.Zero
                };
            });

            //TODO: 新增到其他專案白名單功能
            builder.Services.AddScoped<IpWhitelistFilter>();

            builder.Services.AddControllers().AddNewtonsoftJson();

            //TODO: 評估是否新增到其他專案
            //builder.Services.AddControllers().AddNewtonsoftJson(options =>
            //{
            //    //TODO: 是否把 null 移除
            //    options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
            //});

            var app = builder.Build();

            if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
            {

                app.UseSwagger();
                app.UseSwaggerUI(x =>
                {
                    var version = Assembly.GetExecutingAssembly().GetName().Version;
                    var major = $"v{version.Major}";
                    x.SwaggerEndpoint($"/swagger/{major}/swagger.json", $"API Document v{version.Major}.{version.Minor}.{version.Build}");
                });
            }



            var staticFilesPath = Path.Combine(builder.Environment.ContentRootPath, "content");
            _logger.Info(staticFilesPath);
            if (!Directory.Exists(staticFilesPath))
            {
                _logger.Info($"Create static files:{staticFilesPath}");
                Directory.CreateDirectory(staticFilesPath);
            }
            _logger.Info($"static files path:{staticFilesPath}");
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(staticFilesPath),
                RequestPath = "/content"
            });

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            // 啟用 Rate Limiting
            app.UseRateLimiter();
            app.Run();
        }
        private static string GetRateLimiterKey(HttpContext httpContext)
        {
            var userId = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                return $"user:{userId}";
            }
            var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            return $"ip:{ip}";
        }
        /// <summary>
        /// AES256 加解密使用
        /// </summary>
        /// <returns>key</returns>
        internal static string GetSecretKey()
        {
#if DEBUG
            Environment.SetEnvironmentVariable("SECRET_KEY", "femet".ToMD5());
#endif
            return Environment.GetEnvironmentVariable("SECRET_KEY") ?? string.Empty;
        }
        private static string GetDbConnect(string dbName)
        {
#if DEBUG
            Environment.SetEnvironmentVariable("DB_HOST", "70.157.64.23");
           
            Environment.SetEnvironmentVariable("DB_PORT", "3306");
            Environment.SetEnvironmentVariable("DB_USER", "rtwatchm_api");
            Environment.SetEnvironmentVariable("DB_PWD", "Femet-24246617");
#endif
            var host = Environment.GetEnvironmentVariable("DB_HOST");
            var port = Environment.GetEnvironmentVariable("DB_PORT");
            if (string.IsNullOrEmpty(port))
                port = "3306";
            var user = Environment.GetEnvironmentVariable("DB_USER");
            var password = Environment.GetEnvironmentVariable("DB_PWD");
            return $"server={host};port={port};database={dbName};user={user};password={password}";
        }

        /// <summary>
        /// IP 白名單
        /// </summary>
        /// <returns></returns>
        internal static string[] GetIpWhitelist()
        {
#if DEBUG
            Environment.SetEnvironmentVariable("IP_WHITELIST", "20.0.13.42/32,20.0.13.0/24");
#endif

            return (Environment.GetEnvironmentVariable("IP_WHITELIST") ?? string.Empty).Split(',');
        }
        /// <summary>
        /// 取得TOKEN 相關設定參數
        /// </summary>
        /// <returns></returns>
        internal static TokenSetting GetTokenSetting()
        {
#if DEBUG
            Environment.SetEnvironmentVariable("REFRESH_TOKEN_EXPIRE_DAY", "1");
            Environment.SetEnvironmentVariable("TOKEN_EXPIRE_SEC", "300000");
            Environment.SetEnvironmentVariable("TOKEN_ISSUER", "Femet");
            Environment.SetEnvironmentVariable("TOKEN_AUDIENCE", "AccountApiClient");
            Environment.SetEnvironmentVariable("TOKEN_KEY", "cf33b4cb1655049cdbfed97c2d717ed4");
#endif
            var refreshDay = Environment.GetEnvironmentVariable("REFRESH_TOKEN_EXPIRE_DAY").ToDouble();
            var expireSec = Environment.GetEnvironmentVariable("TOKEN_EXPIRE_SEC").ToDouble();
            return new TokenSetting()
            {
                Issuer = Environment.GetEnvironmentVariable("TOKEN_ISSUER") ?? string.Empty,
                Audience = Environment.GetEnvironmentVariable("TOKEN_AUDIENCE") ?? string.Empty,
                Key = Environment.GetEnvironmentVariable("TOKEN_KEY") ?? string.Empty,
                ExpirationTime = TimeSpan.FromSeconds(expireSec),
                RefreshTokenExpirationTime = TimeSpan.FromDays(refreshDay),
            };

        }

        /// <summary>
        /// SET  GroupNo
        /// </summary>
        /// <returns>groupNo</returns>
        internal static string GetGroupNo()
        {
#if DEBUG
            Environment.SetEnvironmentVariable("GROUP_NO", "app_user_group");

#endif
            return Environment.GetEnvironmentVariable("GROUP_NO") ?? string.Empty;
        }

        /// <summary>
        /// 取得 Redis 連線字串
        /// </summary>
        /// <returns></returns>
        internal static string GetRedisConnection()
        {
#if DEBUG
            Environment.SetEnvironmentVariable("REDIS_HOST", "192.168.240.235");
            Environment.SetEnvironmentVariable("REDIS_PORT", "6379");
            Environment.SetEnvironmentVariable("REDIS_DB", "5");
#endif
            var host = Environment.GetEnvironmentVariable("REDIS_HOST");
            var port = Environment.GetEnvironmentVariable("REDIS_PORT");
            if (string.IsNullOrEmpty(port))
                port = "6379";

            var db = Environment.GetEnvironmentVariable("REDIS_DB");
            var connectionString = $"{host}:{port}";

            // 如果指定了資料庫，則添加到連接字串中
            if (!string.IsNullOrEmpty(db))
            {
                connectionString += $",defaultDatabase={db}";
            }

            return connectionString;
        }
    }
}
