using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class CameraAnimationTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.CameraAnimationTrainer;
        public override string Name => "CameraAnimationTrainer";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadCameraAnimationTrainer";

		[CommandValueName("camType")]
		public SEQ_DEF_TR_CAM CamType { get; set; }
		[CommandValueName("camFileValue")]
		public string CamFileValue { get; set; }
		[CommandValueName("anmFile")]
		public string AnmFile { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("node")]
		public string Node { get; set; }
		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("isFlip")]
		public bool IsFlip { get; set; }
		[CommandValueName("isScale")]
		public bool IsScale { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }
		[CommandValueName("forceUpdate")]
		public bool ForceUpdate { get; set; }
		[CommandValueName("isLoseCam")]
		public bool IsLoseCam { get; set; }

        public CameraAnimationTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            CamType = (SEQ_DEF_TR_CAM?)bdspCommand.Macro.GetValue("camType")?.ParseInt() ?? 0;
            CamFileValue = bdspCommand.Macro.GetValue("camFile")?.ParseString() ?? string.Empty;
            AnmFile = bdspCommand.Macro.GetValue("anmFile")?.ParseString() ?? string.Empty;
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Node = bdspCommand.Macro.GetValue("node")?.ParseString() ?? string.Empty;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? true;
            IsScale = bdspCommand.Macro.GetValue("isScale")?.ParseBool() ?? false;
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? false;
            ForceUpdate = bdspCommand.Macro.GetValue("forceUpdate")?.ParseBool() ?? false;
            IsLoseCam = bdspCommand.Macro.GetValue("isLoseCam")?.ParseBool() ?? false;
        }
    }
}
