using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;

namespace IstanbulUlasim.App.Ortak
{
    /// <summary>Uygulamada görünen DevExpress metinlerinin Türkçeleri; ayrıca dil paketi kurmak gerekmez.</summary>
    internal static class TurkceMetinler
    {
        public static void Uygula()
        {
            GridLocalizer.Active = new TabloMetinleri();
            Localizer.Active = new KontrolMetinleri();
        }

        private sealed class TabloMetinleri : GridLocalizer
        {
            public override string GetLocalizedString(GridStringId id)
            {
                switch (id)
                {
                    case GridStringId.FindControlFindButton: return "Ara";
                    case GridStringId.FindControlClearButton: return "Temizle";
                    case GridStringId.FindNullPrompt: return "Aranacak metin";
                    default: return base.GetLocalizedString(id);
                }
            }
        }

        private sealed class KontrolMetinleri : Localizer
        {
            public override string GetLocalizedString(StringId id)
            {
                switch (id)
                {
                    case StringId.XtraMessageBoxOkButtonText: return "Tamam";
                    case StringId.XtraMessageBoxCancelButtonText: return "Vazgeç";
                    case StringId.XtraMessageBoxYesButtonText: return "Evet";
                    case StringId.XtraMessageBoxNoButtonText: return "Hayır";
                    case StringId.TextEditMenuUndo: return "Geri al";
                    case StringId.TextEditMenuCut: return "Kes";
                    case StringId.TextEditMenuCopy: return "Kopyala";
                    case StringId.TextEditMenuPaste: return "Yapıştır";
                    case StringId.TextEditMenuDelete: return "Sil";
                    case StringId.TextEditMenuSelectAll: return "Tümünü seç";
                    default: return base.GetLocalizedString(id);
                }
            }
        }
    }
}
