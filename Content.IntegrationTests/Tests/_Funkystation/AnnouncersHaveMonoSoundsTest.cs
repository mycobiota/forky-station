using Content.IntegrationTests.Fixtures;
using Content.IntegrationTests.Fixtures.Attributes;
using Content.IntegrationTests.Utility;
using Content.Shared._MACRO.Announcements;
using Robust.Client.ResourceManagement;
using Robust.Client.Audio;
using Robust.Shared.Audio;
using Robust.Shared.IoC;

namespace Content.IntegrationTests.Tests._Funkystation;

[TestFixture]
public sealed partial class AnnouncersHaveMonoSoundsTest : GameTest
{
    private static string[] _announcerKinds = GameDataScrounger.PrototypesOfKind<AnnouncerPrototype>();

    private AudioSystem _audioSys = null!;
    private IResourceCache _resCache = null!;

    [Test, TestOf(typeof(AnnouncerPrototype))]
    [TestCaseSource(nameof(_announcerKinds))]
    [RunOnSide(Side.Client)]
    public async Task AnnouncerHasMonoSounds(string protoKey)
    {
        _audioSys = CEntMan.System<AudioSystem>();
        _resCache = IoCManager.Resolve<IResourceCache>();

        var announcerProto = CProtoMan.Index<AnnouncerPrototype>(protoKey);

        using (Assert.EnterMultipleScope())
        {
            foreach (var (key, monoSoundSpecifier) in announcerProto.Sounds)
            {
                Assert.That(monoSoundSpecifier.MonoSound, Is.Not.Null,
                    $"The announcer {announcerProto.ID} has a sound which lacks a mono variant. Sound: {key.Id}");

                switch (monoSoundSpecifier.MonoSound)
                {
                    // in this case, only one sound is specified
                    case SoundPathSpecifier pathSpecifier:
                    {
                        var filename = _audioSys.GetAudioPath(_audioSys.ResolveSound(pathSpecifier));
                        var audio = _resCache.GetResource<AudioResource>(filename);

                        Assert.That(audio.AudioStream.ChannelCount, Is.EqualTo(1),
                            $"The announcer {announcerProto.ID} has a mono announcement sound which isn't actually mono. Sound: {key.Id}, Path: {filename}");
                        break;
                    }
                    // in this case, a sound collection is specified, so we need to check all of them
                    case SoundCollectionSpecifier collectionSpecifier:
                    {
                        var soundCollection =
                            CProtoMan.Index<SoundCollectionPrototype>(collectionSpecifier.Collection!);
                        foreach (var respath in soundCollection.PickFiles)
                        {
                            var audio = _resCache.GetResource<AudioResource>(respath);
                            Assert.That(audio.AudioStream.ChannelCount, Is.EqualTo(1),
                                $"The announcer {announcerProto.ID} has a mono announcement sound which isn't actually mono in the SoundCollection {collectionSpecifier.Collection}. Sound: {key.Id}, Path: {respath.CanonPath}");
                        }

                        break;
                    }
                }

            }
        }
    }
}
