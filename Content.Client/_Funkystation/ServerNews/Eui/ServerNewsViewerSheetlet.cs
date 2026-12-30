using Content.Client.Stylesheets;
using Content.Client.Stylesheets.Stylesheets;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using static Content.Client.Stylesheets.StylesheetHelpers;

namespace Content.Client._Funkystation.ServerNews.Eui;

[CommonSheetlet]
public sealed partial class ServerNewsViewerSheetlet : Sheetlet<NanotrasenStylesheet>
{
    public override StyleRule[] GetRules(NanotrasenStylesheet sheet, object config)
    {

        return
        [
            E<Label>().Identifier("NewsListTitle")
                .Prop(Label.StylePropertyFont, sheet.BaseFont.GetFont(18)),
            // E<ServerNewsListItem>().Pseudo(ContainerButton.StylePseudoClassHover)
            //     .Prop(ContainerButton.StylePropertyStyleBox, )
        ];
    }
}
