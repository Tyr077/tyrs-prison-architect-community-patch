using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PAPatcher
{
    public class MainForm : Form
    {
        readonly TextBox txtPath = new TextBox { ReadOnly = true, TabStop = false, Anchor = AnchorStyles.Left | AnchorStyles.Right };
        readonly Button btnBrowse = new Button { Text = "Browse…", AutoSize = true };
        readonly Label lblStatus = new Label { AutoSize = true, Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 11f, FontStyle.Bold) };
        readonly Label lblDetail = new Label { AutoSize = true, MaximumSize = new Size(580, 0) };
        readonly TreeView tree = new TreeView { CheckBoxes = true, Dock = DockStyle.Fill, HideSelection = false, ShowRootLines = true, ShowPlusMinus = true, ItemHeight = 20 };
        readonly Label lblFixInfo = new Label { AutoSize = true, MaximumSize = new Size(580, 0), ForeColor = SystemColors.GrayText };
        readonly Label lblPlan = new Label { AutoSize = true, MaximumSize = new Size(580, 0) };
        readonly Button btnApply = new Button { Text = "Apply selection", AutoSize = true, Padding = new Padding(8, 2, 8, 2) };
        readonly Button btnRevert = new Button { Text = "Revert to original", AutoSize = true, Padding = new Padding(8, 2, 8, 2) };
        readonly Button btnRefresh = new Button { Text = "Re-check", AutoSize = true };
        readonly Button btnCopyHash = new Button { Text = "Copy file hash", AutoSize = true };

        List<PatchDoc> all = new List<PatchDoc>();      // every embedded patch, including hidden bases
        List<PatchDoc> fixes = new List<PatchDoc>();    // what the tree shows
        Settings settings = new Settings();
        readonly Dictionary<string, TreeNode> nodeOf = new Dictionary<string, TreeNode>();
        readonly HashSet<string> chosen = new HashSet<string>();   // patch ids ticked right now
        bool loadingTree;                                          // guards the check-propagation handler
        string exePath;
        byte[] fileBytes;
        string fileHash = "";

        public MainForm()
        {
            // The version in the title lets a bug report say which build it was made with.
            var ver = typeof(MainForm).Assembly.GetName().Version;
            Text = "Tyr's Prison Architect Community Patch " + ver.Major + "." + ver.Minor + "." + ver.Build;
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(620, 520);
            MinimumSize = new Size(540, 460);
            StartPosition = FormStartPosition.CenterScreen;

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(12) };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));     // path row
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));     // status
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));     // detail
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));     // tree label
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // tree
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));     // description of the selected item
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));     // what Apply will do
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));     // buttons

            var pathRow = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 3 };
            pathRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            pathRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            pathRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            pathRow.Controls.Add(new Label { Text = "Game file:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 6, 0) }, 0, 0);
            pathRow.Controls.Add(txtPath, 1, 0);
            pathRow.Controls.Add(btnBrowse, 2, 0);

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, Margin = new Padding(0, 8, 0, 0) };
            buttons.Controls.AddRange(new Control[] { btnApply, btnRevert, btnRefresh, btnCopyHash });

            root.Controls.Add(pathRow, 0, 0);
            root.Controls.Add(lblStatus, 0, 1);
            root.Controls.Add(lblDetail, 0, 2);
            root.Controls.Add(new Label { Text = "Expand a group to pick individual items, or tick the group for all of it:", AutoSize = true, Margin = new Padding(0, 10, 0, 2) }, 0, 3);
            root.Controls.Add(tree, 0, 4);
            root.Controls.Add(lblFixInfo, 0, 5);
            root.Controls.Add(lblPlan, 0, 6);
            root.Controls.Add(buttons, 0, 7);
            Controls.Add(root);

            btnBrowse.Click += (s, e) => Browse();
            btnRefresh.Click += (s, e) => RefreshState(exePath);
            btnApply.Click += (s, e) => Run(apply: true);
            btnRevert.Click += (s, e) => Run(apply: false);
            btnCopyHash.Click += (s, e) => { if (fileHash != "") { Clipboard.SetText(fileHash); lblDetail.Text = "Hash copied to clipboard."; } };
            tree.AfterSelect += (s, e) => ShowFixInfo();
            tree.AfterCheck += (s, e) => OnChecked(e.Node);
            tree.AfterExpand += (s, e) => RememberExpansion(e.Node);
            tree.AfterCollapse += (s, e) => RememberExpansion(e.Node);
            FormClosing += (s, e) => settings.Save();

            Load += (s, e) =>
            {
                try { all = PatchEngine.LoadEmbedded(); fixes = all.Where(f => !f.hidden && !f.withdrawn).ToList(); }
                catch (Exception ex) { MessageBox.Show(this, "The embedded patch data is corrupt:\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); Close(); return; }
                fixes = fixes.OrderBy(f => f.Kind).ThenBy(f => f.name, StringComparer.CurrentCultureIgnoreCase).ToList();
                settings = Settings.Load();
                settings.Prune(fixes.Select(f => f.id));
                BuildTree();
                RefreshState(GameLocator.Find());
                tree.Focus();
            };
        }

        // ---- tree ----------------------------------------------------------

        void BuildTree()
        {
            loadingTree = true;
            tree.BeginUpdate();
            tree.Nodes.Clear(); nodeOf.Clear();
            foreach (var c in Categories.All) AddGroup(c, fixes.Where(f => f.Kind == c).ToList());
            tree.EndUpdate();
            loadingTree = false;
        }

        void AddGroup(Category kind, List<PatchDoc> members)
        {
            if (members.Count == 0) return;
            var group = new TreeNode(SwitchTitle(kind)) { Tag = kind, NodeFont = new Font(tree.Font, FontStyle.Bold) };
            if (Categories.IsSwitch(kind)) { tree.Nodes.Add(group); return; }
            foreach (var f in members)
            {
                var n = new TreeNode(f.DisplayName) { Tag = f };
                nodeOf[f.id] = n;
                group.Nodes.Add(n);
            }
            tree.Nodes.Add(group);
            if (!settings.IsCollapsed(Categories.Key(kind))) group.Expand();
        }

        void RememberExpansion(TreeNode node)
        {
            if (loadingTree || !(node.Tag is Category)) return;
            settings.SetCollapsed(Categories.Key((Category)node.Tag), !node.IsExpanded);
        }

        List<PatchDoc> Members(Category kind) => fixes.Where(f => f.Kind == kind).ToList();

        /// <summary>"Modding extensions (experimental)" while any extension is experimental; other groups keep their title.</summary>
        string SwitchTitle(Category kind) =>
            Categories.Title(kind) + (Categories.IsSwitch(kind) && Members(kind).Any(f => f.experimental) ? " (experimental)" : "");

        /// <summary>
        /// One choice for a whole switch group: any remembered choice for its members (an extension added by a later
        /// release follows the others), else on if any member is in the game file, else on only if all are on by default.
        /// </summary>
        bool SwitchChoice(Category kind)
        {
            var members = Members(kind);
            var saved = members.Select(f => settings.Choice(f.id)).Where(v => v.HasValue).ToList();
            if (saved.Count > 0) return saved.Any(v => v.Value);
            return (fileBytes != null && members.Any(f => PatchEngine.GetState(fileBytes, f).IsApplied())) || members.All(f => f.OnByDefault);
        }

        /// <summary>A switch group's state: installed when every member is, older version when only some are or any is outdated.</summary>
        FixState SwitchState(Category kind)
        {
            var states = Members(kind).Select(f => PatchEngine.GetState(fileBytes, f)).ToList();
            if (states.Any(s => s == FixState.Mixed || s == FixState.NotApplicable)) return FixState.Mixed;
            if (states.All(s => s == FixState.Patched)) return FixState.Patched;
            if (states.All(s => s == FixState.Unpatched)) return FixState.Unpatched;
            return FixState.Outdated;
        }

        /// <summary>Ticking a group ticks everything in it; ticking a member re-derives the group box.</summary>
        void OnChecked(TreeNode node)
        {
            if (loadingTree) return;
            loadingTree = true;
            try
            {
                if (node.Tag is Category)
                {
                    foreach (TreeNode child in node.Nodes) child.Checked = node.Checked;
                    foreach (var f in Members((Category)node.Tag)) SetChoice(f, node.Checked);
                }
                else
                {
                    SetChoice((PatchDoc)node.Tag, node.Checked);
                    var group = node.Parent;
                    if (group != null) group.Checked = group.Nodes.Cast<TreeNode>().All(c => c.Checked);
                }
            }
            finally { loadingTree = false; }
            UpdateLabels();
            UpdateButtons();
        }

        void SetChoice(PatchDoc f, bool value)
        {
            if (value) chosen.Add(f.id); else chosen.Remove(f.id);
            settings.SetChoice(f.id, value);
        }

        /// <summary>
        /// Fill in the tick boxes: a remembered choice wins, otherwise everything but tweaks and experimental extensions
        /// is on, and those are on only when already in the game file, so someone upgrading from an older release keeps
        /// what they had. A switch group's members all take the group's one choice.
        /// </summary>
        void ResolveChoices()
        {
            loadingTree = true;
            try
            {
                foreach (var f in fixes)
                {
                    var saved = settings.Choice(f.id);
                    bool value = Categories.IsSwitch(f.Kind) ? SwitchChoice(f.Kind)
                        : saved ?? (f.OnByDefault || (fileBytes != null && PatchEngine.GetState(fileBytes, f).IsApplied()));
                    if (value) chosen.Add(f.id); else chosen.Remove(f.id);
                    TreeNode n;
                    if (nodeOf.TryGetValue(f.id, out n)) n.Checked = value;
                }
                foreach (TreeNode group in tree.Nodes)
                {
                    var kind = (Category)group.Tag;
                    group.Checked = Categories.IsSwitch(kind)
                        ? Members(kind).All(f => chosen.Contains(f.id))
                        : group.Nodes.Count > 0 && group.Nodes.Cast<TreeNode>().All(c => c.Checked);
                }
            }
            finally { loadingTree = false; }
        }

        void UpdateLabels()
        {
            tree.BeginUpdate();
            foreach (TreeNode group in tree.Nodes)
            {
                var kind = (Category)group.Tag;
                if (Categories.IsSwitch(kind))
                {
                    var st = fileBytes == null ? FixState.NotApplicable : SwitchState(kind);
                    group.Text = SwitchTitle(kind) + (fileBytes == null ? "" : "  —  " + StateWord(st));
                    group.ForeColor = fileBytes == null ? SystemColors.ControlText : StateColour(st);
                    continue;
                }
                int applied = 0;
                foreach (TreeNode n in group.Nodes)
                {
                    var f = (PatchDoc)n.Tag;
                    var st = fileBytes == null ? FixState.NotApplicable : PatchEngine.GetState(fileBytes, f);
                    if (fileBytes != null && st.IsApplied()) applied++;
                    n.Text = f.DisplayName + (fileBytes == null ? "" : "  —  " + StateWord(st));
                    n.ForeColor = fileBytes == null ? SystemColors.ControlText : StateColour(st);
                }
                string title = Categories.Title((Category)group.Tag);
                int ticked = group.Nodes.Cast<TreeNode>().Count(n => n.Checked);
                group.Text = fileBytes == null
                    ? title + "  (" + group.Nodes.Count + ")"
                    : title + "  —  " + applied + " of " + group.Nodes.Count + " installed, " + ticked + " selected";
            }
            tree.EndUpdate();
        }

        static string StateWord(FixState s)
        {
            switch (s)
            {
                case FixState.Patched: return "installed";
                case FixState.Outdated: return "installed (older version)";
                case FixState.Unpatched: return "not installed";
                default: return "state unknown";
            }
        }

        static Color StateColour(FixState s)
        {
            switch (s)
            {
                case FixState.Patched: return Color.FromArgb(0, 110, 0);
                case FixState.Outdated: return Color.DarkOrange;
                case FixState.Unpatched: return SystemColors.ControlText;
                default: return Color.DarkRed;
            }
        }

        // ---- state ---------------------------------------------------------

        void Browse()
        {
            using (var dlg = new OpenFileDialog { Title = "Locate " + GameLocator.ExeName, Filter = GameLocator.ExeName + "|" + GameLocator.ExeName + "|Executables|*.exe", FileName = GameLocator.ExeName })
            {
                if (!string.IsNullOrEmpty(exePath)) dlg.InitialDirectory = Path.GetDirectoryName(exePath);
                if (dlg.ShowDialog(this) == DialogResult.OK) RefreshState(dlg.FileName);
            }
        }

        void RefreshState(string path)
        {
            exePath = path; fileBytes = null; fileHash = "";
            txtPath.Text = path ?? "";
            if (path == null || !File.Exists(path))
            {
                SetStatus("Game not found", Color.DarkRed, "Could not find " + GameLocator.ExeName + " in your Steam library or GOG install. Use Browse… to point at it.");
                ResolveChoices(); UpdateLabels(); UpdateButtons(); return;
            }
            try { fileBytes = File.ReadAllBytes(path); }
            catch (Exception ex) { fileBytes = null; SetStatus("Cannot read the game file", Color.DarkRed, ex.Message); ResolveChoices(); UpdateLabels(); UpdateButtons(); return; }
            fileHash = PatchEngine.Sha256(fileBytes);

            if (!PatchEngine.IsSupportedBuild(fileBytes, all))
            {
                fileBytes = null;
                SetStatus("Unsupported game build", Color.DarkRed,
                    "This patcher was made for the Steam and GOG Sunset Update builds and this file does not match it. " +
                    "Nothing will be changed. If you think it should work, send the file hash (Copy file hash) to the project so the build can be checked.");
                ResolveChoices(); UpdateLabels(); UpdateButtons(); return;
            }

            ResolveChoices();
            var required = fixes.Where(f => f.Kind == Category.Fix).ToList();
            int patched = required.Count(f => PatchEngine.GetState(fileBytes, f).IsApplied());
            int others = Installed().Count - patched;
            string note = CountNote(Category.Additional, "additional fix(es)") + CountNote(Category.ModApi, "modding extension(s)") + CountNote(Category.Tweak, "optional tweak(s)");
            if (patched == required.Count) SetStatus("Patched", Color.DarkGreen, "All " + required.Count + " core fix(es) are installed." + note + " If Steam or GOG ever verifies the game files it will undo this; just come back and click Apply again.");
            else if (patched == 0 && others == 0) SetStatus("Not patched", Color.DarkOrange, "Original game file. Tick what you want and click Apply selection. A backup is kept next to the game file.");
            else SetStatus("Partially patched", Color.DarkOrange, patched + " of " + required.Count + " core fixes installed." + note);
            UpdateLabels();
            UpdateButtons();
            ShowFixInfo();
        }

        void SetStatus(string headline, Color color, string detail)
        {
            lblStatus.Text = headline; lblStatus.ForeColor = color; lblDetail.Text = detail;
        }

        /// <summary>" 2 of 3 additional fix(es) are on." for a category that has installed items, else "".</summary>
        string CountNote(Category kind, string noun)
        {
            if (Categories.IsSwitch(kind) && Members(kind).Count > 0)
            {
                var st = SwitchState(kind);
                return st == FixState.Patched ? " " + Categories.Title(kind) + " are on."
                    : st == FixState.Outdated ? " " + Categories.Title(kind) + " are on (older version)." : "";
            }
            var members = fixes.Where(f => f.Kind == kind).ToList();
            int on = members.Count(f => PatchEngine.GetState(fileBytes, f).IsApplied());
            return on == 0 ? "" : " " + on + " of " + members.Count + " " + noun + " are on.";
        }

        void ShowFixInfo()
        {
            var node = tree.SelectedNode;
            var f = node == null ? null : node.Tag as PatchDoc;
            if (f == null)
            {
                lblFixInfo.Text = node != null && node.Tag is Category ? GroupInfo((Category)node.Tag) + SwitchInfo((Category)node.Tag) : "";
                return;
            }
            lblFixInfo.Text = (f.experimental ? "Experimental modding extension, may change between releases: " : ItemPrefix(f.Kind)) + f.description;
        }

        static string GroupInfo(Category c)
        {
            switch (c)
            {
                case Category.Additional: return "Additional fixes add what the game never finished or what players expect it to do. They are on by default; untick any you don't want.";
                case Category.ModApi: return "Modding extensions give mod authors things they could not do before. They do nothing unless a mod uses them, so turn them on if a mod you use asks for them.";
                case Category.Tweak: return "Optional tweaks change game balance rather than fixing a bug, so they are off unless you turn them on.";
                default: return "Fixes for bugs in the game's code. Leave them all on unless you have a reason not to.";
            }
        }

        /// <summary>For a switch group: whether it is experimental and what it includes, since its items are not listed.</summary>
        string SwitchInfo(Category c)
        {
            if (!Categories.IsSwitch(c)) return "";
            var members = Members(c);
            return (members.Any(f => f.experimental) ? " They are experimental for now: off by default, and they may change between releases." : "") +
                " Includes: " + string.Join("; ", members.Select(f => f.DisplayName)) + ".";
        }

        static string ItemPrefix(Category c)
        {
            switch (c)
            {
                case Category.Additional: return "Additional fix: ";
                case Category.ModApi: return "Modding extension: ";
                case Category.Tweak: return "Optional tweak, changes game balance: ";
                default: return "";
            }
        }

        // ---- applying ------------------------------------------------------

        IEnumerable<PatchDoc> Selected() => fixes.Where(f => chosen.Contains(f.id));
        List<PatchDoc> ToInstall() => fileBytes == null ? new List<PatchDoc>() : Selected().Where(f => PatchEngine.GetState(fileBytes, f) != FixState.Patched).ToList();
        // A withdrawn patch still in the file counts as something to remove (and as installed, for Revert).
        List<PatchDoc> LeftWithdrawn() => all.Where(f => f.withdrawn && PatchEngine.GetState(fileBytes, f).IsApplied()).ToList();
        List<PatchDoc> ToRemove() => fileBytes == null ? new List<PatchDoc>() : fixes.Where(f => !chosen.Contains(f.id) && PatchEngine.GetState(fileBytes, f).IsApplied()).Concat(LeftWithdrawn()).ToList();
        List<PatchDoc> Installed() => fileBytes == null ? new List<PatchDoc>() : fixes.Where(f => PatchEngine.GetState(fileBytes, f).IsApplied()).Concat(LeftWithdrawn()).ToList();

        void UpdateButtons()
        {
            bool ok = fileBytes != null;
            var install = ToInstall(); var remove = ToRemove();
            btnApply.Enabled = ok && (install.Count > 0 || remove.Count > 0);
            btnRevert.Enabled = ok && Installed().Count > 0;
            btnCopyHash.Enabled = fileHash != "";
            btnRefresh.Enabled = exePath != null;

            if (!ok) { lblPlan.Text = ""; return; }
            if (install.Count == 0 && remove.Count == 0) { lblPlan.Text = "The game file already matches your selection."; lblPlan.ForeColor = SystemColors.GrayText; return; }
            var parts = new List<string>();
            if (install.Count > 0) parts.Add("install " + install.Count);
            if (remove.Count > 0) parts.Add("remove " + remove.Count);
            lblPlan.Text = "Apply selection will " + string.Join(" and ", parts) + ".";
            lblPlan.ForeColor = SystemColors.ControlText;
        }

        void Run(bool apply)
        {
            if (fileBytes == null) return;
            if (GameLocator.IsGameRunning())
            {
                MessageBox.Show(this, "Prison Architect is running. Close the game, then try again.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                // Re-read right before writing so a Steam update between checks cannot be clobbered.
                var current = File.ReadAllBytes(exePath);
                if (!PatchEngine.IsSupportedBuild(current, all)) throw new InvalidOperationException("The game file changed since it was checked and is no longer a supported build.");

                // A withdrawn patch left by an earlier release comes out first, whatever was asked.
                var start = PatchEngine.RevertWithdrawn(current, all);
                byte[] result;
                if (apply)
                {
                    // Make the file match the ticked boxes: take out what was unticked, put in what was ticked.
                    var remove = fixes.Where(f => !chosen.Contains(f.id) && PatchEngine.GetState(start, f).IsApplied()).ToList();
                    result = remove.Count > 0 ? PatchEngine.WithEdits(start, remove, apply: false) : start;
                    var install = PatchEngine.ExpandRequires(all, Selected());
                    if (install.Count > 0) result = PatchEngine.WithEdits(result, install, apply: true);
                }
                else
                {
                    // "Revert to original" means the whole file, not just the ticked items.
                    result = PatchEngine.WithEdits(start, fixes.Where(f => PatchEngine.GetState(start, f).IsApplied()).ToList(), apply: false);
                }
                result = PatchEngine.RevertOrphanedBases(result, all);
                if (apply) PatchEngine.EnsureBackup(exePath, current);
                PatchEngine.WriteAtomically(exePath, result);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Windows would not let this program write to the game folder.\n\nRight-click the patcher and choose \"Run as administrator\", then try again.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            settings.Save();
            RefreshState(exePath);
        }
    }
}
