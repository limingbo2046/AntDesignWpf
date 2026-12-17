using System;
using System.Collections.Generic;
using System.Globalization;

namespace AntDesign.Wpf
{
    /// <summary>农历换算与节气名称，供 Calendar 的农历模式使用。</summary>
    internal static class LunarCalendarUtil
    {
        private static readonly ChineseLunisolarCalendar Calendar = new();

        private static readonly string[] LunarDays =
        {
            "初一", "初二", "初三", "初四", "初五", "初六", "初七", "初八", "初九", "初十",
            "十一", "十二", "十三", "十四", "十五", "十六", "十七", "十八", "十九", "二十",
            "廿一", "廿二", "廿三", "廿四", "廿五", "廿六", "廿七", "廿八", "廿九", "三十"
        };

        private static readonly string[] LunarMonths =
        {
            "正月", "二月", "三月", "四月", "五月", "六月", "七月", "八月", "九月", "十月", "冬月", "腊月"
        };

        private static readonly string[] Stems = { "甲", "乙", "丙", "丁", "戊", "己", "庚", "辛", "壬", "癸" };
        private static readonly string[] Branches = { "子", "丑", "寅", "卯", "辰", "巳", "午", "未", "申", "酉", "戌", "亥" };
        private static readonly string[] Zodiac = { "鼠", "牛", "虎", "兔", "龙", "蛇", "马", "羊", "猴", "鸡", "狗", "猪" };

        private static readonly string[] Terms =
        {
            "小寒", "大寒", "立春", "雨水", "惊蛰", "春分", "清明", "谷雨", "立夏", "小满", "芒种", "夏至",
            "小暑", "大暑", "立秋", "处暑", "白露", "秋分", "寒露", "霜降", "立冬", "小雪", "大雪", "冬至"
        };

        private static readonly int[] TermMinutes =
        {
            0, 21208, 42467, 63836, 85337, 107014, 128867, 150921, 173149, 195551, 218072, 240693,
            263343, 285989, 308563, 331033, 353350, 375494, 397447, 419210, 440795, 462224, 483532, 504758
        };

        private static readonly DateTime TermBase = new DateTime(1900, 1, 6, 2, 5, 0);

        public static (int Year, int Month, int Day, bool IsLeap) GetLunar(DateTime date)
        {
            var year = Calendar.GetYear(date);
            var month = Calendar.GetMonth(date);
            var leap = Calendar.GetLeapMonth(year);
            var isLeap = leap > 0 && month == leap;
            if (leap > 0 && month >= leap) month--;
            return (year, month, Calendar.GetDayOfMonth(date), isLeap);
        }

        public static string YearLabel(int year)
        {
            var stem = Stems[(year - 4) % 10];
            var branch = Branches[(year - 4) % 12];
            var animal = Zodiac[(year - 4) % 12];
            return ChineseDigits(year) + "年（" + stem + branch + animal + "年）";
        }

        public static string MonthLabel(int year, int gregorianMonth)
        {
            var lunar = GetLunar(new DateTime(year, gregorianMonth, 1));
            var name = (lunar.IsLeap ? "闰" : "") + LunarMonths[lunar.Month - 1];
            return gregorianMonth + "月（" + name + "）";
        }

        /// <summary>日历格副标题：节日 &gt; 节气 &gt; 农历日。</summary>
        public static string CellLabel(DateTime date)
        {
            var lunar = GetLunar(date);
            var festival = GetFestival(date, lunar.Month, lunar.Day);
            if (festival != null) return festival;

            var term = GetSolarTerm(date);
            if (term != null) return term;

            return LunarDays[lunar.Day - 1];
        }

        private static string? GetFestival(DateTime date, int lunarMonth, int lunarDay)
        {
            if (date.Month == 1 && date.Day == 1) return "元旦节";
            if (date.Month == 5 && date.Day == 1) return "劳动节";
            if (date.Month == 10 && date.Day == 1) return "国庆节";
            if (lunarMonth == 1 && lunarDay == 1) return "春节";
            if (lunarMonth == 1 && lunarDay == 15) return "元宵节";
            if (lunarMonth == 5 && lunarDay == 5) return "端午节";
            if (lunarMonth == 8 && lunarDay == 15) return "中秋节";
            return null;
        }

        private static string? GetSolarTerm(DateTime date)
        {
            for (var i = 0; i < Terms.Length; i++)
            {
                var termDate = TermBase.AddMilliseconds(31556925974.7 * (date.Year - 1900) + (double)TermMinutes[i] * 60000);
                if (termDate.Month == date.Month && termDate.Day == date.Day) return Terms[i];
            }
            return null;
        }

        private static string ChineseDigits(int year)
        {
            var digits = "〇一二三四五六七八九";
            var chars = new List<char>(4);
            foreach (var c in year.ToString(CultureInfo.InvariantCulture)) chars.Add(digits[c - '0']);
            return new string(chars.ToArray());
        }
    }
}
