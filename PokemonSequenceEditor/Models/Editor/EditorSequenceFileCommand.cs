using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Editor.Commands;
using PokemonSequenceEditor.Models.Enums;
using PokemonSequenceEditor.Models.Unity;

namespace PokemonSequenceEditor.Models.Editor
{
    public abstract class EditorSequenceFileCommand
    {
        public int StartFrame { get; set; }
        public int EndFrame { get; set; }
        public byte ColR { get; set; }
        public byte ColG { get; set; }
        public byte ColB { get; set; }
        public string Comment { get; set; }
        public int IsActive { get; set; }
        public UnityFileReference CamFile { get; set; }
        public EditorSequenceFileGroup Group { get; set; }

        public abstract CommandNo CommandNo { get; }
        public abstract string Name { get; }
        public abstract string Color { get; }
        public abstract string Type { get; }
        public abstract string PreFunc { get; }

        public EditorSequenceFileCommand(SequenceFileCommand bdspCommand)
        {
            StartFrame = bdspCommand.StartFrame;
            EndFrame = bdspCommand.EndFrame;
            ColR = bdspCommand.ColR;
            ColG = bdspCommand.ColG;
            ColB = bdspCommand.ColB;
            Comment = bdspCommand.Comment;
            IsActive = bdspCommand.IsActive;
            CamFile = new UnityFileReference()
            {
                FileID = bdspCommand.Macro.CamFile.FileID,
                PathID = bdspCommand.Macro.CamFile.PathID,
            };
        }

        public static EditorSequenceFileCommand ConvertFromBDSPCommand(SequenceFileCommand bdspCommand)
        {
            return bdspCommand.Macro.CommandNo switch
            {
                CommandNo.SpecialDynamicResolution => new SpecialDynamicResolution(bdspCommand),
                _                                  => new SpecialDynamicResolution(bdspCommand),
            };
        }
    }
}
