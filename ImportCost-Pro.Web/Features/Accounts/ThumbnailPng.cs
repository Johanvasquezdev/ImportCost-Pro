using System.Buffers.Binary;
using System.IO.Compression;

namespace ImportCost_Pro.Features.Accounts;

/// <summary>Restricted PNG codec for user-selected thumbnails, not a general image decoder.
/// Accepts only bounded, noninterlaced 8-bit RGB(A) raster data and reconstructs a minimal PNG.
/// All source metadata and nonpixel chunks are discarded; no external/native codec or network access.</summary>
public static class ThumbnailPng
{
    public const int MaxBytes = 256 * 1024;
    public const int MaxDimension = 256;
    private static ReadOnlySpan<byte> Signature => [137,80,78,71,13,10,26,10];

    public static async Task<byte[]?> ReadAsync(IFormFile file, CancellationToken ct)
    {
        if(file.ContentType != "image/png" || file.Length <= 0 || file.Length > MaxBytes) return null;
        using var source=file.OpenReadStream();
        var input=new byte[(int)file.Length];
        try { await source.ReadExactlyAsync(input,ct); if(source.ReadByte()!=-1) return null; }
        catch(EndOfStreamException) {return null;}
        return Sanitize(input);
    }

    public static byte[]? Sanitize(ReadOnlySpan<byte> input) => Sanitize(input,MaxBytes,MaxDimension);

    public static byte[]? Sanitize(ReadOnlySpan<byte> input,int maxBytes,int maxDimension)
    {
        if(input.Length < 45 || input.Length > maxBytes || !input[..8].SequenceEqual(Signature)) return null;
        int offset=8,width=0,height=0,bpp=0,count=0;
        byte[]? header=null;
        bool imageData=false, endedData=false, end=false;
        using var compressed=new MemoryStream();
        while(offset<input.Length)
        {
            if(++count>256 || input.Length-offset<12) return null;
            uint size=BinaryPrimitives.ReadUInt32BigEndian(input.Slice(offset,4));
            if(size>(uint)(input.Length-offset-12))return null;
            int n=(int)size;
            var type=input.Slice(offset+4,4);
            var data=input.Slice(offset+8,n);
            if(Crc(input.Slice(offset+4,4+n))!=BinaryPrimitives.ReadUInt32BigEndian(input.Slice(offset+8+n,4)))return null;
            offset+=12+n;
            if(type.SequenceEqual("IHDR"u8))
            {
                if(count!=1||n!=13)return null;
                uint w=BinaryPrimitives.ReadUInt32BigEndian(data),h=BinaryPrimitives.ReadUInt32BigEndian(data[4..]);
                if(w==0 || w>maxDimension || h==0 || h>maxDimension || data[8]!=8 || data[9] is not (2 or 6) || data[10]!=0 || data[11]!=0 || data[12]!=0)return null;
                width=(int)w;height=(int)h;bpp=data[9]==2?3:4;header=data.ToArray();
            }
            else if(header is null)return null;
            else if(type.SequenceEqual("IDAT"u8))
            {
                if(endedData)return null;
                imageData=true;compressed.Write(data);
            }
            else if(type.SequenceEqual("IEND"u8))
            {
                if(n!=0||!imageData||offset!=input.Length)return null;
                end=true;break;
            }
            else
            {
                // Reject unknown critical chunks and animated PNG variants, strip ancillary metadata.
                if((type[0]&32)==0 || type.SequenceEqual("acTL"u8)||type.SequenceEqual("fcTL"u8)||type.SequenceEqual("fdAT"u8))return null;
                foreach(byte c in type) if(c is not (>=65 and <=90) and not (>=97 and <=122))return null;
                if(imageData)endedData=true;
            }
        }
        if(!end||header is null||compressed.Length==0)return null;
        int row=checked(width*bpp+1),length=checked(row*height);
        var pixels=new byte[length];
        compressed.Position=0;
        try
        {
            using var z=new ZLibStream(compressed,CompressionMode.Decompress,true);
            z.ReadExactly(pixels);
            if(z.ReadByte()!=-1)return null;
        }
        catch(InvalidDataException){return null;}
        catch(EndOfStreamException){return null;}
        for(int y=0;y<height;y++) if(pixels[y*row]>4)return null;
        // Pixel scanlines are now bounded and validated. Recompress; never retain original chunks.
        using var output=new MemoryStream();
        output.Write(Signature);
        Chunk(output,"IHDR"u8,header);
        using var encoded=new MemoryStream();
        using(var z=new ZLibStream(encoded,CompressionLevel.SmallestSize,true)) z.Write(pixels);
        Chunk(output,"IDAT"u8,encoded.ToArray());
        Chunk(output,"IEND"u8,[]);
        return output.Length<=maxBytes?output.ToArray():null;
    }

    private static void Chunk(Stream output,ReadOnlySpan<byte> type,ReadOnlySpan<byte> data)
    {
        Span<byte> value=stackalloc byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(value,(uint)data.Length);output.Write(value);
        var crcData=new byte[4+data.Length];type.CopyTo(crcData);data.CopyTo(crcData.AsSpan(4));
        output.Write(crcData);
        BinaryPrimitives.WriteUInt32BigEndian(value,Crc(crcData));output.Write(value);
    }
    private static uint Crc(ReadOnlySpan<byte> data)
    {
        uint crc=0xffffffff;
        foreach(byte b in data){crc^=b;for(int i=0;i<8;i++)crc=(crc>>1)^((crc&1)!=0?0xedb88320u:0u);}
        return ~crc;
    }
}
