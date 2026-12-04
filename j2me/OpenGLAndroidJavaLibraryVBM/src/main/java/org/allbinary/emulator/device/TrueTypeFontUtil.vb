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
        Public f_logUtil As LogUtil
        Public f_preResourceImageUtil As PreResourceImageUtil
        Public f_realFontSize As Integer
        Public f_fontImage As OpenGLESImage
        Public Shared f_instance As TrueTypeFontUtil

        Shared Sub New()
            TrueTypeFontUtil.f_instance = New TrueTypeFontUtil()
        End Sub

        Private Sub jfields_TrueTypeFontUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_preResourceImageUtil = PreResourceImageUtil.getInstance()
            Me.f_realFontSize = 18
            Me.f_fontImage = OpenGLESImage.f_NULL_OPENGL_IMAGE
        End Sub
    

        Public Shared Overloads Function getInstance() As TrueTypeFontUtil
        Return TrueTypeFontUtil.f_instance
        End Function
    

        Public Sub New()
            MyBase.New(1)
            Me.jfields_TrueTypeFontUtil()
        
        End Sub
    

        Public Overridable Overloads Sub saveFontAtlasAsFile()
        Try
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Dim file_ As File = ResourceUtil.getInstance().getContext().getFilesDir()
            Dim path As String = JR.str(file_.getAbsolutePath()) & JR.str(CanvasStrings.getInstance().f_FONT_ATLAS)
            Me.f_logUtil.putF(path, Me, commonStrings_.f_CONSTRUCTOR)
            Dim fos As FileOutputStream = New FileOutputStream(path)
            Dim bitmap As Bitmap = (CType(Me.f_fontImage.f_openGLBitmap.getImage(), AndroidImageInterface)).getBitmap()
            bitmap.compress(Bitmap.f_CompressFormat.f_PNG, 100, fos)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.putOE(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_EXCEPTION, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getFontBitmapGL(ByVal gl_ As GL10, ByVal filename As String, ByVal cellSize As Integer, ByVal basicColor_ As BasicColor) As Image
        If JR.same(Me.f_fontImage, OpenGLESImage.f_NULL_OPENGL_IMAGE) Then
            Dim cellsPerRow2 As Integer = Me.f_CELLS_PER_ROW * 2
            Dim cellsPerRow3 As Integer = Me.f_CELLS_PER_ROW * 3
            Dim cellsPerRow4 As Integer = Me.f_CELLS_PER_ROW * 4
            Dim cellsPerRow5 As Integer = Me.f_CELLS_PER_ROW * 5
            Dim cellsPerRow6 As Integer = Me.f_CELLS_PER_ROW * 6
            Dim cellsPerRow7 As Integer = Me.f_CELLS_PER_ROW * 7
            Dim typeface As Typeface = Typeface.f_DEFAULT
            Dim textureSize As Integer = Me.getAsTextureSize(Me.f_CELLS_PER_ROW * cellSize)
            Dim bitmap As Bitmap = Bitmap.createBitmap(textureSize, textureSize, Bitmap.f_Config.f_ARGB_8888)
            Dim canvas_ As Canvas = New Canvas(bitmap)
            Dim paint As Paint = New Paint()
            paint.setTypeface(typeface)
            paint.setTextSize(CSng(Me.f_realFontSize))
            paint.setAlpha(CInt(basicColor_.f_alpha))
            paint.setColor(basicColor_.intValue())
            Dim biggestHeight As Integer = 0
            Dim bounds As Rect = New Rect()
            Dim x As Integer = 0
            Dim y As Integer = 0
            If True Then
            Dim index As Integer = 0
            Do While index < Me.f_size
                Me.f_characterArray(0) = JString.charAt(Me.f_pattern, index)
                paint.getTextBounds(Me.f_characterArray, 0, 1, bounds)
                Me.f__characterWidth(index) = bounds.f_right
                If (bounds.f_bottom - bounds.f_top) > biggestHeight Then
                    biggestHeight = bounds.f_bottom - bounds.f_top
                End If
                x = (index Mod Me.f_CELLS_PER_ROW) * cellSize
                x = x + (cellSize >> 1)
                x = x - (Me.f__characterWidth(index) >> 1)
                y = 0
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
                canvas_.drawText(Me.f_characterArray, 0, 1, (CSng(x)) - 3, (CSng(y)) - 6, paint)
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            canvas_.save()
            Dim image_ As Image = AndroidImmutableImage.create(bitmap)
            Me.f_fontImage = CType(Me.f_preResourceImageUtil.encapsulate(image_), OpenGLESImage)
            Return Me.f_fontImage
        Else
            Return Me.f_fontImage
        End If
        End Function
    

        Public Overridable Overloads Function getFontWidths(ByVal filename As String, ByVal fontSize As Integer) As Integer()
        Dim typeface As Typeface = Typeface.f_DEFAULT
        Dim paint As Paint = New Paint()
        paint.setTypeface(typeface)
        paint.setTextSize(CSng(fontSize))
        paint.setARGB(255, 255, 255, 255)
        Dim bounds As Rect = New Rect()
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_size
            Me.f_characterArray(0) = JString.charAt(Me.f_pattern, index)
            paint.getTextBounds(Me.f_characterArray, 0, 1, bounds)
            If index < Me.f_lastCapIndex Then
                If Me.f_characterArray(0) = "1"c Then
                    Me.f__characterWidth(index) = bounds.f_right + 3
                ElseIf ((((((Me.f_characterArray(0) = "J"c) OrElse (Me.f_characterArray(0) = "V"c)) OrElse (Me.f_characterArray(0) = "2"c)) OrElse (Me.f_characterArray(0) = "9"c)) OrElse (Me.f_characterArray(0) = "I"c)) OrElse (Me.f_characterArray(0) = "N"c)) OrElse (Me.f_characterArray(0) = "U"c) Then
                    Me.f__characterWidth(index) = bounds.f_right + 1
                ElseIf (((Me.f_characterArray(0) = "4"c) OrElse (Me.f_characterArray(0) = "C"c)) OrElse (Me.f_characterArray(0) = "E"c)) OrElse (Me.f_characterArray(0) = "O"c) Then
                    Me.f__characterWidth(index) = bounds.f_right - 2
                ElseIf (((((Me.f_characterArray(0) = "B"c) OrElse (Me.f_characterArray(0) = "D"c)) OrElse (Me.f_characterArray(0) = "G"c)) OrElse (Me.f_characterArray(0) = "H"c)) OrElse (Me.f_characterArray(0) = "T"c)) OrElse (Me.f_characterArray(0) = "W"c) Then
                    Me.f__characterWidth(index) = bounds.f_right - 3
                ElseIf ((Me.f_characterArray(0) = "A"c) OrElse (Me.f_characterArray(0) = "Q"c)) OrElse (Me.f_characterArray(0) = "R"c) Then
                    Me.f__characterWidth(index) = bounds.f_right - 5
                ElseIf Me.f_characterArray(0) = "M"c Then
                    Me.f__characterWidth(index) = bounds.f_right - 6
                ElseIf Me.f_characterArray(0) = "m"c Then
                    Me.f__characterWidth(index) = bounds.f_right - 8
                Else
                    Me.f__characterWidth(index) = bounds.f_right
                End If
            Else
                If Me.f_characterArray(0) = " "c Then
                    Me.f__characterWidth(index) = bounds.f_right + 10
                ElseIf (((((Me.f_characterArray(0) = "l"c) OrElse (Me.f_characterArray(0) = "i"c)) OrElse (Me.f_characterArray(0) = "j"c)) OrElse (Me.f_characterArray(0) = "."c)) OrElse (Me.f_characterArray(0) = "!"c)) OrElse (Me.f_characterArray(0) = "|"c) Then
                    Me.f__characterWidth(index) = bounds.f_right + 6
                ElseIf (((Me.f_characterArray(0) = "f"c) OrElse (Me.f_characterArray(0) = "t"c)) OrElse (Me.f_characterArray(0) = "u"c)) OrElse (Me.f_characterArray(0) = "v"c) Then
                    Me.f__characterWidth(index) = bounds.f_right + 1
                ElseIf Me.f_characterArray(0) = "r"c Then
                    Me.f__characterWidth(index) = bounds.f_right + 2
                ElseIf (((Me.f_characterArray(0) = "a"c) OrElse (Me.f_characterArray(0) = "b"c)) OrElse (Me.f_characterArray(0) = "g"c)) OrElse (Me.f_characterArray(0) = "u"c) Then
                    Me.f__characterWidth(index) = bounds.f_right - 1
                ElseIf (Me.f_characterArray(0) = "o"c) OrElse (Me.f_characterArray(0) = "e"c) Then
                    Me.f__characterWidth(index) = bounds.f_right - 2
                ElseIf Me.f_characterArray(0) = "m"c Then
                    Me.f__characterWidth(index) = bounds.f_right - 7
                Else
                    Me.f__characterWidth(index) = bounds.f_right
                End If
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Me.f__characterWidth(0) = (fontSize >> 1) - 2
        Return Me.f__characterWidth
        End Function
    End Class

End Namespace

