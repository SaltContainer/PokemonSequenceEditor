using PokemonSequenceEditor.Models.Enums;
using PokemonSequenceEditor.Utils;
using System.Buffers.Binary;

namespace PokemonSequenceEditor.Models.SESD
{
    public class SESDSequenceFile
    {
        private byte[] OriginalBytes { get; set; }

        public SESDVersion Version { get; set; }
        public int NumberOfFrames { get; set; }
        public List<SESDSequenceFileCommand> Commands { get; set; } = [];

        public SESDSequenceFile()
        {
            OriginalBytes = [];
        }

        public void FromBytes(byte[] bytes, SequenceFileType type)
        {
            OriginalBytes = bytes;

            if (bytes.Length < Constants.SESD.MinimumSize)
                throw new ArgumentException("Not enough bytes have been read.");

            var magicNumber = BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(Constants.SESD.MagicNumberOffset));
            if (magicNumber != Constants.SESD.HeaderMagicNumber)
                throw new ArgumentException("BSEQ file doesn't start with SESD as expected.");

            Version = (SESDVersion)BinaryPrimitives.ReadInt64LittleEndian(bytes.AsSpan(Constants.SESD.VersionOffset));
            if (!Enum.IsDefined(Version))
                throw new ArgumentException("Unsupported SESD version.");

            NumberOfFrames = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(Constants.SESD.NumberOfFramesOffset));

            var cursor = Constants.SESD.CommandStartOffset;

            if (Version == SESDVersion.GEN8)
            {
                var commandCount = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(Constants.SESD.Gen8.FileCommandCountOffset));
                cursor += Constants.SESD.Gen8.FileCommandParamHeaderSize + (commandCount * Constants.SESD.Gen8.FileCommandParamSize);
            }

            while (cursor < bytes.Length + Constants.SESD.FooterSize)
            {
                var footer = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(cursor));
                if (footer == Constants.SESD.FooterMagicNumber)
                    break;

                var command = new SESDSequenceFileCommand();
                command.FromBytes(bytes[cursor..], type, Version);
                Commands.Add(command);
            }
        }

        public byte[] ToBytes()
        {
            // TODO
            return [];
        }
    }
}
