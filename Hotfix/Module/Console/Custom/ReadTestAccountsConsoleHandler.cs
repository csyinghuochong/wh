#if SERVER
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using OfficeOpenXml;

namespace ET
{
    [ConsoleHandler(ReadTestAccountsConsoleHandler.Command)]
    public class ReadTestAccountsConsoleHandler : IConsoleHandler
    {
        public const string Command = "readtestaccounts";

        /// <summary>
        /// 从服务端工作目录的 ../Config/提审批量测试账号.xlsx 读取账号、密码、年龄并注册测试账号。
        /// 仅限内网或版号服；先检查表头，再逐行注册并保存测试实名信息，已有账号和无效行跳过。
        /// </summary>
        public async ETTask Run(ModeContex contex, string content)
        {
            contex.Parent.RemoveComponent<ModeContex>();
            await ETTask.CompletedTask;

            if (content.Trim() != Command)
            {
                Console.WriteLine("用法：readtestaccounts（读取 Config/提审批量测试账号.xlsx 并注册测试账号）");
                return;
            }

            bool isBanHao = Game.Options.StartConfig.Replace('\\', '/').TrimEnd('/')
                .Equals("StartConfig/BanHao", StringComparison.OrdinalIgnoreCase);
            if (!ServerEnvironmentHelper.IsInnerNet() && !isBanHao)
            {
                Console.WriteLine("测试账号注册仅限内网或 StartConfig/BanHao 启动配置。");
                return;
            }

            string path = Path.GetFullPath("../Config/提审批量测试账号.xlsx");
            if (!File.Exists(path))
            {
                Console.WriteLine($"账号表不存在：{path}");
                return;
            }

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using ExcelPackage package = new ExcelPackage(stream);
            if (package.Workbook.Worksheets.Count == 0)
            {
                Console.WriteLine("账号表没有工作表。");
                return;
            }

            ExcelWorksheet sheet = package.Workbook.Worksheets[0];
            if (sheet.Dimension == null || sheet.Cells[1, 2].Text.Trim() != "账号"
                || sheet.Cells[1, 3].Text.Trim() != "密码" || sheet.Cells[1, 4].Text.Trim() != "年龄")
            {
                Console.WriteLine("账号表格式错误：首个工作表第 1 行的 B、C、D 列应依次为账号、密码、年龄。");
                return;
            }

            int count = 0;
            int skipped = 0;
            Console.WriteLine($"读取账号表：{path}");
            Console.WriteLine("账号\t密码\t年龄");
            for (int row = 2; row <= sheet.Dimension.End.Row; row++)
            {
                string account = sheet.Cells[row, 2].Text.Trim();
                string password = sheet.Cells[row, 3].Text;
                string ageText = sheet.Cells[row, 4].Text.Trim();
                if (account.Length == 0 && string.IsNullOrWhiteSpace(password) && ageText.Length == 0)
                {
                    continue;
                }

                if (account.Length == 0 || string.IsNullOrWhiteSpace(password)
                    || !int.TryParse(ageText, out int age) || age < 0)
                {
                    Console.WriteLine($"跳过第 {row} 行：账号或密码为空，或年龄不是非负整数。");
                    skipped++;
                    continue;
                }

                Console.WriteLine($"注册账号：  {account}\t{password}\t{age}");
                if (!await RegisterAccount(account, password, age))
                {
                    skipped++;
                    continue;
                }

                count++;
            }

            Console.WriteLine($"注册完成：成功 {count} 条，跳过 {skipped} 条。");
        }

        /// <summary>
        /// 按账号加注册锁，已有账号不覆盖；新账号一次性保存密码和测试实名信息。
        /// 身份证格式为 666666 + 按年龄倒推的出生日期 yyyyMMdd + 8888。
        /// </summary>
        private static async ETTask<bool> RegisterAccount(string account, string password, int age)
        {
            DateTime today = DateTime.Today;
            if (string.IsNullOrWhiteSpace(account) || string.IsNullOrWhiteSpace(password)
                || !StringHelper.IsSafeSqlString(account) || age < 0 || age >= today.Year)
            {
                Console.WriteLine($"注册失败：{account}，账号、密码或年龄无效。");
                return false;
            }

            // 账号和密码沿用普通注册的规范化方式；测试身份证的出生日期与表内年龄一致。
            account = account.Trim().ToLower();
            password = password.Trim().ToLower();
            string idCardNo = "666666" + today.AddYears(-age).ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "8888";
            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.Register, account.GetHashCode()))
            {
                DBComponent db = Game.Scene.GetComponent<DBComponent>();
                List<DBCenterAccountInfo> existing = await db.Query<DBCenterAccountInfo>(CommonConfig.CenterZoneId,
                    info => info.Account == account);
                if (existing.Count > 0)
                {
                    foreach (DBCenterAccountInfo info in existing)
                    {
                        info.Dispose();
                    }

                    Console.WriteLine($"跳过已注册账号：{account}");
                    return false;
                }

                using DBCenterAccountInfo newAccount = Game.Scene.AddChild<DBCenterAccountInfo>();
                newAccount.Account = account;
                newAccount.Password = password;
                newAccount.CreateTime = TimeHelper.ServerNow();
                newAccount.DeviceID = string.Empty;
                newAccount.PlayerInfo = new PlayerInfo
                {
                    Name = account,
                    RealNameV2 = 1,
                    IdCardNo = idCardNo,
                };
                await db.Save(CommonConfig.CenterZoneId, newAccount);
                Console.WriteLine($"注册成功：{account}\t身份证：{idCardNo}");
                return true;
            }
        }
    }
}
#endif
