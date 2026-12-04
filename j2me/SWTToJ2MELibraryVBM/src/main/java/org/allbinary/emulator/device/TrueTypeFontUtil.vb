' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class TrueTypeFontUtil
        Inherits TrueTypeFontUtilBase
        Public f_preResourceImageUtil As PreResourceImageUtil
        Public f_widthFloatArray As Single()
        Public f_fontImage As OpenGLESImage
        Public f_widthScale As Single
        Public Shared f_instance As TrueTypeFontUtil

        Shared Sub New()
            TrueTypeFontUtil.f_instance = New TrueTypeFontUtil()
        End Sub

        Private Sub jfields_TrueTypeFontUtil()
            Me.f_preResourceImageUtil = PreResourceImageUtil.getInstance()
            Me.f_fontImage = OpenGLESImage.f_NULL_OPENGL_IMAGE
        End Sub
    

        Public Shared Overloads Function getInstance() As TrueTypeFontUtil
        Return TrueTypeFontUtil.f_instance
        End Function
    

        Public Sub New()
            MyBase.New(2)
            Me.jfields_TrueTypeFontUtil()
        
        If AvianUtil.isAvian() Then
            Me.f_widthFloatArray = New Single() {1504.0F, 967.0F, 527.0F, 961.0F, 957.0F, 1087.0F, 920.0F, 954.0F, 973.0F, 961.0F, 955.0F, 1296.0F, 1013.0F, 1106.0F, 1167.0F, 815.0F, 815.0F, 1216.0F, 1110.0F, 170.0F, 520.0F, 1056.0F, 815.0F, 1448.0F, 1142.0F, 1345.0F, 927.0F, 1345.0F, 1030.0F, 920.0F, 1096.0F, 1119.0F, 1219.0F, 1841.0F, 1166.0F, 1147.0F, 1005.0F, 879.0F, 965.0F, 792.0F, 964.0F, 927.0F, 753.0F, 1034.0F, 916.0F, 196.0F, 469.0F, 877.0F, 166.0F, 1563.0F, 916.0F, 1007.0F, 965.0F, 964.0F, 631.0F, 777.0F, 649.0F, 917.0F, 1026.0F, 1548.0F, 993.0F, 1028.0F, 795.0F, 241.0F, 798.0F, 241.0F, 905.0F, 1477.0F, 393.0F, 961.0F, 961.0F, 961.0F, 961.0F, 555.0F, 1029.0F, 1010.0F, 1378.0F, 952.0F, 952.0F, 952.0F, 952.0F, 463.0F, 463.0F, 926.0F, 961.0F, 491.0F, 930.0F, 457.0F, 457.0F, 644.0F, 643.0F, 326.0F, 186.0F, 1219.0F, 241.0F, 1599.0F, 961.0F, 302.0F, 711.0F, 961.0F, 961.0F, 710.0F, 141.0F, 1504.0F, 1504.0F, 1504.0F, 1504.0F, 1504.0F, 1504.0F, 1504.0F, 1504.0F}
        Else
            Me.f_widthFloatArray = New Single() {1504.0F, 967.0F, 527.0F, 961.0F, 957.0F, 1087.0F, 920.0F, 954.0F, 973.0F, 961.0F, 955.0F, 1296.0F, 1013.0F, 1106.0F, 1167.0F, 815.0F, 815.0F, 1216.0F, 1110.0F, 170.0F, 520.0F, 1056.0F, 815.0F, 1448.0F, 1142.0F, 1345.0F, 927.0F, 1345.0F, 1030.0F, 920.0F, 1096.0F, 1119.0F, 1219.0F, 1841.0F, 1166.0F, 1147.0F, 1005.0F, 879.0F, 965.0F, 792.0F, 964.0F, 927.0F, 753.0F, 1034.0F, 916.0F, 196.0F, 469.0F, 877.0F, 166.0F, 1563.0F, 916.0F, 1007.0F, 965.0F, 964.0F, 631.0F, 777.0F, 649.0F, 917.0F, 1026.0F, 1548.0F, 993.0F, 1028.0F, 795.0F, 241.0F, 798.0F, 241.0F, 905.0F, 1477.0F, 393.0F, 961.0F, 555.0F, 1029.0F, 1010.0F, 1378.0F, 952.0F, 463.0F, 463.0F, 926.0F, 961.0F, 491.0F, 930.0F, 457.0F, 457.0F, 644.0F, 643.0F, 326.0F, 186.0F, 1219.0F, 241.0F, 1599.0F, 961.0F, 302.0F, 711.0F, 961.0F, 961.0F, 710.0F, 141.0F, 1504.0F, 1504.0F}
        End If
        Me.f_widthScale = If((Me.f_scale = 2), 1.2F, 1.0F)
        End Sub
    

        Public Overridable Overloads Function getFontBitmapGL(ByVal gl_ As GL10, ByVal filename As String, ByVal cellSize As Integer, ByVal basicColor_ As BasicColor) As Image
        Try
            If JR.same(Me.f_fontImage, OpenGLESImage.f_NULL_OPENGL_IMAGE) Then
                Dim canvasStrings_ As CanvasStrings = CanvasStrings.getInstance()
                Dim openGLCapabilities_ As OpenGLCapabilities = OpenGLCapabilities.getInstance()
                If openGLCapabilities_.isTextureSizeValid(1024) AndAlso (Me.f_scale = 2) Then
                    Dim FONT_ATLAS_1024 As String = "/font_1024.png"
                    Dim image_ As Image = Image.createImageFromInputStream(ResourceUtil.getInstance().getResourceAsStream(FONT_ATLAS_1024))
                    image_.setName(canvasStrings_.f_FONT_ATLAS)
                    Me.f_fontImage = CType(Me.f_preResourceImageUtil.encapsulate(image_), OpenGLESImage)
                ElseIf openGLCapabilities_.isTextureSizeValid(512) Then
                    Dim FONT_ATLAS_512 As String = "/font_512.png"
                    Dim image_ As Image = Image.createImageFromInputStream(ResourceUtil.getInstance().getResourceAsStream(FONT_ATLAS_512))
                    image_.setName(canvasStrings_.f_FONT_ATLAS)
                    Me.f_fontImage = CType(Me.f_preResourceImageUtil.encapsulate(image_), OpenGLESImage)
                Else
                    Dim FONT_ATLAS_512 As String = "/font_512.png"
                    Dim image_ As Image = Image.createImageFromInputStream(ResourceUtil.getInstance().getResourceAsStream(FONT_ATLAS_512))
                    image_.setName(canvasStrings_.f_FONT_ATLAS)
                    Me.f_fontImage = CType(Me.f_preResourceImageUtil.encapsulate(image_), OpenGLESImage)
                End If
                Return Me.f_fontImage
            Else
                Return Me.f_fontImage
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.putOE(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_EXCEPTION, e)
            Throw JR.toThrow(New JRuntimeException())
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub saveFontAtlasAsFile()
        Dim image_ As Image = Me.getFontBitmap(Nothing, Me.f_cellSize, BasicColorFactory.getInstance().f_WHITE)
        Dim imageLoader_ As ImageLoader = New ImageLoader()
        Dim width As Integer = image_.getWidth()
        Dim height As Integer = image_.getHeight()
        Dim pixels As Integer() = New Integer((width * height) - 1) {}
        image_.getRGB(pixels, 0, width, 0, 0, width, height)
        Dim imageData_ As ImageData = New ImageData(width, height, 32, New PaletteData(&HFF0000, &HFF00, &HFF))
        If True Then
        Dim index As Integer = 0
        Do While index < pixels.Length
            pixels(index) = pixels(index) And &HFFFFFF
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        If True Then
        Dim row As Integer = 0
        Do While row < height
            imageData_.setPixels(0, row, width, pixels, row * width)
        jcontinue2:
            row += 1
        Loop
        End If
        jbreak2:
        imageData_.f_transparentPixel = imageData_.getPixel(0, 0)
        imageLoader_.f_data = New ImageData() {imageData_}
        imageLoader_.save(JR.str(CommonSeps.getInstance().f_PERIOD) & JR.str(CanvasStrings.getInstance().f_FONT_ATLAS), SWT.f_IMAGE_PNG)
        End Sub
    

        Public Overridable Overloads Function getFontBitmap(ByVal filename As String, ByVal cellSize As Integer, ByVal basicColor_ As BasicColor) As Image
        Dim cellsPerRow2 As Integer = Me.f_CELLS_PER_ROW * 2
        Dim cellsPerRow3 As Integer = Me.f_CELLS_PER_ROW * 3
        Dim cellsPerRow4 As Integer = Me.f_CELLS_PER_ROW * 4
        Dim cellsPerRow5 As Integer = Me.f_CELLS_PER_ROW * 5
        Dim cellsPerRow6 As Integer = Me.f_CELLS_PER_ROW * 6
        Dim cellsPerRow7 As Integer = Me.f_CELLS_PER_ROW * 7
        Dim image_ As Image = Image.createImageWH(Me.f_textureSize, Me.f_textureSize)
        Dim graphics_ As Graphics = image_.getGraphics()
        graphics_.setColor(basicColor_.intValue())
        Dim biggestHeight As Integer = 0
        Dim bounds As Rectangle = New Rectangle(PointFactory.getInstance().createXY(0, 0), cellSize, cellSize)
        Dim x As Integer = 0
        Dim y As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_size
            Me.f_characterArray(0) = Me.f_pattern.charAt(index)
            Me.f__characterWidth(index) = bounds.getMaxX()
            If (bounds.getMaxY() - bounds.getPoint().getX()) > biggestHeight Then
            biggestHeight = bounds.getMaxY() - bounds.getPoint().getX()
            End If
            x = (index Mod Me.f_CELLS_PER_ROW) * cellSize
            x = x + (cellSize >> 1)
            x = x - (Me.f__characterWidth(index) >> 1)
            y = -((cellSize >> 1))
            If index >= Me.f_CELLS_PER_ROW Then
            y = y + cellSize
            End If
            If index >= cellsPerRow2 Then
            y = y + cellSize
            End If
            If index >= cellsPerRow3 Then
            y = y + cellSize
            End If
            If index >= cellsPerRow4 Then
            y = y + cellSize
            End If
            If index >= cellsPerRow5 Then
            y = y + cellSize
            End If
            If index >= cellsPerRow6 Then
            y = y + cellSize
            End If
            If index >= cellsPerRow7 Then
            y = y + cellSize
            End If
            y = y + cellSize
            y = y - (cellSize >> 2)
            graphics_.drawChar(Me.f_characterArray(0), x, y, 0)
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return image_
        End Function
    

        Public Overridable Overloads Function getFontWidths(ByVal filename As String, ByVal fontSize As Integer) As Integer()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_size
            Me.f_characterArray(0) = Me.f_pattern.charAt(index)
            If Me.f_characterArray(0) = " "c Then
                Me.f__characterWidth(index) = (fontSize \ 4)
            Else
                Dim shortPatternIndex As Integer = JString.indexOf(Me.f_shortPattern, Me.f_characterArray(0))
                Dim w As Integer = (JR.d2i((Me.f_widthFloatArray(shortPatternIndex) / 75))) + 19
                Me.f__characterWidth(index) = w
                If (Me.f_characterArray(0) = "."c) OrElse (Me.f_characterArray(0) = "1"c) Then
                Me.f__characterWidth(index) = Me.f__characterWidth(index) + 4
                End If
                If (Me.f_characterArray(0) >= "a"c) AndAlso (Me.f_characterArray(0) < "k"c) Then
                Me.f__characterWidth(index) = Me.f__characterWidth(index) - 2
                End If
                If (Me.f_characterArray(0) >= "k"c) AndAlso (Me.f_characterArray(0) < "v"c) Then
                Me.f__characterWidth(index) = Me.f__characterWidth(index) - 4
                End If
                If (Me.f_characterArray(0) >= "v"c) AndAlso (Me.f_characterArray(0) < "z"c) Then
                Me.f__characterWidth(index) = Me.f__characterWidth(index) - 8
                End If
                If Me.f_characterArray(0) = "D"c Then
                Me.f__characterWidth(index) = Me.f__characterWidth(index) - 4
                End If
                If (Me.f_characterArray(0) >= "A"c) AndAlso (Me.f_characterArray(0) <= "Z"c) Then
                Me.f__characterWidth(index) = Me.f__characterWidth(index) - 2
                End If
            End If
            Me.f__characterWidth(index) = CInt((Me.f__characterWidth(index) * Me.f_widthScale))
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return Me.f__characterWidth
        End Function
    End Class

End Namespace

