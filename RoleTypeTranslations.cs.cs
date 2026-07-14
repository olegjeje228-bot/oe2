using PlayerRoles;
using System.Collections.Generic;

namespace EventPlugin
{
    public static class RoleTypeTranslations
    {
        public static readonly Dictionary<RoleTypeId, string> Russian = new Dictionary<RoleTypeId, string>
        {
            // ── SCP ──────────────────────────────────────────────
            { RoleTypeId.Scp049,        "<color=#ff0000>SCP-049 «Чума»</color>"           },
            { RoleTypeId.Scp0492,       "<color=#ff2d2d>SCP-049-2 «Зомби»</color>"        },
            { RoleTypeId.Scp079,        "<color=#ff0000>SCP-079 «Компьютер»</color>"      },
            { RoleTypeId.Scp096,        "<color=#ff0000>SCP-096 «Скромник»</color>"       },
            { RoleTypeId.Scp106,        "<color=#ff0000>SCP-106 «Старик»</color>"         },
            { RoleTypeId.Scp173,        "<color=#ff0000>SCP-173 «Статуя»</color>"         },
            { RoleTypeId.Scp939,        "<color=#ff0000>SCP-939 «Собака»</color>"         },
            { RoleTypeId.Scp3114,       "<color=#ff2d2d>SCP-3114 «Скелет»</color>"        },

            // ── MTF / охрана ─────────────────────────────────────
            { RoleTypeId.NtfPrivate,         "<color=#68afff>МОГ — Рядовой</color>"        },
            { RoleTypeId.NtfSergeant,        "<color=#0161cf>МОГ — Сержант</color>"        },
            { RoleTypeId.NtfCaptain,         "<color=#0025f8>МОГ — Капитан</color>"        },
            { RoleTypeId.NtfSpecialist,      "<color=#0077ff>МОГ — Специалист</color>"     },
            { RoleTypeId.FacilityGuard,      "<color=#8799ae>Охранник</color>"             },

            // ── Chaos ────────────────────────────────────────────
            { RoleTypeId.ChaosConscript,     "<color=#2cff00>Хаос — Новобранец</color>"    },
            { RoleTypeId.ChaosRifleman,      "<color=#1ba100>Хаос — Стрелок</color>"       },
            { RoleTypeId.ChaosMarauder,      "<color=#3e8631>Хаос — Мародёр</color>"       },
            { RoleTypeId.ChaosRepressor,     "<color=#00ff62>Хаос — Усмиритель</color>"    },

            // ── Учёные / D-класс ─────────────────────────────────
            { RoleTypeId.Scientist,          "<color=#dffc7e>Учёный</color>"               },
            { RoleTypeId.ClassD,             "<color=#ff8c00>D-класс</color>"              },

            // ── Прочие ───────────────────────────────────────────
            { RoleTypeId.Spectator,          "<color=#f1f7ff>Наблюдатель</color>"          },
            { RoleTypeId.Overwatch,          "<color=#6cedf6>Наблюдение (ОВ)</color>"      },
            { RoleTypeId.Filmmaker,          "<color=#0b031b>Режиссёр</color>"             },
            { RoleTypeId.Tutorial,           "<color=#d503ff>Туториал</color>"             },
            { RoleTypeId.None,               "<color=#072763>Нет роли</color>"             },
        };

        /// <summary>Возвращает русское название или оригинальный ToString(), если перевод не найден.</summary>
        public static string ToRussian(this RoleTypeId role)
            => Russian.TryGetValue(role, out string name) ? name : role.ToString();
    }
}