namespace QRCoderTests;

public class AsciiQRCodeRendererTests
{
    [Fact]
    public void can_render_ascii_qrcode()
    {
        string targetCode = """
                                                                      
                                                                      
                                                                      
                                                                      
                    ██████████████  ████  ██    ██████████████        
                    ██          ██  ████    ██  ██          ██        
                    ██  ██████  ██  ██  ██  ██  ██  ██████  ██        
                    ██  ██████  ██  ██      ██  ██  ██████  ██        
                    ██  ██████  ██  ██████████  ██  ██████  ██        
                    ██          ██              ██          ██        
                    ██████████████  ██  ██  ██  ██████████████        
                                    ██████████                        
                      ████  ██  ████    ██████  ██  ██████████        
                    ██        ██        ██      ██    ██  ████        
                        ████  ██████  ██████        ██████  ██        
                    ████      ██  ██████  ██    ██        ██          
                      ████    ████  ██  ██      ██  ██  ████          
                                    ██    ██  ██  ██  ██              
                    ██████████████  ██  ████  ██████    ██            
                    ██          ██    ██    ████  ██████              
                    ██  ██████  ██  ██████  ████████    ██  ██        
                    ██  ██████  ██    ██        ██      ████          
                    ██  ██████  ██  ██████  ██      ██      ██        
                    ██          ██  ██  ██      ██      ██████        
                    ██████████████    ██    ██  ██  ██  ██  ██        
                                                                      
                                                                      
                                                                      
                                                                      
            """;

        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("A05", QRCodeGenerator.ECCLevel.Q);
        string asciiCode = new AsciiQRCode(data).GetGraphic(1);

        asciiCode.ShouldBe(targetCode, StringCompareShould.IgnoreLineEndings);
    }

    [Fact]
    public void can_render_small_ascii_qrcode()
    {
        string targetCode = """
            █████████████████████████████
            █████████████████████████████
            ████ ▄▄▄▄▄ █  █▄▀█ ▄▄▄▄▄ ████
            ████ █   █ █ █▄█ █ █   █ ████
            ████ █▄▄▄█ █▄▄▄▄▄█ █▄▄▄█ ████
            ████▄▄▄▄▄▄▄█ ▀ ▀ █▄▄▄▄▄▄▄████
            ████▀▄▄█▄▀▄▄██ ▄▄█ █▄ ▄  ████
            ████▀▀▄▄█ ▄ ▀ ▄ ██▀█▄▄▄▀▄████
            █████▄▄██▄▄█ █▄▀█▀▄▀▄▀▄▄█████
            ████ ▄▄▄▄▄ █▄▀▄▄▀ ▄ ▀▀▄██████
            ████ █   █ █▄ ▄█▄▄ ▄██ ▀▄████
            ████ █▄▄▄█ █ ▄ █▄█▀█▄█▀▀ ████
            ████▄▄▄▄▄▄▄██▄██▄█▄█▄█▄█▄████
            █████████████████████████████
            ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀
            """;

        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("A05", QRCodeGenerator.ECCLevel.Q);
        string asciiCode = new AsciiQRCode(data).GetGraphicSmall();

        asciiCode.ShouldBe(targetCode, StringCompareShould.IgnoreLineEndings);
    }

    [Fact]
    public void can_render_small_ascii_qrcode_without_quietzones()
    {
        string targetCode = """
             ▄▄▄▄▄ █  █▄▀█ ▄▄▄▄▄ 
             █   █ █ █▄█ █ █   █ 
             █▄▄▄█ █▄▄▄▄▄█ █▄▄▄█ 
            ▄▄▄▄▄▄▄█ ▀ ▀ █▄▄▄▄▄▄▄
            ▀▄▄█▄▀▄▄██ ▄▄█ █▄ ▄  
            ▀▀▄▄█ ▄ ▀ ▄ ██▀█▄▄▄▀▄
            █▄▄██▄▄█ █▄▀█▀▄▀▄▀▄▄█
             ▄▄▄▄▄ █▄▀▄▄▀ ▄ ▀▀▄██
             █   █ █▄ ▄█▄▄ ▄██ ▀▄
             █▄▄▄█ █ ▄ █▄█▀█▄█▀▀ 
            ▄▄▄▄▄▄▄██▄██▄█▄█▄█▄█▄
            """;

        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("A05", QRCodeGenerator.ECCLevel.Q);
        string asciiCode = new AsciiQRCode(data).GetGraphicSmall(drawQuietZones: false);
        asciiCode.ShouldBe(targetCode, StringCompareShould.IgnoreLineEndings);
    }

    [Fact]
    public void can_render_small_ascii_qrcode_inverted()
    {
        string targetCode = """
                                         
                                         
                █▀▀▀▀▀█ ██ ▀▄ █▀▀▀▀▀█    
                █ ███ █ █ ▀ █ █ ███ █    
                █ ▀▀▀ █ ▀▀▀▀▀ █ ▀▀▀ █    
                ▀▀▀▀▀▀▀ █▄█▄█ ▀▀▀▀▀▀▀    
                ▄▀▀ ▀▄▀▀  █▀▀ █ ▀█▀██    
                ▄▄▀▀ █▀█▄█▀█  ▄ ▀▀▀▄▀    
                 ▀▀  ▀▀ █ ▀▄ ▄▀▄▀▄▀▀     
                █▀▀▀▀▀█ ▀▄▀▀▄█▀█▄▄▀      
                █ ███ █ ▀█▀ ▀▀█▀  █▄▀    
                █ ▀▀▀ █ █▀█ ▀ ▄ ▀ ▄▄█    
                ▀▀▀▀▀▀▀  ▀  ▀ ▀ ▀ ▀ ▀    
                                         
                                         
            """;

        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("A05", QRCodeGenerator.ECCLevel.Q);
        string asciiCode = new AsciiQRCode(data).GetGraphicSmall(invert: true);
        asciiCode.ShouldBe(targetCode, StringCompareShould.IgnoreLineEndings);
    }

    [Fact]
    public void can_render_small_ascii_qrcode_with_custom_eol()
    {
        string targetCode = """
            █████████████████████████████
            █████████████████████████████
            ████ ▄▄▄▄▄ █  █▄▀█ ▄▄▄▄▄ ████
            ████ █   █ █ █▄█ █ █   █ ████
            ████ █▄▄▄█ █▄▄▄▄▄█ █▄▄▄█ ████
            ████▄▄▄▄▄▄▄█ ▀ ▀ █▄▄▄▄▄▄▄████
            ████▀▄▄█▄▀▄▄██ ▄▄█ █▄ ▄  ████
            ████▀▀▄▄█ ▄ ▀ ▄ ██▀█▄▄▄▀▄████
            █████▄▄██▄▄█ █▄▀█▀▄▀▄▀▄▄█████
            ████ ▄▄▄▄▄ █▄▀▄▄▀ ▄ ▀▀▄██████
            ████ █   █ █▄ ▄█▄▄ ▄██ ▀▄████
            ████ █▄▄▄█ █ ▄ █▄█▀█▄█▀▀ ████
            ████▄▄▄▄▄▄▄██▄██▄█▄█▄█▄█▄████
            █████████████████████████████
            ▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀▀
            """;

        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("A05", QRCodeGenerator.ECCLevel.Q);
        string asciiCode = new AsciiQRCode(data).GetGraphicSmall(endOfLine: "\r\n");
        asciiCode.ShouldBe(targetCode, StringCompareShould.IgnoreLineEndings);
    }

    [Fact]
    public void can_render_ascii_qrcode_without_quietzones()
    {
        string targetCode = """
            ██████████████  ████  ██    ██████████████
            ██          ██  ████    ██  ██          ██
            ██  ██████  ██  ██  ██  ██  ██  ██████  ██
            ██  ██████  ██  ██      ██  ██  ██████  ██
            ██  ██████  ██  ██████████  ██  ██████  ██
            ██          ██              ██          ██
            ██████████████  ██  ██  ██  ██████████████
                            ██████████                
              ████  ██  ████    ██████  ██  ██████████
            ██        ██        ██      ██    ██  ████
                ████  ██████  ██████        ██████  ██
            ████      ██  ██████  ██    ██        ██  
              ████    ████  ██  ██      ██  ██  ████  
                            ██    ██  ██  ██  ██      
            ██████████████  ██  ████  ██████    ██    
            ██          ██    ██    ████  ██████      
            ██  ██████  ██  ██████  ████████    ██  ██
            ██  ██████  ██    ██        ██      ████  
            ██  ██████  ██  ██████  ██      ██      ██
            ██          ██  ██  ██      ██      ██████
            ██████████████    ██    ██  ██  ██  ██  ██
            """;

        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("A05", QRCodeGenerator.ECCLevel.Q);
        string asciiCode = new AsciiQRCode(data).GetGraphic(1, drawQuietZones: false);

        asciiCode.ShouldBe(targetCode, StringCompareShould.IgnoreLineEndings);
    }

    [Fact]
    public void can_render_ascii_qrcode_with_custom_symbols()
    {
        string targetCode = """
                                                                      
                                                                      
                                                                      
                                                                      
                                                                      
                                                                      
                                                                      
                                                                      
                    XXXXXXXXXXXXXX    XX        XXXXXXXXXXXXXX        
                    XXXXXXXXXXXXXX    XX        XXXXXXXXXXXXXX        
                    XX          XX        XXXX  XX          XX        
                    XX          XX        XXXX  XX          XX        
                    XX  XXXXXX  XX  XXXX        XX  XXXXXX  XX        
                    XX  XXXXXX  XX  XXXX        XX  XXXXXX  XX        
                    XX  XXXXXX  XX    XX    XX  XX  XXXXXX  XX        
                    XX  XXXXXX  XX    XX    XX  XX  XXXXXX  XX        
                    XX  XXXXXX  XX  XXXX    XX  XX  XXXXXX  XX        
                    XX  XXXXXX  XX  XXXX    XX  XX  XXXXXX  XX        
                    XX          XX  XX      XX  XX          XX        
                    XX          XX  XX      XX  XX          XX        
                    XXXXXXXXXXXXXX  XX  XX  XX  XXXXXXXXXXXXXX        
                    XXXXXXXXXXXXXX  XX  XX  XX  XXXXXXXXXXXXXX        
                                      XX  XX                          
                                      XX  XX                          
                      XX    XX  XX  XXXXXX  XXXX  XXXX  XX            
                      XX    XX  XX  XXXXXX  XXXX  XXXX  XX            
                      XXXXXX  XX  XXXX      XX    XX  XX  XXXX        
                      XXXXXX  XX  XXXX      XX    XX  XX  XXXX        
                      XXXXXX    XXXXXXXXXX      XXXXXXXXXX            
                      XXXXXX    XXXXXXXXXX      XXXXXXXXXX            
                    XX  XX  XX    XX  XX    XXXXXX  XX  XX            
                    XX  XX  XX    XX  XX    XXXXXX  XX  XX            
                    XXXXXX      XXXX  XX  XX  XXXX      XX  XX        
                    XXXXXX      XXXX  XX  XX  XXXX      XX  XX        
                                    XXXXXX    XXXX      XX  XX        
                                    XXXXXX    XXXX      XX  XX        
                    XXXXXXXXXXXXXX        XXXXXX            XX        
                    XXXXXXXXXXXXXX        XXXXXX            XX        
                    XX          XX          XX    XX  XX              
                    XX          XX          XX    XX  XX              
                    XX  XXXXXX  XX  XXXXXXXXXX  XXXXXXXXXXXXXX        
                    XX  XXXXXX  XX  XXXXXXXXXX  XXXXXXXXXXXXXX        
                    XX  XXXXXX  XX    XX  XXXX    XX  XX  XXXX        
                    XX  XXXXXX  XX    XX  XXXX    XX  XX  XXXX        
                    XX  XXXXXX  XX    XXXXXX    XXXXXXXXXX            
                    XX  XXXXXX  XX    XXXXXX    XXXXXXXXXX            
                    XX          XX  XX        XXXX  XX  XX  XX        
                    XX          XX  XX        XXXX  XX  XX  XX        
                    XXXXXXXXXXXXXX    XX    XXXXXX      XXXXXX        
                    XXXXXXXXXXXXXX    XX    XXXXXX      XXXXXX        
                                                                      
                                                                      
                                                                      
                                                                      
                                                                      
                                                                      
                                                                      
                                                                      
            """;

        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("A", QRCodeGenerator.ECCLevel.Q);
        string asciiCode = new AsciiQRCode(data).GetGraphic(2, "X", " ");

        asciiCode.ShouldBe(targetCode, StringCompareShould.IgnoreLineEndings);
    }

    [Fact]
    public void can_render_ascii_qrcode_from_helper()
    {
        string targetCode = """
                                                                      
                                                                      
                                                                      
                                                                      
                                                                      
                                                                      
                                                                      
                                                                      
                    XXXXXXXXXXXXXX    XX        XXXXXXXXXXXXXX        
                    XXXXXXXXXXXXXX    XX        XXXXXXXXXXXXXX        
                    XX          XX        XXXX  XX          XX        
                    XX          XX        XXXX  XX          XX        
                    XX  XXXXXX  XX  XXXX        XX  XXXXXX  XX        
                    XX  XXXXXX  XX  XXXX        XX  XXXXXX  XX        
                    XX  XXXXXX  XX    XX    XX  XX  XXXXXX  XX        
                    XX  XXXXXX  XX    XX    XX  XX  XXXXXX  XX        
                    XX  XXXXXX  XX  XXXX    XX  XX  XXXXXX  XX        
                    XX  XXXXXX  XX  XXXX    XX  XX  XXXXXX  XX        
                    XX          XX  XX      XX  XX          XX        
                    XX          XX  XX      XX  XX          XX        
                    XXXXXXXXXXXXXX  XX  XX  XX  XXXXXXXXXXXXXX        
                    XXXXXXXXXXXXXX  XX  XX  XX  XXXXXXXXXXXXXX        
                                      XX  XX                          
                                      XX  XX                          
                      XX    XX  XX  XXXXXX  XXXX  XXXX  XX            
                      XX    XX  XX  XXXXXX  XXXX  XXXX  XX            
                      XXXXXX  XX  XXXX      XX    XX  XX  XXXX        
                      XXXXXX  XX  XXXX      XX    XX  XX  XXXX        
                      XXXXXX    XXXXXXXXXX      XXXXXXXXXX            
                      XXXXXX    XXXXXXXXXX      XXXXXXXXXX            
                    XX  XX  XX    XX  XX    XXXXXX  XX  XX            
                    XX  XX  XX    XX  XX    XXXXXX  XX  XX            
                    XXXXXX      XXXX  XX  XX  XXXX      XX  XX        
                    XXXXXX      XXXX  XX  XX  XXXX      XX  XX        
                                    XXXXXX    XXXX      XX  XX        
                                    XXXXXX    XXXX      XX  XX        
                    XXXXXXXXXXXXXX        XXXXXX            XX        
                    XXXXXXXXXXXXXX        XXXXXX            XX        
                    XX          XX          XX    XX  XX              
                    XX          XX          XX    XX  XX              
                    XX  XXXXXX  XX  XXXXXXXXXX  XXXXXXXXXXXXXX        
                    XX  XXXXXX  XX  XXXXXXXXXX  XXXXXXXXXXXXXX        
                    XX  XXXXXX  XX    XX  XXXX    XX  XX  XXXX        
                    XX  XXXXXX  XX    XX  XXXX    XX  XX  XXXX        
                    XX  XXXXXX  XX    XXXXXX    XXXXXXXXXX            
                    XX  XXXXXX  XX    XXXXXX    XXXXXXXXXX            
                    XX          XX  XX        XXXX  XX  XX  XX        
                    XX          XX  XX        XXXX  XX  XX  XX        
                    XXXXXXXXXXXXXX    XX    XXXXXX      XXXXXX        
                    XXXXXXXXXXXXXX    XX    XXXXXX      XXXXXX        
                                                                      
                                                                      
                                                                      
                                                                      
                                                                      
                                                                      
                                                                      
                                                                      
            """;

        //Create QR code                   
        string asciiCode = AsciiQRCodeHelper.GetQRCode("A", 2, "X", " ", QRCodeGenerator.ECCLevel.Q);
        asciiCode.ShouldBe(targetCode, StringCompareShould.IgnoreLineEndings);
    }

    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(2, 1, 2)]
    [InlineData(1, 2, 1)]
    [InlineData(3, 2, 3)]
    [InlineData(1, 3, 1)]
    [InlineData(2, 3, 3)]
    [InlineData(1, 4, 2)]
    [InlineData(2, 4, 4)]
    [InlineData(3, 4, 6)]
    [InlineData(1, 6, 3)]
    [InlineData(3, 6, 9)]
    public void module_height_matches_module_width(int repeatPerModule, int stringLength, int expectedLinesPerModule)
    {
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("A", QRCodeGenerator.ECCLevel.Q);
        string dark = new string('#', stringLength);
        string light = new string('.', stringLength);

        string[] lines = new AsciiQRCode(data).GetLineByLineGraphic(repeatPerModule, dark, light);

        // Characters are about twice as tall as they are wide, so a square module has half as many lines as characters
        int charsPerModule = repeatPerModule * stringLength;
        lines.Length.ShouldBe(data.ModuleMatrix.Count * expectedLinesPerModule);
        for (int y = 0; y < lines.Length; y++)
        {
            string expectedLine = string.Concat(data.ModuleMatrix[y / expectedLinesPerModule]
                .Cast<bool>()
                .Select(module => new string(module ? '#' : '.', charsPerModule)));
            lines[y].ShouldBe(expectedLine, $"line {y}");
        }
    }
}



