// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using NUnit.Framework;
using osu.Game.Rulesets.Keyboard.Localisation;
using osu.Game.Rulesets.Keyboard.Online;

namespace osu.Game.Rulesets.Keyboard.Tests
{
    /// <summary>The check for new versions and the links to GitHub's issue forms.</summary>
    [TestFixture]
    public class TestSupport
    {
        [TestCase("v1.3.0", "1.2.0", true)]
        [TestCase("v1.2.0", "1.2.0", false)]
        [TestCase("v1.10.0", "1.9.0", true)]
        [TestCase("v1.1.0", "1.2.0", false)]
        [TestCase("v1.2.1", "1.2.0", true)]
        [TestCase("garbage", "1.2.0", false)]
        [TestCase("v1.3", "1.2.0", false)]
        [TestCase("v1.3.0-beta", "1.2.0", false)]
        [TestCase("", "1.2.0", false)]
        public void TestIsNewer(string tag, string installed, bool newer) => Assert.That(UpdateCheck.IsNewer(tag, installed), Is.EqualTo(newer));

        [Test]
        public void TestTheInstalledVersionIsARealOne()
        {
            Assert.That(KeyboardRuleset.VERSION, Does.Match(@"^\d+\.\d+\.\d+$"));
            // 1.0.0 is what a build without a version says, and that one is long out.
            Assert.That(KeyboardRuleset.VERSION, Is.Not.EqualTo("1.0.0"));
        }

        [Test]
        public void TestReadingGitHubsAnswer()
            => Assert.That(UpdateCheck.Read(@"{""html_url"":""https://github.com/egehankara/keybosu/releases/tag/v1.3.0"",""tag_name"":""v1.3.0"",""assets"":[]}"),
                Is.EqualTo(("v1.3.0", "https://github.com/egehankara/keybosu/releases/tag/v1.3.0")));

        [TestCase("https://evil.example/keybosu")]
        [TestCase("https://github.com/egehankara/keybosu-fake/releases/tag/v1.3.0")]
        [TestCase("http://github.com/egehankara/keybosu/releases/tag/v1.3.0")]
        public void TestAnotherPageIsReplacedByTheReleasesPage(string url)
            => Assert.That(UpdateCheck.Read($@"{{""tag_name"":""v1.3.0"",""html_url"":""{url}""}}")?.Url, Is.EqualTo(UpdateCheck.RELEASES_URL));

        [TestCase(@"{""message"":""Not Found""}")]
        [TestCase("")]
        [TestCase(null)]
        public void TestNoReleaseIsNothing(string? json) => Assert.That(UpdateCheck.Read(json), Is.Null);

        [Test]
        public void TestTheIssueFormIsFilledIn()
        {
            var url = new Uri(Feedback.NewIssueUrl(Feedback.BUG_TEMPLATE, "2026.1026.0", KeyboardLayoutType.TurkishQ));

            Assert.That(url.GetLeftPart(UriPartial.Path), Is.EqualTo(KeyboardRuleset.PROJECT_URL + "/issues/new"));
            Assert.That(url.Query, Does.StartWith("?template=bug_report.yml&environment="));
            Assert.That(Uri.UnescapeDataString(url.Query), Does.Contain($"keybosu!: {KeyboardRuleset.VERSION}\nosu!: 2026.1026.0\n").And.EndWith("Keyboard layout: TurkishQ"));
        }

        [Test]
        public void TestNewVersionNamesTheVersion() => Assert.That(KeyboardStrings.NewVersion("1.3.0").ToString(), Is.EqualTo("keybosu! v1.3.0 is out. Click to see it."));

        [Test]
        public void TestEveryLanguageHasRoomForTheVersion()
        {
            foreach (string language in KeyboardStrings.Languages)
                Assert.That(KeyboardStrings.RawTranslation(language, "NewVersion"), Does.Contain("{0}"), language);
        }
    }
}
