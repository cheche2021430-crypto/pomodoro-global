using System.Collections.Generic;

namespace PomodoroGlobal
{
    /// <summary>Active UI script: simplified or traditional Chinese.</summary>
    public enum UiLang
    {
        Hans,
        Hant
    }

    /// <summary>
    /// Every visible string in both scripts, looked up by key. The pair order is
    /// always simplified first, so a new key cannot silently exist in one script.
    /// </summary>
    public static class Loc
    {
        private static UiLang current = UiLang.Hans;

        private static readonly Dictionary<string, string[]> Table =
            new Dictionary<string, string[]>
            {
                { "app.title", new[] { "番茄钟", "番茄鐘" } },
                { "app.subtitle", new[] { "全局提醒", "全域提醒" } },

                { "tab.focus", new[] { "专注", "專注" } },
                { "tab.break", new[] { "休息", "休息" } },

                { "phase.ready", new[] { "准备开始", "準備開始" } },
                { "phase.running", new[] { "进行中", "進行中" } },
                { "phase.paused", new[] { "已暂停", "已暫停" } },

                { "btn.startFocus", new[] { "开始专注", "開始專注" } },
                { "btn.startBreak", new[] { "开始休息", "開始休息" } },
                { "btn.pause", new[] { "暂停", "暫停" } },
                { "btn.resume", new[] { "继续", "繼續" } },
                { "btn.reset", new[] { "重置", "重置" } },

                { "label.focusLength", new[] { "专注时长", "專注時長" } },
                { "label.breakLength", new[] { "休息时长", "休息時長" } },
                { "label.sound", new[] { "提示音", "提示音" } },
                { "unit.minutes", new[] { "分钟", "分鐘" } },

                { "hint.main", new[] { "时间到会在所有窗口上方弹窗提醒；关闭窗口后仍在系统托盘运行。", "時間到會在所有視窗上方彈窗提醒；關閉視窗後仍在系統匣執行。" } },
                { "hint.locked", new[] { "倒计时进行中，暂停后才能切换专注或休息。", "倒數進行中，暫停後才能切換專注或休息。" } },

                { "tip.pinOn", new[] { "取消总在最前", "取消總在最前" } },
                { "tip.pinOff", new[] { "总在最前", "總在最前" } },
                { "tip.hide", new[] { "隐藏到系统托盘（计时继续）", "隱藏到系統匣（計時繼續）" } },
                { "tip.reset", new[] { "重置当前阶段", "重置目前階段" } },
                { "tip.switchLocked", new[] { "倒计时进行中，暂停后可切换", "倒數進行中，暫停後可切換" } },
                { "tip.toHant", new[] { "切换到繁体中文", "切換到繁體中文" } },
                { "tip.toHans", new[] { "切换到简体中文", "切換到簡體中文" } },

                { "tray.show", new[] { "显示番茄钟", "顯示番茄鐘" } },
                { "tray.start", new[] { "开始", "開始" } },
                { "tray.pause", new[] { "暂停", "暫停" } },
                { "tray.resume", new[] { "继续", "繼續" } },
                { "tray.reset", new[] { "重置", "重置" } },
                { "tray.startup", new[] { "开机启动", "開機啟動" } },
                { "tray.exit", new[] { "退出", "結束" } },
                { "tray.balloonTitle", new[] { "番茄钟仍在运行", "番茄鐘仍在執行" } },
                { "tray.balloonBody", new[] { "时间到会在所有窗口上方弹窗提醒。", "時間到會在所有視窗上方彈窗提醒。" } },

                { "popup.focusTitle", new[] { "专注完成", "專注完成" } },
                { "popup.breakTitle", new[] { "休息结束", "休息結束" } },
                { "popup.focusBody", new[] { "完成了 {0} 分钟专注，休息一下吧。", "完成了 {0} 分鐘專注，休息一下吧。" } },
                { "popup.breakBody", new[] { "休息了 {0} 分钟，准备开始下一轮专注。", "休息了 {0} 分鐘，準備開始下一輪專注。" } },
                { "popup.hint", new[] { "全局提醒 · 显示在所有窗口上方", "全域提醒 · 顯示在所有視窗上方" } },
                { "popup.later", new[] { "稍后", "稍後" } },

                { "lang.hans", new[] { "简", "簡" } },
                { "lang.hant", new[] { "繁", "繁" } },
            };

        public static UiLang Current
        {
            get { return current; }
        }

        public static void Set(UiLang lang)
        {
            current = lang;
        }

        public static UiLang Toggle()
        {
            current = current == UiLang.Hans ? UiLang.Hant : UiLang.Hans;
            return current;
        }

        public static string T(string key)
        {
            string[] pair;
            if (Table.TryGetValue(key, out pair))
            {
                return current == UiLang.Hant ? pair[1] : pair[0];
            }
            return key;
        }

        public static string F(string key, object argument)
        {
            return string.Format(T(key), argument);
        }
    }
}
