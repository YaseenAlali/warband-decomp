// Command-line driver: module .txt files -> module system .py files
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Decomp.Core.Operators;

namespace Decomp.Core
{
    internal static class Program
    {
        private const string Usage = @"usage: decomp <module dir> <out dir> [mode]
       decomp <file> <out dir> [mode]

mode: 0 = M&B 1.011/1.010, 1 = Warband 1.153 + WSE, 2 = Warband 1.17x + WSE (default), 3 = Caribbean
A single file can be any module .txt, or WSE2's core_shaders.brf / core_physics_materials.brf.
Exit code: 0 = ok, 1 = at least one file failed, 2 = bad arguments.";

        private static readonly string[] ModuleFiles = { "actions", "conversation", "factions", "info_pages", "item_kinds1", "map_icons",
            "menus", "meshes", "mission_templates", "music", "particle_systems", "parties", "party_templates", "postfx", "presentations",
            "quests", "scene_props", "scenes", "scripts", "simple_triggers", "skills", "skins", "sounds", "strings", "tableau_materials",
            "triggers", "troops" };
        private static readonly string[] DataFiles = { "flora_kinds", "ground_specs", "skyboxes" };

        private static void InitializeModuleData()
        {
            Common.Procedures = Scripts.Initialize();
            Common.QuickStrings = QuickStrings.Initialize();
            Common.Strings = Strings.Initialize();
            Common.Items = Text.GetFirstStringFromFile(Path.Combine(Common.InputPath, "item_kinds1.txt")) == "itemsfile version 2"
                ? Vanilla.Items.GetIdFromFile(Path.Combine(Common.InputPath, "item_kinds1.txt")) : Items.Initialize();
            Common.Troops = Text.GetFirstStringFromFile(Path.Combine(Common.InputPath, "troops.txt")) == "troopsfile version 1"
                ? Vanilla.Troops.GetIdFromFile(Path.Combine(Common.InputPath, "troops.txt")) : (Common.SelectedMode == Mode.Caribbean ?
                    Caribbean.Troops.Initialize() : Troops.Initialize());
            Common.Factions = Factions.Initialize();
            Common.Quests = Quests.Initialize();
            Common.PTemps = PartyTemplates.Initialize();
            Common.Parties = Parties.Initialize();
            Common.Menus = Menus.Initialize();
            Common.Sounds = Sounds.Initialize();
            Common.Skills = Skills.Initialize();
            Common.Meshes = Meshes.Initialize();
            Common.Variables = Scripts.InitializeVariables();
            Common.DialogStates = Dialogs.Initialize();
            Common.Scenes = Scenes.Initialize();
            Common.MissionTemplates = MissionTemplates.Initialize();
            Common.ParticleSystems = ParticleSystems.Initialize();
            Common.SceneProps = SceneProps.Initialize();
            Common.MapIcons = MapIcons.Initialize();
            Common.Presentations = Presentations.Initialize();
            Common.Tableaus = TableauMaterials.Initialize();
            Common.Animations = Common.IsVanillaMode ? Vanilla.Animations.GetIdFromFile(Path.Combine(Common.InputPath, "actions.txt")) : Animations.Initialize();
            Common.Music = Music.Initialize();
            Common.Skins = Common.SelectedMode == Mode.Caribbean ? 
                Caribbean.Skins.Initialize() : Skins.Initialize();
            Common.InfoPages = InfoPages.Initialize();
        }

        private static void ProcessFile(string strFileName)
        {
            var fInput = new Text(Path.Combine(Common.InputPath, strFileName));
            var strFirstString = fInput.GetString();
            var bFirstNumber = Int32.TryParse(strFirstString, out var _);
            if (strFirstString == "scriptsfile version 1")
                Scripts.Decompile();
            else if (strFirstString == "triggersfile version 1")
                Triggers.Decompile();
            else if (strFirstString == "simple_triggers_file version 1")
                SimpleTriggers.Decompile();
            else if (strFirstString == "dialogsfile version 2") //Warband dialogs file
                Dialogs.Decompile();
            else if (strFirstString == "dialogsfile version 1") //M&B v1.011/v1.010 dialogs file
                Vanilla.Dialogs.Decompile();
            else if (strFirstString == "menusfile version 1")
                Menus.Decompile();
            else if (strFirstString == "factionsfile version 1")
                Factions.Decompile();
            else if (strFirstString == "infopagesfile version 1")
                InfoPages.Decompile();
            else if (strFirstString == "itemsfile version 3") //Warband items file
                Items.Decompile();
            else if (strFirstString == "itemsfile version 2") //M&B v1.011/v1.010 items file
                Vanilla.Items.Decompile();
            else if (strFirstString == "map_icons_file version 1")
                MapIcons.Decompile();
            else if (strFirstString == "missionsfile version 1")
                MissionTemplates.Decompile();
            else if (strFirstString == "particle_systemsfile version 1")
                ParticleSystems.Decompile();
            else if (strFirstString == "partiesfile version 1")
                Parties.Decompile();
            else if (strFirstString == "partytemplatesfile version 1")
                PartyTemplates.Decompile();
            else if (strFirstString == "postfx_paramsfile version 1")
                Postfx.Decompile();
            else if (strFirstString == "presentationsfile version 1")
                Presentations.Decompile();
            else if (strFirstString == "questsfile version 1")
                Quests.Decompile();
            else if (strFirstString == "scene_propsfile version 1")
                SceneProps.Decompile();
            else if (strFirstString == "scenesfile version 1")
                Scenes.Decompile();
            else if (strFirstString == "skins_file version 1" && Common.SelectedMode == Mode.Caribbean) //Caribbean skins file
                Caribbean.Skins.Decompile();
            else if (strFirstString == "skins_file version 1") //Warband skins file
                Skins.Decompile();
            else if (strFirstString == "soundsfile version 3") //Warband sounds file
                Sounds.Decompile();
            else if (strFirstString == "soundsfile version 2") //M&B v1.011/v1.010 sounds file
                Vanilla.Sounds.Decompile();
            else if (strFirstString == "stringsfile version 1")
                Strings.Decompile();
            else if (strFirstString == "troopsfile version 2" && Common.SelectedMode == Mode.Caribbean) //Caribbean troops file
                Caribbean.Troops.Decompile();
            else if (strFirstString == "troopsfile version 2") //Warband troops file
                Troops.Decompile();
            else if (strFirstString == "troopsfile version 1") //M&B v1.011/v1.010 troops file
                Vanilla.Troops.Decompile();
            else if (bFirstNumber && strFileName == "tableau_materials.txt")
                TableauMaterials.Decompile();
            else if (bFirstNumber && strFileName == "skills.txt")
                Skills.Decompile();
            else if (bFirstNumber && strFileName == "music.txt")
                Music.Decompile();
            else if (bFirstNumber && strFileName == "actions.txt")
            {
                if (Common.IsVanillaMode)
                    Vanilla.Animations.Decompile();
                else
                    Animations.Decompile();
            }
            else if (bFirstNumber && strFileName == "meshes.txt")
                Meshes.Decompile();
            else if (bFirstNumber && strFileName == "flora_kinds.txt")
                Flora.Decompile();
            else if (strFileName == "ground_specs.txt")
                GroundSpecs.Decompile();
            else if (bFirstNumber && strFileName == "skyboxes.txt")
                Skyboxes.Decompile();
            else throw new InvalidDataException("unknown format");
        }

        private static bool TryProcess(string file)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                switch (file)
                {
                    case "core_shaders.brf": WSE2.Shaders.Decompile(); break;
                    case "core_physics_materials.brf": WSE2.PhysicsMaterials.Decompile(); break;
                    default: ProcessFile(file); break;
                }
                Console.WriteLine($"ok   {file} {sw.ElapsedMilliseconds}ms");
                return true;
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"FAIL {file}: {e}");
                return false;
            }
        }

        private static bool TryProcessModule()
        {
            var ok = true;
            var variables = Path.Combine(Common.InputPath, "variables.txt");
            if (File.Exists(variables)) File.Copy(variables, Path.Combine(Common.OutputPath, "variables.txt"), true);
            Win32FileWriter.WriteAllText(Path.Combine(Common.OutputPath, "module_constants.py"),
                Header.Standard + (Common.IsVanillaMode ? Common.ModuleConstantsVanillaText : Common.ModuleConstantsText));

            foreach (var name in ModuleFiles)
            {
                if (Common.IsVanillaMode && (name == "info_pages" || name == "postfx")) continue;
                if (File.Exists(Path.Combine(Common.InputPath, name + ".txt"))) ok &= TryProcess(name + ".txt");
                else Console.WriteLine($"skip {name}.txt (not in module)");
            }

            Common.InputPath = Path.Combine(Common.InputPath, "Data");
            foreach (var name in DataFiles)
                if (File.Exists(Path.Combine(Common.InputPath, name + ".txt"))) ok &= TryProcess(name + ".txt");
            return ok;
        }

        private static int Main(string[] args)
        {
            var mode = (int)Mode.WarbandScriptEnhancer450;
            if (args.Length < 2 || args.Length > 3 || args.Length == 3 && (!Int32.TryParse(args[2], out mode) || mode < 0 || mode > 3))
            {
                Console.Error.WriteLine(Usage);
                return 2;
            }

            var input = Path.GetFullPath(args[0]);
            var singleFile = File.Exists(input);
            if (!singleFile && !Directory.Exists(input))
            {
                Console.Error.WriteLine($"not found: {input}");
                return 2;
            }

            Common.InputPath = singleFile ? Path.GetDirectoryName(input) : input;
            Common.OutputPath = Path.GetFullPath(args[1]);
            Common.SelectedMode = (Mode)mode;
            Common.NeedId = !singleFile;
            Directory.CreateDirectory(Common.OutputPath);

            var operators = new Dictionary<int, Operator>();
            foreach (var op in Operator.GetCollection(Common.SelectedMode)) operators[op.Code] = op;
            Common.Operators = operators;
            InitializeModuleData();

            return (singleFile ? TryProcess(Path.GetFileName(input)) : TryProcessModule()) ? 0 : 1;
        }
    }
}
