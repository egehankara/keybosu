// Copyright (c) 2026 Egehan Kara. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.UserInterface;
using osu.Framework.Input;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Framework.Localisation;
using osu.Framework.Platform;
using osu.Framework.Screens;
using osu.Game.Graphics;
using osu.Game.Graphics.Containers;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterface;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays;
using osu.Game.Rulesets.Keyboard.Localisation;
using osu.Game.Rulesets.Keyboard.UI;
using osu.Game.Screens;
using osuTK;

namespace osu.Game.Rulesets.Keyboard.Configuration
{
    /// <summary>Which keys the controls in the key look editor change.</summary>
    public enum KeyLookScope
    {
        AllKeys,
        HomeRow,
        ThisKey,
    }

    /// <summary>
    /// A full screen for changing the look of the keys, laid out like osu!'s skin layout editor: the skins in a bar on top,
    /// a big live keyboard whose keys can be clicked, and the controls for what is selected on the right.
    /// Every change is saved into the chosen skin at once; changing a built-in skin makes a copy of it first.
    /// </summary>
    public partial class KeyLookEditor : OsuScreen, IKeyBindingHandler<PlatformAction>
    {
        public const float SIDEBAR_WIDTH = 360;
        private const float top_bar_height = 60;

        [Cached]
        private readonly OverlayColourProvider colourProvider = new OverlayColourProvider(OverlayColourScheme.Blue);

        private readonly KeyboardRulesetConfigManager config;
        private readonly KeySkins skins;
        private KeyLookHistory history = null!;

        // Kept so they keep following the config while the editor is open.
        private readonly Bindable<string> savedSkins;
        private readonly Bindable<string> selectedSkin;

        [Resolved]
        private Clipboard clipboard { get; set; } = null!;

        [Resolved]
        private LocalisationManager localisation { get; set; } = null!;

        public override bool HideOverlaysOnEnter => true;

        public EditableKeyboard Preview { get; private set; } = null!;

        public RenameButton Rename { get; private set; } = null!;
        public RoundedButton Delete { get; private set; } = null!;
        public RoundedButton Undo { get; private set; } = null!;
        public RoundedButton Redo { get; private set; } = null!;

        /// <summary>The key clicked last, or null for the whole keyboard.</summary>
        public KeyboardAction? SelectedKey { get; private set; }

        public KeyLookScope Scope { get; private set; }

        private FillFlowContainer controls = null!;
        private OsuTextFlowContainer message = null!;

        public KeyLookEditor(KeyboardRulesetConfigManager config)
        {
            this.config = config;
            skins = new KeySkins(config);
            savedSkins = config.GetBindable<string>(KeyboardRulesetSetting.KeySkins);
            selectedSkin = config.GetBindable<string>(KeyboardRulesetSetting.SelectedKeySkin);
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            InternalChild = new PopoverContainer
            {
                RelativeSizeAxes = Axes.Both,
                Children = new Drawable[]
                {
                    new Box
                    {
                        RelativeSizeAxes = Axes.Both,
                        Colour = colourProvider.Background6,
                    },
                    new Container
                    {
                        RelativeSizeAxes = Axes.Both,
                        Padding = new MarginPadding { Top = top_bar_height },
                        Children = new Drawable[]
                        {
                            new Container
                            {
                                RelativeSizeAxes = Axes.Both,
                                Padding = new MarginPadding { Right = SIDEBAR_WIDTH + 40, Left = 40, Vertical = 40 },
                                Child = new FillFlowContainer
                                {
                                    Anchor = Anchor.Centre,
                                    Origin = Anchor.Centre,
                                    RelativeSizeAxes = Axes.X,
                                    AutoSizeAxes = Axes.Y,
                                    Direction = FillDirection.Vertical,
                                    Spacing = new Vector2(0, 15),
                                    Children = new Drawable[]
                                    {
                                        Preview = new EditableKeyboard(config, click),
                                        message = new OsuTextFlowContainer(t => t.Font = OsuFont.Torus.With(size: 16))
                                        {
                                            RelativeSizeAxes = Axes.X,
                                            AutoSizeAxes = Axes.Y,
                                            TextAnchor = Anchor.TopCentre,
                                            Colour = colourProvider.Content2,
                                        },
                                    },
                                },
                            },
                            sidebar(),
                        },
                    },
                    // Above the rest, so the list of skins opens over it.
                    topBar(),
                },
            };
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            // Earlier versions let the Default look be changed without saving it anywhere.
            skins.KeepLook(localisation);
            history = new KeyLookHistory(KeyLookState.Of(config));

            Preview.Changed += () => Scheduler.AddOnce(save);
            savedSkins.BindValueChanged(_ => Scheduler.AddOnce(save));
            selectedSkin.BindValueChanged(_ => Scheduler.AddOnce(save));

            updateButtons();
            Select(null, KeyLookScope.AllKeys);
        }

        private Drawable topBar() => new Container
        {
            RelativeSizeAxes = Axes.X,
            Height = top_bar_height,
            Children = new Drawable[]
            {
                new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = colourProvider.Background4,
                },
                new Container
                {
                    X = 15,
                    Y = 10,
                    Size = new Vector2(230, 40),
                    Child = new KeySkinDropdown(config) { RelativeSizeAxes = Axes.X },
                },
                buttons(Anchor.CentreLeft, new Drawable[]
                {
                    button(new RoundedButton(), KeyboardStrings.DuplicateKeySkin, duplicate),
                    Rename = button(new RenameButton(() => displayName(selectedSkin.Value), rename), KeyboardStrings.RenameKeySkin, null),
                    Delete = button(new DangerousRoundedButton(), KeyboardStrings.DeleteKeySkin, delete),
                }).With(b => b.X = 260),
                buttons(Anchor.CentreRight, new Drawable[]
                {
                    Undo = button(new RoundedButton(), KeyboardStrings.UndoKeyLook, undo),
                    Redo = button(new RoundedButton(), KeyboardStrings.RedoKeyLook, redo),
                    button(new RoundedButton(), KeyboardStrings.ImportKeySkin, import, KeyboardStrings.ImportKeySkinTooltip),
                    button(new RoundedButton(), KeyboardStrings.ShareKeySkin, share, KeyboardStrings.ShareKeySkinTooltip),
                }).With(b => b.X = -15),
            },
        };

        private static Drawable buttons(Anchor anchor, Drawable[] children) => new FillFlowContainer
        {
            Anchor = anchor,
            Origin = anchor,
            AutoSizeAxes = Axes.Both,
            Direction = FillDirection.Horizontal,
            Spacing = new Vector2(6, 0),
            Children = children,
        };

        private static T button<T>(T button, LocalisableString text, Action? action, LocalisableString tooltip = default)
            where T : RoundedButton
        {
            button.Text = text;
            button.TooltipText = tooltip;
            // Together the buttons and the list just fit a 4:3 screen.
            button.Size = new Vector2(button is RenameButton ? 140 : 96, 36);

            if (action != null)
                button.Action = action;

            return button;
        }

        private Drawable sidebar() => new Container
        {
            Anchor = Anchor.TopRight,
            Origin = Anchor.TopRight,
            RelativeSizeAxes = Axes.Y,
            Width = SIDEBAR_WIDTH,
            Children = new Drawable[]
            {
                new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = colourProvider.Background5,
                },
                new OsuScrollContainer
                {
                    RelativeSizeAxes = Axes.Both,
                    Child = controls = new FillFlowContainer
                    {
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        Direction = FillDirection.Vertical,
                        Spacing = new Vector2(0, 5),
                        Padding = new MarginPadding { Horizontal = 10, Bottom = 20 },
                    },
                },
            },
        };

        #region Selecting keys

        private bool homeRowShown => config.Get<bool>(KeyboardRulesetSetting.HighlightHomeRow);

        private void click(KeyboardAction key)
        {
            if (SelectedKey == key)
            {
                Select(null, KeyLookScope.AllKeys);
                return;
            }

            // Start with what decides how this key looks now.
            bool own = KeyStyle.FromConfig(config).OwnColours?.ContainsKey(key) == true;
            Select(key, own ? KeyLookScope.ThisKey : homeRowShown && KeyboardLayout.HOME_ROW.Contains(key) ? KeyLookScope.HomeRow : KeyLookScope.AllKeys);
        }

                /// <summary>Shows the controls for a key (null: the whole keyboard).</summary>
        public void Select(KeyboardAction? key, KeyLookScope scope)
        {
            SelectedKey = key;
            Scope = scope;

            controls.Clear();

            if (key == null)
            {
                title(KeyboardStrings.CentreWholeKeyboard);
                section(KeyboardStrings.SectionColours, KeyLookControls.Colours(config));
                section(KeyboardStrings.SectionShape, KeyLookControls.Shape(config));
                section(KeyboardStrings.ScopeHomeRow, KeyLookControls.HomeRow(config));
                section(KeyboardStrings.UnusedKeyOpacity, KeyLookControls.UnusedKeys(config));
            }
            else
            {
                var definition = Preview.Layout[key.Value];
                title(definition.DisplayLabel);

                if (!definition.Playable)
                    section(KeyboardStrings.UnusedKeyOpacity, KeyLookControls.UnusedKeys(config));
                else
                {
                    controls.Add(scopeButtons(key.Value));

                    switch (scope)
                    {
                        case KeyLookScope.ThisKey:
                            section(KeyboardStrings.SectionColours, KeyLookControls.OneKey(config, key.Value));
                            break;

                        case KeyLookScope.HomeRow:
                            section(KeyboardStrings.ScopeHomeRow, KeyLookControls.HomeRow(config));
                            break;

                        default:
                            section(KeyboardStrings.SectionColours, KeyLookControls.Colours(config));
                            section(KeyboardStrings.SectionShape, KeyLookControls.Shape(config));
                            break;
                    }
                }
            }

            showSelection();
            showHint();
        }

        private void showSelection() => Preview.ShowSelection(k =>
        {
            if (SelectedKey == null)
                return false;

            if (Scope == KeyLookScope.ThisKey || !Preview.Layout[SelectedKey.Value].Playable)
                return k.Action == SelectedKey;

            bool homeRow = KeyboardLayout.HOME_ROW.Contains(k.Action);
            return Scope == KeyLookScope.HomeRow ? homeRow : k.Playable && !(homeRow && homeRowShown);
        });

        private Drawable scopeButtons(KeyboardAction key)
        {
            var scopes = new (KeyLookScope scope, LocalisableString text)[]
            {
                (KeyLookScope.AllKeys, KeyboardStrings.ScopeAllKeys),
                (KeyLookScope.HomeRow, KeyboardStrings.ScopeHomeRow),
                (KeyLookScope.ThisKey, KeyboardStrings.ScopeThisKey),
            };

            return new FillFlowContainer
            {
                RelativeSizeAxes = Axes.X,
                AutoSizeAxes = Axes.Y,
                Children = scopes.Select(s => (Drawable)new RoundedButton
                {
                    RelativeSizeAxes = Axes.X,
                    Width = 1f / scopes.Length,
                    Height = 34,
                    Text = s.text,
                    BackgroundColour = s.scope == Scope ? colourProvider.Colour3 : colourProvider.Background3,
                    Enabled = { Value = s.scope != KeyLookScope.HomeRow || KeyboardLayout.HOME_ROW.Contains(key) },
                    Action = () => Schedule(() => Select(key, s.scope)),
                }).ToArray(),
            };
        }

        private void title(LocalisableString text) => controls.Add(new OsuSpriteText
        {
            Text = text,
            Font = OsuFont.Torus.With(size: 24, weight: FontWeight.Bold),
            Margin = new MarginPadding { Left = 2, Top = 15, Bottom = 5 },
        });

        private void section(LocalisableString header, Drawable[] children)
        {
            controls.Add(new OsuSpriteText
            {
                Text = header,
                Font = OsuFont.Torus.With(size: 18, weight: FontWeight.Bold),
                Margin = new MarginPadding { Left = 2, Top = 12, Bottom = 2 },
            });
            controls.AddRange(children);
        }

        private void showHint()
        {
            message.Text = SelectedKey == null ? KeyboardStrings.SelectKeyHint
                : Preview.Layout[SelectedKey.Value].Playable ? KeyboardStrings.DeselectKeyHint
                : KeyboardStrings.UnusedKeyHint;
        }

        private void say(LocalisableString text) => message.Text = text;

        #endregion

        #region Skins

        private string displayName(string skin) => localisation.GetLocalisedString(KeySkins.DisplayName(skin));

        /// <summary>Stores what changed since the last time into the chosen skin, and as a step to undo.</summary>
        private void save()
        {
            var before = history.Current;
            var now = KeyLookState.Of(config);

            if (now == before)
                return;

            bool lookChange = now.Skins == before.Skins && now.Selected == before.Selected;

            if (lookChange && now.Look != before.Look)
            {
                string? copy = skins.KeepLook(localisation);

                if (copy != null)
                    say(KeyboardStrings.KeySkinCopied(copy));

                now = KeyLookState.Of(config);
            }

            history.Add(now, lookChange, Time.Current);

            // Other skins have other colours of their own.
            if (now.Selected != before.Selected && !lookChange)
                Select(SelectedKey, Scope);

            showSelection();
            updateButtons();
        }

        private void updateButtons()
        {
            bool own = skins.Get(selectedSkin.Value) != null && !KeySkins.IsBuiltIn(selectedSkin.Value);
            Rename.Enabled.Value = own;
            Delete.Enabled.Value = own;
            Undo.Enabled.Value = history.CanUndo;
            Redo.Enabled.Value = history.CanRedo;
        }

        private void duplicate()
        {
            save();
            skins.SaveAsNew(KeySkins.CopyName(selectedSkin.Value, localisation));
        }

        private void rename(string name)
        {
            save();
            string? renamed = skins.Rename(selectedSkin.Value, name);

            if (renamed != null)
                selectedSkin.Value = renamed;
        }

        private void delete()
        {
            save();
            string name = selectedSkin.Value;
            skins.Choose(KeySkins.DEFAULT_NAME);
            skins.Delete(name);
            save();
            say(KeyboardStrings.KeySkinDeleted(name));
        }

        private void share()
        {
            save();
            string? code = skins.Share(selectedSkin.Value, displayName(selectedSkin.Value));

            if (code == null)
                return;

            clipboard.SetText(code);
            say(KeyboardStrings.KeySkinCodeCopied);
        }

        private void import()
        {
            save();
            string? added = skins.Import(clipboard.GetText());
            save();
            say(added == null ? KeyboardStrings.KeySkinCodeInvalid : KeyboardStrings.KeySkinAdded(added));
        }

        private void undo()
        {
            save();

            if (history.CanUndo)
                restore(history.Undo());
        }

        private void redo()
        {
            save();

            if (history.CanRedo)
                restore(history.Redo());
        }

        private void restore(KeyLookState state)
        {
            state.Restore(config);
            Select(SelectedKey, Scope);
            updateButtons();
        }

        public bool OnPressed(KeyBindingPressEvent<PlatformAction> e)
        {
            switch (e.Action)
            {
                case PlatformAction.Undo:
                    undo();
                    return true;

                case PlatformAction.Redo:
                    redo();
                    return true;

                default:
                    return false;
            }
        }

        public void OnReleased(KeyBindingReleaseEvent<PlatformAction> e)
        {
        }

        public override bool OnExiting(ScreenExitEvent e)
        {
            // A change made this very frame is not saved yet.
            save();
            return base.OnExiting(e);
        }

        #endregion

        /// <summary>A button that asks for a name in a small popover, like osu!'s rename skin button.</summary>
        public partial class RenameButton : RoundedButton, IHasPopover
        {
            private readonly Func<string> startText;
            private readonly Action<string> done;

            public RenameButton(Func<string> startText, Action<string> done)
            {
                this.startText = startText;
                this.done = done;
                Action = this.ShowPopover;
            }

            public Popover GetPopover() => new NamePopover(startText(), done);
        }

        private partial class NamePopover : OsuPopover
        {
            private readonly FocusedTextBox textBox;
            private readonly Action<string> done;

            public NamePopover(string text, Action<string> done)
            {
                this.done = done;
                AutoSizeAxes = Axes.Both;
                Origin = Anchor.TopCentre;

                RoundedButton saveButton;

                Child = new FillFlowContainer
                {
                    Direction = FillDirection.Vertical,
                    AutoSizeAxes = Axes.Y,
                    Width = 250,
                    Spacing = new Vector2(10f),
                    Children = new Drawable[]
                    {
                        textBox = new FocusedTextBox
                        {
                            PlaceholderText = KeyboardStrings.KeySkinNamePlaceholder,
                            FontSize = OsuFont.DEFAULT_FONT_SIZE,
                            RelativeSizeAxes = Axes.X,
                            SelectAllOnFocus = true,
                            LengthLimit = KeySkins.MAX_NAME_LENGTH,
                            Text = text,
                        },
                        saveButton = new RoundedButton
                        {
                            Height = 40,
                            RelativeSizeAxes = Axes.X,
                            Text = KeyboardStrings.SaveKeySkin,
                        },
                    },
                };

                saveButton.Action += save;
                textBox.OnCommit += (_, _) => save();
            }

            protected override void PopIn()
            {
                textBox.TakeFocus();
                base.PopIn();
            }

            private void save()
            {
                done(textBox.Text);
                this.HidePopover();
            }
        }
    }
}
