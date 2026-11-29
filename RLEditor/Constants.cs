using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace RLEditor
{
    public static class C // for Constants
    {
        public static string AppCaption = "  RetroLemmini Editor";

        public static string Version
        {
            get
            {
                var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;

                if (version.Build > 0)
                {
                    return version.Major.ToString() + "." + version.Minor.ToString() + "." + version.Build.ToString();
                }
                else
                {
                    return version.Major.ToString() + "." + version.Minor.ToString();
                }
            }
        }

        public static string AppPath => System.Windows.Forms.Application.StartupPath + DirSep;
        public static string AppPathResources => AppPath + "resources" + DirSep;
        public static string AppPathTemplates => AppPathResources + "templates" + DirSep;
        public static string AppPathAutosave => AppPathResources + "autosave" + DirSep;
        public static string AppPathStyles => AppPathResources + "styles" + DirSep;
        public static string AppPathMusic => AppPathResources + "music" + DirSep;
        public static string AppPathMods => AppPathResources + "mods" + DirSep;
        public static string AppPathLevels => AppPathResources + "levels" + DirSep;
        public static string AppPathTempLevel => AppPathResources + "TempTestLevel.rlv";
        public static string AppPathThemeInfo(string styleName) => AppPathStyles + styleName + C.DirSep + styleName + ".ini";
        public static string AppPathSettings => AppPath + "settings" + DirSep;
        public static string AppPathEditorSettings => AppPathSettings + "RLEditorSettings.ini";
        public static string AppPathHotkeys => AppPathSettings + "RLEditorHotkeys.ini";
        public static string AppPathCustomSkillsets => AppPathSettings + "RLEditorCustomSkillsets.ini";
        public static string AppPathTranslationTables => AppPathSettings + "RLEditorINITranslationTables.ini";
        public static string AppPathPlayerSettings => AppPathSettings + "retrolemmini_settings.ini";
        public static string AppPathPlayerPlayers => AppPathSettings + "players.ini";
        public static string AppPathRetroLemminiJAR => AppPath + "RetroLemmini.jar";
        public static string AppPathRetroLemminiEXE => AppPath + "RetroLemmini.exe";

        public static char DirSep => System.IO.Path.DirectorySeparatorChar;
        public static string NewLine => Environment.NewLine;

        public static Size PicPieceSize => new Size(84, 84);
        public static Size ScreenSize => new Size(800, 320);

        public enum SelectPieceType
        {
            Terrain, Steel, Objects, Rulers
        }

        public enum DisplayType
        {
            Terrain, Steel, Objects, Triggers, SteelAreas, Rulers, ScreenStart, PhysicsView
        }

        public enum CustDrawMode
        {
            Default, DefaultOWW, Erase, OnlyAtMask, OnlyAtOWW,
            NoOverwrite, NoOverwriteOWW,
            PhysicsView, PhysicsViewOWW, PhysicsViewSteel,
            PhysicsViewNoOverwrite, PhysicsViewNoOverwriteOWW, PhysicsViewSteelNoOverwrite,
            Custom
        }

        public enum DIR { N, E, S, W }

        /// <summary>
        /// Warning: The values of the object types here do NOT correspond to the numbers used in RetroLemmini! 
        /// </summary>
        public enum OBJ
        {
            TERRAIN = -1, STEEL = -2, RULER = -3,
            HATCH = 0, EXIT = 1,
            TRAP = 2, FIRE = 3, WATER = 4,
            FORCE_FIELD = 5, ONE_WAY_WALL = 6,
            DECORATION = 7, PAINT = 8,
            NONE = 100, NULL
        }

        public static OBJ[] HideTriggerObjects = new OBJ[] { OBJ.TERRAIN, OBJ.STEEL, OBJ.RULER, OBJ.NONE, OBJ.DECORATION, OBJ.NULL, OBJ.PAINT };

        public enum StyleColor
        {
            BACKGROUND, BUILDERBRICKS
        }
        public static RLColor ToRLColor(this StyleColor styleColor)
        {
            switch (styleColor)
            {
                case StyleColor.BACKGROUND:
                    return RLColor.BackDefault;
                case StyleColor.BUILDERBRICKS:
                    return RLColor.BuilderBricks;
                default:
                    return RLColor.BackDefault;
            }
        }

        public static readonly Dictionary<OBJ, string> ObjectDescriptions = new Dictionary<OBJ, string>
        {
          {OBJ.TERRAIN, "Terrain"}, {OBJ.STEEL, "Steel"}, {OBJ.RULER, "Ruler"},
          {OBJ.HATCH, "Hatch"}, {OBJ.EXIT, "Exit"},
          {OBJ.TRAP, "Trap"}, {OBJ.FIRE, "Fire"}, {OBJ.WATER, "Water"},
          {OBJ.FORCE_FIELD, "Force-Field"}, {OBJ.ONE_WAY_WALL, "One-Way"},
          {OBJ.DECORATION, "Decoration"}, {OBJ.PAINT, "Paint"},
          {OBJ.NONE, "No Effect"}
        };

        public enum DragActions
        {
            Null, SelectArea, MaybeDragPieces,
            DragPieces, HorizontalDrag, VerticalDrag,
            DragNewPiece, MoveEditorPos, MoveStartPos
        }

        public static readonly byte ALPHA_OWW = 255;
        public static readonly byte ALPHA_NOOWW = 254;

        public enum Layer { Background, Grid, ObjBack, Terrain, ObjTop, Triggers, SteelAreas, Rulers }
        public static readonly List<Layer> LayerList = new List<Layer>()
    {
      Layer.Background, Layer.Grid, Layer.ObjBack, Layer.Terrain, Layer.ObjTop, Layer.Triggers, Layer.SteelAreas, Layer.Rulers
    };

        public static List<string> OriginalStyles = new List<string>
        {
            "crystal",
            "dirt",
            "fire",
            "marble",
            "pillar",
            "brick",
            "bubble",
            "rock",
            "snow",
            "xmas"
        };

        public static Dictionary<string, string> OriginalStyleNameOverrides = new Dictionary<string, string>
        {
            { "crystal", "Crystal" },
            { "dirt", "Dirt" },
            { "fire", "Fire" },
            { "marble", "Marble" },
            { "pillar", "Pillar" },
            { "brick", "Brick" },
            { "bubble", "Bubble" },
            { "rock", "Rock" },
            { "snow", "Snow" },
            { "xmas", "Christmas" }
        };

        public enum Skill
        {           
            None,
            Climber, Floater, Bomber, Blocker,
            Builder, Basher, Miner, Digger
        };
        public static Array SkillArray => Enum.GetValues(typeof(C.Skill));

        public static readonly HashSet<Skill> PermaSkills = new HashSet<Skill>
        {
            Skill.Climber,
            Skill.Floater,
        };

        public static readonly int ZOOM_MIN = -3;
        public static readonly int ZOOM_MAX = 10;

        // Other colors are specified directly in BmpModify to speed up rendering.
        public enum RLColor
        {
            Text, ScreenStart, BackDefault, BuilderBricks, SteelArea,
            SelRectGadget, SelRectTerrain, SelRectSteel, SelRectSteelAreas, SelRectRulers,
            TriggerPink, TriggerYellow, TriggerGreen, TriggerBlue, TriggerPurple
        }
        public static readonly Dictionary<RLColor, Color> TriggerColors = new Dictionary<RLColor, Color>()
        {
          { RLColor.TriggerPink, Utility.HexToColor("55EE88EE") }, // Pink with reduced alpha
          { RLColor.TriggerYellow, Utility.HexToColor("44FFDD00") }, // Banana with reduced alpha
          { RLColor.TriggerGreen, Utility.HexToColor("4411FFAA") }, // Mint with reduced alpha
          { RLColor.TriggerBlue, Utility.HexToColor("4400FFFF") }, // Cyan with reduced alpha
          { RLColor.TriggerPurple, Utility.HexToColor("44AA00FF") }, // Indigo with reduced alpha
        };
        public static readonly Dictionary<RLColor, Color> RLColors = new Dictionary<RLColor, Color>()
        {
          { RLColor.Text, Utility.HexToColor("FEF5F5F5") }, // Color.WhiteSmoke with slightly reduced alpha
          { RLColor.ScreenStart, Color.AliceBlue },
          { RLColor.BackDefault, Utility.HexToColor("FF000033") }, // Amiga Blue
          { RLColor.SteelArea, Utility.HexToColor("550022FF") }, // Blue with reduced alpha
          { RLColor.BuilderBricks, Color.AliceBlue },
          { RLColor.SelRectGadget, Color.Chartreuse },
          { RLColor.SelRectTerrain, Color.Gold },
          { RLColor.SelRectSteel, Color.LightSteelBlue },
          { RLColor.SelRectRulers, Color.Violet }
        };

        public static readonly string[] MusicExtensions = new List<string>()
        {
          ".ogg", ".it", ".mp3", ".mo3", ".wav", ".aiff", ".aif",
          ".mod", ".xm", ".s3m", ".mtm", ".umx"
        }.ToArray();

        public static readonly List<string> MusicNames = new List<string>()
        {
          "cancan", "doggie", "lemming1", "lemming2", "lemming3", "mountain", "tenlemms",
          "tim1", "tim2", "tim3", "tim4", "tim5", "tim6", "tim7", "tim8", "tim9", "tim10",
          "tune1", "tune2", "tune3", "tune4", "tune5", "tune6",
          "xmas/jb", "xmas/kw", "xmas/rudi",
          "xmas/WillLem_Xmas_Music/WL_Ding_Dong", "xmas/WillLem_Xmas_Music/WL_Hark_Angels",
          "xmas/WillLem_Xmas_Music/WL_Jingle_Bells", "xmas/WillLem_Xmas_Music/WL_O_Holy_Night",
          "xmas/WillLem_Xmas_Music/WL_Rockin_Around", "xmas/WillLem_Xmas_Music/WL_Rudolph",
          "xmas/WillLem_Xmas_Music/WL_Twelve_Days", "xmas/WillLem_Xmas_Music/WL_Winter_Wonderland",
        };

        public static readonly Dictionary<int, string> FileConverterErrorMsg = new Dictionary<int, string>()
        {
          { 90, "Error: Level converter got passed invalid file paths." },
          { 92, "Error: Level converter could not find the translation table .nxtt for the graphic style used in the level." },
          { 99, "Error: Level converter encountered an unknown error." }
        };
    }
}
