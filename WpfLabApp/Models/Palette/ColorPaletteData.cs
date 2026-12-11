using System.Collections.Generic;
using WpfLabApp.Services.Implementations;

namespace WpfLabApp.Models
{
    public static class ColorPaletteData
    {
        private const string DefaultThemeName = "Современная тёмная палитра (Modern Slate & Violet Accent)";
        private const string DefaultThemeDescription = "Сбалансированная высококонтрастная тёмная дизайн-система на базе палитр Slate и Material/Tailwind с 10 градуированными оттенками на каждую цветовую категорию.";

        public static string CurrentThemeName => ThemeService.Instance.CurrentTheme.Name;

        public static string ThemeDescription => ThemeService.Instance.ResolvedThemeCode switch
        {
            "Light" => "Clean Modern Light palette with high-contrast slate typography and accessible primary/accent shades.",
            "Cyberpunk" => "High-contrast Cyberpunk Neon dark palette with magenta primary and electric cyan accents.",
            _ => LocalizationService.Instance.GetString("Palette_Theme_Description", DefaultThemeDescription)
        };

        private static ColorItem CreateShade(
            string category,
            string shade,
            string hexCode,
            byte r,
            byte g,
            byte b,
            string textColorHex,
            string descriptionKey,
            string defaultDescription,
            bool isBaseColor = false)
        {
            var item = new ColorItem
            {
                Shade = shade,
                Name = isBaseColor ? $"{category} {shade} (Базовый)" : $"{category} {shade}",
                HexCode = hexCode,
                RgbCode = $"rgb({r}, {g}, {b})",
                R = r,
                G = g,
                B = b,
                TextColorHex = textColorHex,
                Category = category,
                IsBaseColor = isBaseColor,
                DescriptionKey = descriptionKey,
                Description = defaultDescription
            };
            item.RefreshLocalization();
            return item;
        }

        public static ColorGroup GetPrimaryGroup()
        {
            var group = new ColorGroup
            {
                GroupNameKey = "Palette_Group_Primary_Name",
                GroupName = "Основной цвет (Primary)",
                EnglishName = "Primary Blue",
                BaseHex = "#3B82F6",
                BaseRgb = "rgb(59, 130, 246)",
                SubtitleKey = "Palette_Group_Primary_Subtitle",
                Subtitle = "Синий Royal",
                RoleKey = "Palette_Group_Primary_Role",
                Role = "Основной цвет интерфейса: активные вкладки, главные кнопки (CTA), фокус ввода и выделения",
                AccentBorderHex = "#3B82F6",
                Shades = new List<ColorItem>
                {
                    CreateShade("Primary", "50", "#EFF6FF", 239, 246, 255, "#0F172A", "Palette_Shade_Primary_50", "Сверхсветлый фон, подсветка строк таблицы при наведении"),
                    CreateShade("Primary", "100", "#DBEAFE", 219, 234, 254, "#0F172A", "Palette_Shade_Primary_100", "Фон выделенных элементов в светлых контейнерах, мягкие бейджи"),
                    CreateShade("Primary", "200", "#BFDBFE", 191, 219, 254, "#0F172A", "Palette_Shade_Primary_200", "Вспомогательные границы и разделители активных секций"),
                    CreateShade("Primary", "300", "#93C5FD", 147, 197, 253, "#0F172A", "Palette_Shade_Primary_300", "Светлые синие иконки, индикаторы состояния hover"),
                    CreateShade("Primary", "400", "#60A5FA", 96, 165, 250, "#0F172A", "Palette_Shade_Primary_400", "Рамка фокуса ввода в тёмной теме, вторичные кнопки"),
                    CreateShade("Primary", "500", "#3B82F6", 59, 130, 246, "#FFFFFF", "Palette_Shade_Primary_500", "Ключевой брендовый цвет приложения (активные кнопки, выделение)", isBaseColor: true),
                    CreateShade("Primary", "600", "#2563EB", 37, 99, 235, "#FFFFFF", "Palette_Shade_Primary_600", "Состояние наведения (hover) для основных кнопок и вкладок"),
                    CreateShade("Primary", "700", "#1D4ED8", 29, 78, 216, "#FFFFFF", "Palette_Shade_Primary_700", "Состояние нажатия (pressed / active) основных элементов"),
                    CreateShade("Primary", "800", "#1E40AF", 30, 64, 175, "#FFFFFF", "Palette_Shade_Primary_800", "Глубокие подложки контейнеров и карточек в тёмном режиме"),
                    CreateShade("Primary", "900", "#1E3A8A", 30, 58, 138, "#FFFFFF", "Palette_Shade_Primary_900", "Тёмно-синий фон панелей навигации и акцентных блоков")
                }
            };
            group.RefreshLocalization();
            return group;
        }

        public static ColorGroup GetAccentGroup()
        {
            var group = new ColorGroup
            {
                GroupNameKey = "Palette_Group_Accent_Name",
                GroupName = "Акцентный цвет (Accent)",
                EnglishName = "Accent Violet",
                BaseHex = "#8B5CF6",
                BaseRgb = "rgb(139, 92, 246)",
                SubtitleKey = "Palette_Group_Accent_Subtitle",
                Subtitle = "Фиолетовый Indigo/Violet",
                RoleKey = "Palette_Group_Accent_Role",
                Role = "Акцентный цвет: второстепенные интерактивные элементы, бейджи, теги и декоративные градиенты",
                AccentBorderHex = "#8B5CF6",
                Shades = new List<ColorItem>
                {
                    CreateShade("Accent", "50", "#F5F3FF", 245, 243, 255, "#0F172A", "Palette_Shade_Accent_50", "Сверхсветлое фиолетовое свечение, фон подсказок"),
                    CreateShade("Accent", "100", "#EDE9FE", 237, 233, 254, "#0F172A", "Palette_Shade_Accent_100", "Подложка информационных тегов и чипов фиолетовой группы"),
                    CreateShade("Accent", "200", "#DDD6FE", 221, 214, 254, "#0F172A", "Palette_Shade_Accent_200", "Границы и разделители акцентных карточек"),
                    CreateShade("Accent", "300", "#C4B5FD", 196, 181, 253, "#0F172A", "Palette_Shade_Accent_300", "Вспомогательный акцентный текст, иконки в тёмной теме"),
                    CreateShade("Accent", "400", "#A78BFA", 167, 139, 250, "#0F172A", "Palette_Shade_Accent_400", "Иконки и переключатели в тёмной теме, лёгкие акценты"),
                    CreateShade("Accent", "500", "#8B5CF6", 139, 92, 246, "#FFFFFF", "Palette_Shade_Accent_500", "Ключевой акцентный цвет (второстепенные кнопки, чипы)", isBaseColor: true),
                    CreateShade("Accent", "600", "#7C3AED", 124, 58, 237, "#FFFFFF", "Palette_Shade_Accent_600", "Состояние наведения (hover) для акцентных кнопок"),
                    CreateShade("Accent", "700", "#6D28D9", 109, 40, 217, "#FFFFFF", "Palette_Shade_Accent_700", "Состояние нажатия (pressed) акцентных элементов"),
                    CreateShade("Accent", "800", "#5B21B6", 91, 33, 182, "#FFFFFF", "Palette_Shade_Accent_800", "Тёмный акцентный фон баннеров и карточек"),
                    CreateShade("Accent", "900", "#4C1D95", 76, 29, 149, "#FFFFFF", "Palette_Shade_Accent_900", "Глубокая фиолетовая подложка с максимальным контрастом")
                }
            };
            group.RefreshLocalization();
            return group;
        }

        public static ColorGroup GetSuccessGroup()
        {
            var group = new ColorGroup
            {
                GroupNameKey = "Palette_Group_Success_Name",
                GroupName = "Успех (Success)",
                EnglishName = "Indicator Success",
                BaseHex = "#10B981",
                BaseRgb = "rgb(16, 185, 129)",
                SubtitleKey = "Palette_Group_Success_Subtitle",
                Subtitle = "Изумрудный Green",
                RoleKey = "Palette_Group_Success_Role",
                Role = "Индикатор успешных действий: подтверждение операций, валидный ввод, успешный статус",
                AccentBorderHex = "#10B981",
                Shades = new List<ColorItem>
                {
                    CreateShade("Success", "50", "#ECFDF5", 236, 253, 245, "#0F172A", "Palette_Shade_Success_50", "Фон оповещений об успешном завершении операции"),
                    CreateShade("Success", "100", "#D1FAE5", 209, 250, 229, "#0F172A", "Palette_Shade_Success_100", "Подложка бейджей «Готово / Успешно» в интерфейсе"),
                    CreateShade("Success", "200", "#A7F3D0", 167, 243, 208, "#0F172A", "Palette_Shade_Success_200", "Граница карточек успешного завершения"),
                    CreateShade("Success", "300", "#6EE7B7", 110, 231, 183, "#0F172A", "Palette_Shade_Success_300", "Индикатор заполнения полосы прогресса (светлая фаза)"),
                    CreateShade("Success", "400", "#34D399", 52, 211, 153, "#0F172A", "Palette_Shade_Success_400", "Иконки валидности и успеха на тёмном фоне"),
                    CreateShade("Success", "500", "#10B981", 16, 185, 129, "#FFFFFF", "Palette_Shade_Success_500", "Ключевой индикатор успеха и валидности в приложении", isBaseColor: true),
                    CreateShade("Success", "600", "#059669", 5, 150, 105, "#FFFFFF", "Palette_Shade_Success_600", "Наведение (hover) на кнопки подтверждения и согласия"),
                    CreateShade("Success", "700", "#047857", 4, 120, 87, "#FFFFFF", "Palette_Shade_Success_700", "Нажатие (pressed) на кнопки подтверждения"),
                    CreateShade("Success", "800", "#065F46", 6, 95, 70, "#FFFFFF", "Palette_Shade_Success_800", "Тёмный фон плашек успешного выполнения"),
                    CreateShade("Success", "900", "#064E3B", 6, 78, 59, "#FFFFFF", "Palette_Shade_Success_900", "Глубокая изумрудная рамка для карточек статуса")
                }
            };
            group.RefreshLocalization();
            return group;
        }

        public static ColorGroup GetErrorGroup()
        {
            var group = new ColorGroup
            {
                GroupNameKey = "Palette_Group_Error_Name",
                GroupName = "Ошибка (Error)",
                EnglishName = "Indicator Error",
                BaseHex = "#EF4444",
                BaseRgb = "rgb(239, 68, 68)",
                SubtitleKey = "Palette_Group_Error_Subtitle",
                Subtitle = "Красный Rose",
                RoleKey = "Palette_Group_Error_Role",
                Role = "Индикатор ошибок: некорректный ввод данных, сбои, деструктивные действия (удаление/отмена)",
                AccentBorderHex = "#EF4444",
                Shades = new List<ColorItem>
                {
                    CreateShade("Error", "50", "#FEF2F2", 254, 242, 242, "#0F172A", "Palette_Shade_Error_50", "Фон критических алертов и сообщений об ошибках"),
                    CreateShade("Error", "100", "#FEE2E2", 254, 226, 226, "#0F172A", "Palette_Shade_Error_100", "Подложка бейджей ошибок валидации формы"),
                    CreateShade("Error", "200", "#FECACA", 254, 202, 202, "#0F172A", "Palette_Shade_Error_200", "Рамка некорректно заполненных текстовых полей"),
                    CreateShade("Error", "300", "#FCA5A5", 252, 165, 165, "#0F172A", "Palette_Shade_Error_300", "Текст ошибок в светлой теме, вторичные иконки"),
                    CreateShade("Error", "400", "#F87171", 248, 113, 113, "#0F172A", "Palette_Shade_Error_400", "Текст ошибок валидации на тёмном фоне интерфейса"),
                    CreateShade("Error", "500", "#EF4444", 239, 68, 68, "#FFFFFF", "Palette_Shade_Error_500", "Ключевой индикатор ошибок и опасных действий (кнопка «Удалить»)", isBaseColor: true),
                    CreateShade("Error", "600", "#DC2626", 220, 38, 38, "#FFFFFF", "Palette_Shade_Error_600", "Наведение (hover) на деструктивные кнопки"),
                    CreateShade("Error", "700", "#B91C1C", 185, 28, 28, "#FFFFFF", "Palette_Shade_Error_700", "Нажатие (pressed) деструктивных кнопок"),
                    CreateShade("Error", "800", "#991B1B", 153, 27, 27, "#FFFFFF", "Palette_Shade_Error_800", "Тёмный фон диалогов подтверждения удаления"),
                    CreateShade("Error", "900", "#7F1D1D", 127, 29, 29, "#FFFFFF", "Palette_Shade_Error_900", "Глубокая красная подложка аварийных предупреждений")
                }
            };
            group.RefreshLocalization();
            return group;
        }

        public static ColorGroup GetInfoGroup()
        {
            var group = new ColorGroup
            {
                GroupNameKey = "Palette_Group_Info_Name",
                GroupName = "Информация (Info)",
                EnglishName = "Indicator Info",
                BaseHex = "#06B6D4",
                BaseRgb = "rgb(6, 182, 212)",
                SubtitleKey = "Palette_Group_Info_Subtitle",
                Subtitle = "Голубой Cyan",
                RoleKey = "Palette_Group_Info_Role",
                Role = "Информационный индикатор: подсказки, справочная информация, системные уведомления",
                AccentBorderHex = "#06B6D4",
                Shades = new List<ColorItem>
                {
                    CreateShade("Info", "50", "#ECFEFF", 236, 254, 255, "#0F172A", "Palette_Shade_Info_50", "Фон справочных баннеров и обучающих карточек"),
                    CreateShade("Info", "100", "#CFFAFE", 207, 250, 254, "#0F172A", "Palette_Shade_Info_100", "Подложка информационных бейджей и тегов версии"),
                    CreateShade("Info", "200", "#A5F3FC", 165, 243, 252, "#0F172A", "Palette_Shade_Info_200", "Граница информационных диалоговых панелей"),
                    CreateShade("Info", "300", "#67E8F9", 103, 232, 249, "#0F172A", "Palette_Shade_Info_300", "Светлые бирюзовые иконки справки и помощи"),
                    CreateShade("Info", "400", "#22D3EE", 34, 211, 238, "#0F172A", "Palette_Shade_Info_400", "Информационный текст ссылок и сносок в тёмной теме"),
                    CreateShade("Info", "500", "#06B6D4", 6, 182, 212, "#FFFFFF", "Palette_Shade_Info_500", "Ключевой информационный цвет в системе уведомлений", isBaseColor: true),
                    CreateShade("Info", "600", "#0891B2", 8, 145, 178, "#FFFFFF", "Palette_Shade_Info_600", "Наведение (hover) на информационные кнопки и ссылки"),
                    CreateShade("Info", "700", "#0E7490", 14, 116, 144, "#FFFFFF", "Palette_Shade_Info_700", "Нажатие (pressed) на информационные элементы"),
                    CreateShade("Info", "800", "#155E75", 21, 94, 117, "#FFFFFF", "Palette_Shade_Info_800", "Тёмный фон тултипов и всплывающих подсказок"),
                    CreateShade("Info", "900", "#164E63", 22, 78, 99, "#FFFFFF", "Palette_Shade_Info_900", "Глубокая бирюзовая подложка статусных панелей")
                }
            };
            group.RefreshLocalization();
            return group;
        }

        public static List<ColorGroup> GetAllGroups() => new List<ColorGroup>
        {
            GetPrimaryGroup(),
            GetAccentGroup(),
            GetSuccessGroup(),
            GetErrorGroup(),
            GetInfoGroup()
        };
    }
}
