
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Scrinalis.Api.Common;
using Scrinalis.Api.Middleware;
using Scrinalis.Application.Security;
using Scrinalis.Domain.Helper;
using Scrinalis.Domain.Security;
using Scrinalis.Infrastructure.Security;
using StackExchange.Redis;
using System.Net.Mail;
using System.Text;

namespace Scrinalis.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // 创建 Web 应用程序的主机构建器，用于配置服务（DI）和中间件管道
            var builder = WebApplication.CreateBuilder(args);

//========================================== 1. 服务注册阶段 (Services)==========================================

            // 注册控制器服务，并接管模型绑定/校验失败时的默认行为
            builder.Services.AddControllers()
                .ConfigureApiBehaviorOptions(options =>
                {
                    // 接管模型校验错误（400）。
                    // 当 DTO 带有 [Required] 等特性且校验失败时，会调用我们自定义的工厂类，
                    // 返回前端统一期待的 { code, message, fieldErrors } 结构。
                    options.InvalidModelStateResponseFactory = ValidationResponseFactory.CreateResponse;
                });

            //跨域配置
            var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
            builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
            {
                if (allowedOrigins?.Contains("*") == true)
                {
                    p.SetIsOriginAllowed(_ => true)
                     .AllowAnyHeader()
                     .AllowAnyMethod()
                     .AllowCredentials();
                }
                else
                {
                    p.WithOrigins(allowedOrigins ?? Array.Empty<string>())
                     .AllowAnyHeader()
                     .AllowAnyMethod()
                     .AllowCredentials();
                }
            }));

            // 注册 OpenAPI (Swagger) 文档生成服务，用于提供 API 接口说明（.NET 9+ 内置）
            builder.Services.AddOpenApi();

            // 注册 JWT 鉴权服务，配置 Token 验证参数
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(o =>
                {
                    o.MapInboundClaims = false;
                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
                        ValidateAudience = true,
                        ValidAudience = builder.Configuration["JwtSettings:Audience"],
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(builder.Configuration["JwtSettings:SecretKey"]!))
                    };
                });

            // 注册健康检查服务
            builder.Services.AddHealthChecks()
                // 1. PostgreSQL 数据库
                .AddNpgSql(builder.Configuration.GetConnectionString("PostgreSql")!, name: "postgresql", tags: new[] { "db", "ready" })
                // 2. Redis 缓存
                .AddRedis(builder.Configuration.GetConnectionString("Redis")!, name: "redis", tags: new[] { "cache", "ready" })
                // 3. 系统资源检查
                .AddDiskStorageHealthCheck(setup =>
                {
                    setup.AddDrive(builder.Configuration["SystemHealthCheck:Path"] ?? "/", builder.Configuration.GetValue<long>("SystemHealthCheck:Disk", 1024));
                }, name: "disk", tags: new[] { "system", "ready" })
                .AddProcessAllocatedMemoryHealthCheck(
                    maximumMegabytesAllocated: (int)builder.Configuration.GetValue<long>("SystemHealthCheck:Memory", 512),
                    name: "memory",
                    tags: new[] { "system", "ready" });

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<IUserContext, HttpUserContext>();
            builder.Services.AddSingleton<IJwtIssuer, JwtIssuer>();
            builder.Services.AddSingleton<IAuthenticator, Authenticator>();
            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = builder.Configuration.GetConnectionString("Redis");
            });

            // 注册hybridcache
            builder.Services.AddHybridCache(o =>
            {
                o.MaximumKeyLength = 1024;
                o.MaximumPayloadBytes = 1024 * 1024; // 1MB
                o.DefaultEntryOptions = new()
                {
                    Expiration = TimeSpan.FromSeconds(30),
                    LocalCacheExpiration = TimeSpan.FromSeconds(10),
                };
            });

            //静态类传入配置
            MailHelper.InitConfig(builder.Configuration);

            // 构建 WebApplication 实例，此时所有的服务配置已经锁定
            var app = builder.Build();

// ==========================================2. 中间件管道阶段 (Middleware Pipeline) - 顺序极其重要==========================================

            // 【全局异常拦截】
            // 必须放在最前面！这样它才能包住后续所有的管道。
            // 如果放在后面，前面的中间件（如路由、鉴权）抛出异常时，它就无法捕获。
            app.UseMiddleware<GlobalRequestMiddleware>();

            // 仅在开发环境下启用 OpenAPI 文档映射
            if (app.Environment.IsDevelopment())
            {
                // 映射 OpenAPI JSON 端点（默认为 /openapi/v1.json），供 Swagger UI 或 API 客户端解析
                app.MapOpenApi();
            }

            // 【HTTPS 重定向】
            // 强制将所有 HTTP 请求 301/302 重定向到 HTTPS，确保数据传输安全。
            app.UseHttpsRedirection();

            // 【授权中间件】
            // 负责解析请求中的凭证（如 JWT Token），并校验用户是否有权限访问目标资源。
            // 注意：它必须放在 UseRouting 或 MapControllers 之前。
            app.UseAuthentication();
            app.UseAuthorization();

            // 【路由映射】
            // 将 HTTP 请求路由到对应的 Controller 和 Action 方法上。
            app.MapControllers();

            // 映射健康检查端点
            app.MapHealthChecks("/health");

            app.MapHealthChecks("/health/ready", new HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains("ready") // 只执行带 ready 标签的检查
            });

            app.MapHealthChecks("/health/db", new HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains("db") // 只执行带 db 标签的检查
            });

            app.MapHealthChecks("/health/cache", new HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains("cache") // 只执行带 cache 标签的检查
            });

            app.MapHealthChecks("/health/system", new HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains("system") // 只执行带 system 标签的检查
            });

            //启用跨域配置
            app.UseCors();

            // 启动 Web 服务器（Kestrel），开始监听端口并处理请求
            app.Run();
        }
    }
}
