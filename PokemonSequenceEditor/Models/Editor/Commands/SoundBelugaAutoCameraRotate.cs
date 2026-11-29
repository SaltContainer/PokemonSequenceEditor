using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SoundBelugaAutoCameraRotate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SoundBelugaAutoCameraRotate;
        public override string Name => "SoundBelugaAutoCameraRotate";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("length")]
		public float Length { get; set; }
		[CommandValueName("ofs")]
		public Vector3 Ofs { get; set; }

        public SoundBelugaAutoCameraRotate(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Length = bdspCommand.Macro.GetValue("length")?.ParseFloat() ?? 0.0f;
            Ofs = bdspCommand.Macro.GetValue("ofs")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}
