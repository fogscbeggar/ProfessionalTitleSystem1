using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using ProfessionalTitleSystem.Data;
using ProfessionalTitleSystem.Inter;
using ProfessionalTitleSystem.Models;
using ProfessionalTitleSystem.Repository;
using ProfessionalTitleSystem.Services;
using ProfessionalTitleSystem.Tools;

var builder = WebApplication.CreateBuilder(args);

// 在Program.cs中配置Kestrel超时
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.AllowSynchronousIO = true;
    serverOptions.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(5);
    serverOptions.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(5);
});

// 注册SQL Server数据库上下文
builder.Services.AddDbContext<SqlServerDbContext>(options =>
{
    // 从配置中获取SQL Server连接字符串
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerConnection"));

    // 可选：配置查询跟踪行为
    options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
});

// 注册数据库备份服务
builder.Services.AddScoped<IDatabaseBackupService, DatabaseBackupService>();

// 添加 Session 服务
builder.Services.AddSession(options =>
{
    // 配置 Session 过期时间（默认20分钟，这里设置30分钟）
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    // 配置 Session Cookie 特性
    options.Cookie.HttpOnly = true; // 防止客户端脚本访问
    options.Cookie.IsEssential = true; // 标记为必要 Cookie（隐私模式下也保留）
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // 仅通过 HTTPS 传输（生产环境推荐）
});

// 添加MVC支持，并配置全局授权（所有页面默认需要登录）
builder.Services.AddControllersWithViews(options =>
{
    // 全局筛选器：要求所有请求必须经过认证
    options.Filters.Add(new AuthorizeFilter(new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build()));
});

// 配置Cookie认证（保存登录状态）
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login"; // 未登录时自动跳转的登录页地址
        //options.ExpireTimeSpan = TimeSpan.FromHours(2); // 登录状态有效期2小时
    });
builder.Services.AddHttpContextAccessor(); // 确保已添加此服务

// 配置表单选项，增加文件上传限制
builder.Services.Configure<FormOptions>(options =>
{
    // 设置最大请求大小（例如：100MB）
    options.MultipartBodyLengthLimit = 100 * 1024 * 1024; // 100MB
    options.MultipartHeadersLengthLimit = 1024 * 1024; // 1MB（请求头限制，避免恶意请求）
});

// 配置日志：输出到控制台+调试窗口（方便查看崩溃信息）
builder.Logging.ClearProviders();
builder.Logging.AddConsole(); // 控制台输出
builder.Logging.AddDebug();   // VS 调试窗口输出

//注册业务和仓库依赖
builder.Services.AddScoped<IUserListRepository, UserListRepository>();
builder.Services.AddScoped<IUserListService, UserListService>();

//注册文件上传依赖
builder.Services.AddScoped<UploadHelper>();

// 注册证书生成服务
builder.Services.AddScoped<CertificateGeneratorService>();

// 注册错误视图模型（可选）
builder.Services.AddSingleton<ErrorViewModel>();

var app = builder.Build();

// 在 Configure 方法中使用会话中间件
app.UseSession();

// 错误处理配置
if (app.Environment.IsDevelopment())
{
    // 开发环境：显示详细错误信息
    app.UseDeveloperExceptionPage();
    // 显示状态码页面（如404）
    app.UseStatusCodePages();
}
else
{
    // 生产环境：使用自定义错误页面
    app.UseExceptionHandler("/Error"); // 处理500类错误
    app.UseStatusCodePagesWithReExecute("/Error/{0}"); // 处理404等状态码错误
    app.UseHsts(); // 启用HTTP严格传输安全
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
