// YA-MS - pillola "Opzioni spostate" in alto a destra (richiesta dell'autore del 19/12/2026): all'avvio lampeggia per
// 2 minuti e ricorda che le impostazioni delle righe in alto e quelle della finestra del Calcolo dell'efficienza sono
// state riposizionate in Impostazioni; resta sempre cliccabile e apre un avviso con il pulsante per andarci.
using System;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Threading;

namespace YAMS
{
    public partial class MainWindow
    {
        Button btnMoved;
        DispatcherTimer movedBlink;
        int settingsTabIndex = -1;
        PillTabs settingsGroup;

        void AddMovedPill()
        {
            btnMoved = new Button { Content = "⚙ " + Lang.T("Opzioni spostate"), VerticalAlignment = VerticalAlignment.Center, Margin = new Avalonia.Thickness(6, 1, 0, 1) };
            btnMoved.Classes.Add("pill");
            btnMoved.Classes.Add("accent");
            ToolTip.SetTip(btnMoved, Lang.T("Dove sono finite le impostazioni che stavano in alto e nel Calcolo dell'efficienza"));
            btnMoved.Click += async (s, e) =>
            {
                StopMovedBlink();
                int r = await Dialogs.Choice(this, Lang.T("Opzioni riposizionate"),
                    Lang.T("Le impostazioni generali che vedevi nelle righe in alto (quota delle scie, lobo, antenna, rifrazione troposferica, hot spot) e le opzioni che stavano nella finestra del Calcolo dell'efficienza (stile di previsione, angolo β, scie più lunghe, giudizio classico, ping radenti, radiante sotto l'orizzonte, indice di massa) ora sono nella linguetta Impostazioni, nelle sottolinguette «Opzioni generali di calcolo» e «Opzioni per efficienza».\n\nNon sono sparite: sono state riposizionate per lasciare più spazio alle informazioni che servono davvero."),
                    Lang.T("Vai alle Impostazioni"), Lang.T("Chiudi"));
                if (r == 0) GoToSettings(1);
            };
            DockPanel.SetDock(btnMoved, Dock.Right);
            tabs.Line.Children.Insert(0, btnMoved);
            // lampeggio per 2 minuti dall'avvio
            DateTime stop = DateTime.UtcNow.AddMinutes(2);
            movedBlink = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(600) };
            movedBlink.Tick += (s, e) =>
            {
                if (DateTime.UtcNow >= stop) { StopMovedBlink(); return; }
                btnMoved.Opacity = btnMoved.Opacity > 0.7 ? 0.35 : 1.0;
            };
            movedBlink.Start();
        }

        void StopMovedBlink()
        {
            if (movedBlink != null) { movedBlink.Stop(); movedBlink = null; }
            if (btnMoved != null) btnMoved.Opacity = 1.0;
        }

        // apre la linguetta Impostazioni sulla sottolinguetta indicata (0 Generali, 1 Opzioni generali di calcolo, 2 Opzioni per efficienza)
        void GoToSettings(int sub)
        {
            if (settingsTabIndex < 0) return;
            tabs.Select(settingsTabIndex);
            if (settingsGroup != null && sub >= 0 && sub < settingsGroup.Count) settingsGroup.Select(sub);
        }
    }
}
