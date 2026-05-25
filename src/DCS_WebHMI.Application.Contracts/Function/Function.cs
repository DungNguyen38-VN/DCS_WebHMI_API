using DCS_WebHMI.Application.Contracts.Shared.Dtos;
using System;

namespace DCS_WebHMI.Application.Contracts.Shared.Function
{
    // 🔥 这里必须是 public static class —— 修复权限问题
    public static class CommonFunction
    {
        /// <summary>
        /// 根据前端请求类型，自动计算时间范围（左闭右开 [start, end)）
        /// 规则：
        /// day   → 当天00:00 → 次日00:00
        /// week  → 周一00:00 → 下周一00:00
        /// month → 本月1号00:00 → 下月1号00:00
        /// shift → 0-8 / 8-16 / 16-24 班次时间
        /// custom→ 自定义开始00:00 → 自定义结束次日00:00
        /// </summary>
        public static (DateTime start, DateTime end) ResolveRange(DashboardRequestDtos dashboardRequestDtos)
        {
            if (dashboardRequestDtos == null)
                throw new ArgumentNullException(nameof(dashboardRequestDtos));

            // 基础日期：优先使用选中日期，否则当前时间
            DateTime baseDate = dashboardRequestDtos.selectedDate ?? DateTime.Now;

            // 日期基准（0点）
            DateTime today = baseDate.Date;

            return dashboardRequestDtos.periodType?.ToLower() switch
            {
                "day" => (today, today.AddDays(1)),
                "week" => GetWeekRange(today),
                "month" => GetMonthRange(today),
                "shift" => GetShiftRange(baseDate),
                "custom" => GetCustomRange(dashboardRequestDtos, today),
                _ => GetMonthRange(today)
            };
        }

        /// <summary>
        /// 周范围：周一 → 下周一
        /// </summary>
        private static (DateTime start, DateTime end) GetWeekRange(DateTime date)
        {
            int delta = date.DayOfWeek == DayOfWeek.Sunday ? 6 : (int)date.DayOfWeek - 1;
            DateTime monday = date.AddDays(-delta).Date;
            return (monday, monday.AddDays(7));
        }

        /// <summary>
        /// 月范围：1号 → 下月1号
        /// </summary>
        private static (DateTime start, DateTime end) GetMonthRange(DateTime date)
        {
            DateTime firstDay = new DateTime(date.Year, date.Month, 1);
            return (firstDay, firstDay.AddMonths(1));
        }

        /// <summary>
        /// 三班制时间
        /// 00:00-08:00 | 08:00-16:00 | 16:00-24:00
        /// </summary>
        private static (DateTime start, DateTime end) GetShiftRange(DateTime date)
        {
            TimeSpan time = date.TimeOfDay;

            if (time >= TimeSpan.Zero && time < new TimeSpan(8, 0, 0))
                return (date.Date, date.Date.AddHours(8));

            if (time < new TimeSpan(16, 0, 0))
                return (date.Date.AddHours(8), date.Date.AddHours(16));

            return (date.Date.AddHours(16), date.Date.AddDays(1));
        }

        /// <summary>
        /// 自定义时间范围
        /// </summary>
        private static (DateTime start, DateTime end) GetCustomRange(DashboardRequestDtos dto, DateTime defaultDate)
        {
            if (dto.customStart.HasValue && dto.customEnd.HasValue)
            {
                DateTime start = dto.customStart.Value.Date;
                DateTime end = dto.customEnd.Value.Date.AddDays(1);
                return (start, end);
            }

            return (defaultDate, defaultDate.AddDays(1));
        }
    }
}