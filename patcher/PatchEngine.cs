using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;

namespace PAPatcher
{
    [DataContract]
    public class PatchEdit
    {
        [DataMember] public string va;
        [DataMember] public long offset;
        [DataMember] public string expect;
        [DataMember] public string replace;
        [DataMember] public string note;
        // Replacement bytes written by earlier versions of this patch, newest first. Lets the patcher
        // recognise a file left by an older release and rewrite or revert it cleanly.
        [DataMember] public List<string> superseded;

        public byte[] ExpectBytes => Hex.Parse(expect);
        public byte[] ReplaceBytes => Hex.Parse(replace);
        public int SupersededCount => superseded == null ? 0 : superseded.Count;
        /// <summary>The bytes version <paramref name="k"/> of this patch wrote at this site: its own if this edit changed, else the current ones.</summary>
        public byte[] SupersededBytes(int k) =>
            (superseded != null && k < superseded.Count && !string.IsNullOrEmpty(superseded[k])) ? Hex.Parse(superseded[k]) : ReplaceBytes;
        // An edit with no expected bytes appends its replacement at end of file (offset == original length).
        public bool IsAppend => string.IsNullOrEmpty(expect);
    }

    [DataContract]
    public class PatchDoc
    {
        [DataMember] public string id;
        [DataMember] public string name;
        [DataMember] public string version;
        [DataMember] public string description;
        [DataMember] public string game_build;
        [DataMember] public string sha256_original;
        [DataMember] public string sha256_patched;
        [DataMember] public List<PatchEdit> edits;
        // Optional tweak: changes game balance rather than fixing a bug. Off by default in the UI and in --apply.
        [DataMember] public bool optional;
        // "fix" (default, a core fix), "additional" ("enhancement" in older files) or "modapi"; optional == true means
        // "tweak" whatever this says.
        [DataMember] public string category;
        // Hidden base patch (e.g. the appended code section): never listed, applied when a patch requires it.
        [DataMember] public bool hidden;
        // Withdrawn patch (e.g. a fix that could not be reproduced): never listed or applied, and taken out of
        // any file an earlier release left it in, whatever the patcher is asked to do. Its edits stay so that
        // those files are still recognised; dropping the flag brings the patch back.
        [DataMember] public bool withdrawn;
        // Experimental modding extension: off by default, and its Lua names may still change between releases.
        [DataMember] public bool experimental;
        // Ids of patches that must be applied first (their edits may live inside a base patch's section).
        [DataMember] public List<string> requires;
        // The same patch for other store builds of the game (patches/gog): only the addresses and bytes differ.
        // PatchEngine.IsSupportedBuild puts the matching build's edits in place.
        public List<PatchDoc> builds;
        public bool HasRequires => requires != null && requires.Count > 0;

        public string DisplayName => string.IsNullOrEmpty(version) ? name : name + " v" + version;
        public string ListLabel => (Kind == Category.Fix ? "" : "[" + Categories.Tag(Kind) + (experimental ? ", experimental" : "") + "] ") + DisplayName;

        public Category Kind
        {
            get
            {
                if (optional) return Category.Tweak;
                switch ((category ?? "").ToLowerInvariant())
                {
                    case "additional":
                    case "enhancement": return Category.Additional;
                    case "modapi": return Category.ModApi;
                    case "tweak": return Category.Tweak;
                    default: return Category.Fix;
                }
            }
        }

        /// <summary>Ticked by default and installed by a plain --apply; tweaks and experimental extensions are opt-in.</summary>
        public bool OnByDefault => Kind != Category.Tweak && !experimental;
    }

    /// <summary>List order in the patcher: core fixes first, tweaks last.</summary>
    public enum Category { Fix, Additional, ModApi, Tweak }

    public static class Categories
    {
        public static readonly Category[] All = { Category.Fix, Category.Additional, Category.ModApi, Category.Tweak };

        /// <summary>A group shown as one box with no items under it: players turn all modding extensions on or off together.</summary>
        public static bool IsSwitch(Category c) => c == Category.ModApi;

        public static string Title(Category c)
        {
            switch (c)
            {
                case Category.Additional: return "Additional fixes";
                case Category.ModApi: return "Modding extensions";
                case Category.Tweak: return "Optional tweaks";
                default: return "Core fixes";
            }
        }

        public static string Tag(Category c)
        {
            switch (c)
            {
                case Category.Additional: return "Additional fix";
                case Category.ModApi: return "Modding";
                case Category.Tweak: return "Optional";
                default: return "Fix";
            }
        }

        // Settings keys for the remembered collapsed state; they match earlier releases ("enhancements" was the
        // additional fixes group's old name).
        public static string Key(Category c)
        {
            switch (c)
            {
                case Category.Additional: return "enhancements";
                case Category.ModApi: return "modapi";
                case Category.Tweak: return "tweaks";
                default: return "fixes";
            }
        }
    }

    public enum FixState { Unpatched, Patched, Outdated, Mixed, NotApplicable }

    public static class FixStateExt
    {
        /// <summary>Present in the file, whether written by this release or an older one.</summary>
        public static bool IsApplied(this FixState s) => s == FixState.Patched || s == FixState.Outdated;
    }

    public static class Hex
    {
        public static byte[] Parse(string h)
        {
            if (h == null) return new byte[0];
            var s = h.Replace(" ", "");
            var b = new byte[s.Length / 2];
            for (int i = 0; i < b.Length; i++) b[i] = Convert.ToByte(s.Substring(i * 2, 2), 16);
            return b;
        }
        public static string Format(byte[] b) => BitConverter.ToString(b).Replace("-", "").ToLowerInvariant();
    }

    /// <summary>Pure byte-level patch logic. No UI, no game lookup.</summary>
    public static class PatchEngine
    {
        public const string BackupSuffix = ".orig";
        const string GogPrefix = "gog.";

        public static List<PatchDoc> LoadEmbedded()
        {
            var asm = typeof(PatchEngine).Assembly;
            var docs = new List<PatchDoc>();
            var names = asm.GetManifestResourceNames().Where(n => n.EndsWith(".patch.json", StringComparison.OrdinalIgnoreCase)).OrderBy(n => n).ToList();
            foreach (var res in names.Where(n => !n.StartsWith(GogPrefix)))
                using (var s = asm.GetManifestResourceStream(res))
                    docs.Add(Parse(s));
            foreach (var d in docs) d.builds = new List<PatchDoc> { new PatchDoc { id = d.id, version = d.version, game_build = d.game_build, sha256_original = d.sha256_original, edits = d.edits } };
            foreach (var res in names.Where(n => n.StartsWith(GogPrefix)))
                using (var s = asm.GetManifestResourceStream(res))
                {
                    var g = Parse(s); var d = docs.FirstOrDefault(x => x.id == g.id);
                    if (d == null || d.version != g.version) throw new InvalidDataException("GOG version of '" + g.id + "' is out of date");
                    d.builds.Add(g);
                }
            if (docs.Any(d => d.builds.Count != docs[0].builds.Count)) throw new InvalidDataException("a patch has no GOG version");
            return docs;
        }

        public static PatchDoc Parse(Stream s)
        {
            // Tolerate a UTF-8 byte-order mark; DataContractJsonSerializer does not.
            byte[] raw;
            using (var ms = new MemoryStream()) { s.CopyTo(ms); raw = ms.ToArray(); }
            int start = (raw.Length >= 3 && raw[0] == 0xEF && raw[1] == 0xBB && raw[2] == 0xBF) ? 3 : 0;
            var ser = new DataContractJsonSerializer(typeof(PatchDoc));
            PatchDoc doc;
            using (var ms = new MemoryStream(raw, start, raw.Length - start)) doc = (PatchDoc)ser.ReadObject(ms);
            if (doc.edits == null || doc.edits.Count == 0) throw new InvalidDataException("patch has no edits");
            foreach (var e in doc.edits)
                if (!e.IsAppend && e.ExpectBytes.Length != e.ReplaceBytes.Length) throw new InvalidDataException("edit at " + e.va + ": expect/replace length mismatch");
            return doc;
        }

        public static string Sha256(byte[] data)
        {
            using (var sha = SHA256.Create()) return Hex.Format(sha.ComputeHash(data));
        }

        public static FixState GetState(byte[] file, PatchDoc p)
        {
            // One flag per layout this patch has ever written: the current one, the original bytes,
            // and one for each superseded version, so a file left by an older release is still recognised.
            int versions = p.edits.Count == 0 ? 0 : p.edits.Max(e => e.SupersededCount);
            bool allOrig = true, allNew = true;
            var allOld = new bool[versions];
            for (int k = 0; k < versions; k++) allOld[k] = true;
            foreach (var e in p.edits)
            {
                var exp = e.ExpectBytes; var rep = e.ReplaceBytes;
                if (e.IsAppend)
                {
                    // Presence only: other patches write into the appended region, so its content is not compared.
                    // An older version may have appended less (superseded); the file length tells them apart.
                    if (file.Length == e.offset) { allNew = false; for (int k = 0; k < versions; k++) allOld[k] = false; continue; }
                    allOrig = false;
                    if (file.Length >= e.offset + rep.Length) continue;
                    allNew = false;
                    bool anyOld = false;
                    for (int k = 0; k < versions; k++)
                    {
                        if (allOld[k] && file.Length == e.offset + e.SupersededBytes(k).Length) anyOld = true;
                        else allOld[k] = false;
                    }
                    if (!anyOld) return FixState.NotApplicable;
                    continue;
                }
                // Edits inside a required base patch's section are out of range until that base is applied.
                // They count as still holding their original bytes, so a patch that gained the requirement in a
                // later version is still recognised as Outdated from its other edits.
                if (e.offset < 0 || e.offset + exp.Length > file.Length)
                {
                    if (!p.HasRequires) return FixState.NotApplicable;
                    allNew = false;
                    for (int k = 0; k < versions; k++)
                        if (allOld[k] && !e.SupersededBytes(k).SequenceEqual(exp)) allOld[k] = false;
                    continue;
                }
                for (int k = 0; k < versions; k++)
                {
                    if (!allOld[k]) continue;
                    var oldBytes = e.SupersededBytes(k);
                    if (oldBytes.Length != exp.Length) { allOld[k] = false; continue; }
                    for (int i = 0; i < exp.Length && allOld[k]; i++) if (file[e.offset + i] != oldBytes[i]) allOld[k] = false;
                }
                for (int i = 0; i < exp.Length; i++)
                {
                    byte cur = file[e.offset + i];
                    if (cur != exp[i]) allOrig = false;
                    if (cur != rep[i]) allNew = false;
                }
            }
            if (allNew) return FixState.Patched;
            if (allOrig) return FixState.Unpatched;
            for (int k = 0; k < versions; k++) if (allOld[k]) return FixState.Outdated;
            return FixState.Mixed;
        }

        /// <summary>
        /// True if this file is the build the patches were made for, in any patched/unpatched combination.
        /// Every fix must be cleanly patched (by this or an older release) or unpatched, and reverting the patched ones must give back
        /// a file whose whole-file hash is the known original. A different build that merely matches at
        /// the hook sites is rejected. Tries each known build (Steam, GOG) and leaves the patches set to the one
        /// that matched, or to Steam when none did, so call this before any other check of a new file.
        /// </summary>
        public static bool IsSupportedBuild(byte[] file, IList<PatchDoc> fixes)
        {
            if (fixes.Count == 0) return false;
            for (int b = 0; b < fixes[0].builds.Count; b++)
            {
                UseBuild(fixes, b);
                if (MatchesBuild(file, fixes)) return true;
            }
            UseBuild(fixes, 0);
            return false;
        }

        static void UseBuild(IList<PatchDoc> fixes, int b)
        {
            foreach (var f in fixes)
            {
                var v = f.builds[b];
                f.edits = v.edits; f.sha256_original = v.sha256_original; f.game_build = v.game_build;
            }
        }

        static bool MatchesBuild(byte[] file, IList<PatchDoc> fixes)
        {
            foreach (var f in fixes)
            {
                var st = GetState(file, f);
                if (st == FixState.Mixed || st == FixState.NotApplicable) return false;
            }
            var normalized = WithEdits(file, fixes, apply: false);
            var hash = Sha256(normalized);
            return fixes.Any(f => string.Equals(hash, f.sha256_original, StringComparison.OrdinalIgnoreCase));
        }

        public static byte[] WithEdits(byte[] file, IEnumerable<PatchDoc> fixes, bool apply)
        {
            var outb = (byte[])file.Clone();
            // Bases (no requirements) go first when applying; dependents go first when reverting.
            var ordered = apply ? fixes.OrderBy(p => p.HasRequires ? 1 : 0).ToList() : fixes.OrderBy(p => p.HasRequires ? 0 : 1).ToList();
            foreach (var p in ordered)
            {
                var st = GetState(outb, p);
                if (apply && st == FixState.Patched) continue;
                if (!apply && st == FixState.Unpatched) continue;
                if (st == FixState.Mixed || st == FixState.NotApplicable)
                    throw new InvalidOperationException("'" + p.name + "': bytes match neither the original nor the patched layout. Refusing to touch this file.");
                foreach (var e in p.edits)
                {
                    if (e.IsAppend)
                    {
                        var rep = e.ReplaceBytes;
                        // Applying over an older, shorter append extends it with the rest of the new one; what other
                        // patches wrote into the existing part stays.
                        if (apply && outb.Length >= e.offset && outb.Length < e.offset + rep.Length)
                        {
                            var have = (int)(outb.Length - e.offset);
                            var n = new byte[e.offset + rep.Length]; Array.Copy(outb, n, outb.Length); Array.Copy(rep, have, n, outb.Length, rep.Length - have); outb = n;
                        }
                        else if (!apply && outb.Length > e.offset) { var n = new byte[e.offset]; Array.Copy(outb, n, n.Length); outb = n; }
                        continue;
                    }
                    var src = apply ? e.ReplaceBytes : e.ExpectBytes;
                    // Reverting an older layout that had nothing in the base patch's section, with the section absent.
                    if (!apply && e.offset + src.Length > outb.Length) continue;
                    Array.Copy(src, 0, outb, e.offset, src.Length);
                }
            }
            return outb;
        }

        /// <summary>The selection plus every patch it requires, transitively.</summary>
        public static List<PatchDoc> ExpandRequires(IList<PatchDoc> all, IEnumerable<PatchDoc> selected)
        {
            var result = new List<PatchDoc>(); var queue = new Queue<PatchDoc>(selected);
            while (queue.Count > 0)
            {
                var p = queue.Dequeue();
                if (result.Contains(p)) continue;
                if (p.HasRequires)
                    foreach (var id in p.requires)
                    {
                        var dep = all.FirstOrDefault(d => d.id == id);
                        if (dep == null) throw new InvalidOperationException("'" + p.name + "' requires missing patch '" + id + "'.");
                        queue.Enqueue(dep);
                    }
                result.Add(p);
            }
            return result;
        }

        /// <summary>Revert withdrawn patches still present (current or older layout) in the file.</summary>
        public static byte[] RevertWithdrawn(byte[] file, IList<PatchDoc> all)
        {
            var present = all.Where(d => d.withdrawn && GetState(file, d).IsApplied()).ToList();
            return present.Count > 0 ? WithEdits(file, present, apply: false) : file;
        }

        /// <summary>Revert hidden base patches that no applied patch requires any more.</summary>
        public static byte[] RevertOrphanedBases(byte[] file, IList<PatchDoc> all)
        {
            var outb = file; bool changed = true;
            while (changed)
            {
                changed = false;
                foreach (var b in all.Where(d => d.hidden))
                {
                    if (!GetState(outb, b).IsApplied()) continue;
                    bool needed = all.Any(d => d != b && d.HasRequires && d.requires.Contains(b.id) && GetState(outb, d).IsApplied());
                    if (!needed) { outb = WithEdits(outb, new[] { b }, apply: false); changed = true; }
                }
            }
            return outb;
        }

        public static void WriteAtomically(string path, byte[] data)
        {
            var tmp = path + ".tmp";
            File.WriteAllBytes(tmp, data);
            File.Copy(tmp, path, true);
            File.Delete(tmp);
        }

        public static void EnsureBackup(string path, byte[] originalBytes)
        {
            var bak = path + BackupSuffix;
            if (!File.Exists(bak)) File.WriteAllBytes(bak, originalBytes);
        }
    }
}
