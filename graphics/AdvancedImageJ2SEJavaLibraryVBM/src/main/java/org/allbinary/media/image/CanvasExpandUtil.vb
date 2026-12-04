' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class CanvasExpandUtil
        Public f_logUtil As LogUtil
        Public f_stringUtil As StringUtil
        Public Shared f_instance As CanvasExpandUtil

        Shared Sub New()
            CanvasExpandUtil.f_instance = New CanvasExpandUtil()
        End Sub

        Public Sub New()
            Me.jfields_CanvasExpandUtil()
        End Sub

        Private Sub jfields_CanvasExpandUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_stringUtil = StringUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As CanvasExpandUtil
        Return CanvasExpandUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub process(ByVal imageProcessorInput_ As ImageProcessorInput, ByVal increaseX As Integer, ByVal increaseY As Integer, ByVal visitor As ImageProcessedVisitor)
        Dim imageUtil_ As ImageUtil = ImageUtil.getInstance()
        Dim bufferedImageArray As BufferedImage() = imageProcessorInput_.getBufferedImageArray()
        Dim subBufferedImageArray As BufferedImage() = New BufferedImage((bufferedImageArray.Length) - 1) {}
        Dim size As Integer = bufferedImageArray.Length
        Dim bufferedImage As BufferedImage = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            bufferedImage = bufferedImageArray(index)
            subBufferedImageArray(index) = imageUtil_.createBufferedImage(bufferedImage, bufferedImage.getWidth() + increaseX, bufferedImage.getHeight() + increaseY, False)
            visitor.visit(subBufferedImageArray(index), Me.f_stringUtil.f_EMPTY_STRING, index)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

