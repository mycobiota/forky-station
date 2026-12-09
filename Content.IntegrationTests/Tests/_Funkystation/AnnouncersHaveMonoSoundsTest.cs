using Content.IntegrationTests.Fixtures;
using Content.IntegrationTests.Fixtures.Attributes;
using Content.IntegrationTests.Utility;
using Content.Shared._MACRO.Announcements;
using Robust.Client.ResourceManagement;
using Robust.Server.Audio;
using Robust.Shared.Audio.Systems;
using Robust.Shared.IoC;
using Robust.Shared.Utility;
using Serilog;

namespace Content.IntegrationTests.Tests._Funkystation;

[TestFixture]
public sealed partial class AnnouncersHaveMonoSoundsTest : GameTest
{
    private static string[] _announcerKinds = GameDataScrounger.PrototypesOfKind<AnnouncerPrototype>();

    [Dependency] private IResourceCache _resCache = null!;
    [Dependency] private AudioSystem _audioSys = null!;

    [Test, TestOf(typeof(AnnouncerPrototype))]
    [TestCaseSource(nameof(_announcerKinds))]
    [RunOnSide(Side.Server)]
    public async Task AnnouncerHasMonoSounds(string protoKey)
    {
        var announcerProto = SProtoMan.Index<AnnouncerPrototype>(protoKey);

        foreach (var monoSoundSpecifier in announcerProto.Sounds.Values)
        {
            var filename = _audioSys.GetAudioPath(_audioSys.ResolveSound(monoSoundSpecifier.MonoSound));
            var audio = _resCache.GetResource<AudioResource>(new ResPath(filename));

            Assert.That(audio.AudioStream.ChannelCount, Is.LessThan(2));
        }
    }
}
