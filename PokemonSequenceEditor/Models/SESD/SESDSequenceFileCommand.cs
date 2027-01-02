using PokemonSequenceEditor.Models.Editor;
using PokemonSequenceEditor.Models.Enums;
using PokemonSequenceEditor.Utils;
using System.Buffers.Binary;

namespace PokemonSequenceEditor.Models.SESD
{
    public class SESDSequenceFileCommand
    {
        public int StartFrame { get; set; }
        public int EndFrame { get; set; }
        public int GrpNo { get; set; }
        public List<SESDSequenceFileGroupOption> Options { get; set; } = [];
        public long CommandNo { get; set; }
        public byte[] ParamBytes { get; set; }
        public int ByteSize { get; set; }

        public SESDSequenceFileCommand() { }

        public SESDSequenceFileCommand(EditorSequenceFileCommand editorCommand)
        {
            StartFrame = editorCommand.StartFrame;
            EndFrame = editorCommand.EndFrame;
            GrpNo = editorCommand.Group.GrpNo;
            Options = [.. editorCommand.Group.GroupOption.Select(o => new SESDSequenceFileGroupOption()
            {
                Unknown1 = (int)o.Option,
                Unknown2 = 0,
                Value = o.Value,
            })];
            CommandNo = editorCommand.Metadata.CommandID;
            ParamBytes = [];
            ByteSize = 0;
        }

        public void FromBytes(byte[] bytes, SequenceFileType type, SESDVersion version)
        {
            int cursor = 0;

            switch (version)
            {
                case SESDVersion.GEN6:
                    StartFrame = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(Constants.SESD.Gen6.CommandStartFrameOffset));
                    EndFrame = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(Constants.SESD.Gen6.CommandEndFrameOffset));
                    GrpNo = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(Constants.SESD.Gen6.CommandGrpNoOffset));
                    Options.Add(new SESDSequenceFileGroupOption()
                    {
                        Value = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(Constants.SESD.Gen6.CommandOption1Offset)),
                    });
                    CommandNo = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(Constants.SESD.Gen6.CommandIDOffset));
                    cursor += Constants.SESD.Gen6.CommandSize;
                    break;

                case SESDVersion.GEN7:
                    StartFrame = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(Constants.SESD.Gen7.CommandStartFrameOffset));
                    EndFrame = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(Constants.SESD.Gen7.CommandEndFrameOffset));
                    GrpNo = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(Constants.SESD.Gen7.CommandGrpNoOffset));
                    Options.Add(new SESDSequenceFileGroupOption()
                    {
                        Value = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(Constants.SESD.Gen7.CommandOption1Offset)),
                    });
                    Options.Add(new SESDSequenceFileGroupOption()
                    {
                        Value = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(Constants.SESD.Gen7.CommandOption2Offset)),
                    });
                    CommandNo = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(Constants.SESD.Gen7.CommandIDOffset));
                    cursor += Constants.SESD.Gen7.CommandSize;
                    break;

                case SESDVersion.GEN8:
                    StartFrame = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(Constants.SESD.Gen8.CommandStartFrameOffset));
                    EndFrame = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(Constants.SESD.Gen8.CommandEndFrameOffset));
                    GrpNo = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(Constants.SESD.Gen8.CommandGrpNoOffset));
                    cursor += Constants.SESD.Gen8.CommandHeaderSize;

                    for (int i=0; i<32; i++)
                    {
                        Options.Add(new SESDSequenceFileGroupOption()
                        {
                            Unknown1 = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(cursor + Constants.SESD.Gen8.CommandOptionUnknown1Offset)),
                            Unknown2 = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(cursor + Constants.SESD.Gen8.CommandOptionUnknown2Offset)),
                            Value = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(cursor + Constants.SESD.Gen8.CommandOptionValueOffset)),
                        });
                        cursor += Constants.SESD.Gen8.CommandOptionSize;
                    }

                    CommandNo = BinaryPrimitives.ReadInt64LittleEndian(bytes.AsSpan(cursor));
                    cursor += Constants.SESD.Gen8.CommandIDSize;
                    break;
            }

            // TODO: Params
            var metadata = EditorSequenceFileCommand.GetMetadataFromID(type, CommandNo);
            var paramsLength = metadata.Parameters.Sum(p => p.ByteSize);
            ParamBytes = bytes[cursor..paramsLength];
            cursor += paramsLength;

            ByteSize = cursor;
        }
    }
}
