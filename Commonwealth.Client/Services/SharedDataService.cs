using Microsoft.AspNetCore.Components;
using Commonwealth.Shared.EndpointDTOs;
using Commonwealth.Client.Layout;
using Commonwealth.Shared.Common;

namespace Commonwealth.Client.Services;

public class SharedDataService
{
    public PlayerProfile? PlayerProfile { get; private set; }
    public string? Token { get; private set; }
    public NationIdentity? NationIdentity {get; private set;}

    public SharedDataService()
    {
        PlayerProfile = null;
        Token=null;
        NationIdentity = null;
    }


    private MainLayout? _mainLayout;


    public void SetPlayerProfile(PlayerProfile? profile)
    {
        PlayerProfile = profile;
    }
    public void SetToken(string? token)
    {
        Token = token;
    }
    public void SetMainLayout(MainLayout layout)
    {
        _mainLayout = layout;
    }
    public void SetNationIdentity(NationIdentity? identity)
    {
        NationIdentity = identity;
    }

 //   public NavigationManager? NavMgr { get; set; }

    public void ShowReport(Report? report)
    {
        _mainLayout?.ReportPopupRef.Show(report);
    }
}

