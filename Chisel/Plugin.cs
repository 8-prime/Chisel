using Chisel.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Chisel;

public class ChiselPlugin : BasePlugin<ChiselConfiguration>, IHasWebPages
{
    public ChiselPlugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer) : base(applicationPaths,
        xmlSerializer)
    {
    }

    public override string Name => "Chisel";
    public override Guid Id => Guid.Parse("e71c1f49-c5aa-411e-ab45-73a7fc91e71e");

    public IEnumerable<PluginPageInfo> GetPages()
    {
        throw new NotImplementedException();
    }
}