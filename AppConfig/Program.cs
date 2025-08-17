// Program.cs
using System;
using Microsoft.Extensions.Configuration;
using System.IO; // تأكدي من وجود هذا السطر لاستخدام Directory.GetCurrentDirectory()

// بناء Configuration
var builder = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

IConfigurationRoot configuration = builder.Build();

// قراءة الإعدادات من appsettings.json
string appSettingsConnectionString = configuration["AppSettings:ConnectionString"];
string logLevel = configuration["AppSettings:LogLevel"];
string koko = configuration["AppSettings:koko"];

// قراءة سلسلة الاتصال من قسم ConnectionStrings
string myDbConnection = configuration.GetConnectionString("MyDbConnection");

// طباعة النتائج
Console.WriteLine($"\nAppSettings Connection String: {appSettingsConnectionString}");
Console.WriteLine($"\nLog Level: {logLevel}");
Console.WriteLine($"\nKoko: {koko}");
Console.WriteLine($"\nConnectionStrings MyDbConnection: {myDbConnection}");

Console.ReadKey();