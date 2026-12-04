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

    Public Class CanvasTrimUtil
        Public f_logUtil As LogUtil
        Public f_stringUtil As StringUtil
        Public Shared f_instance As CanvasTrimUtil

        Shared Sub New()
            CanvasTrimUtil.f_instance = New CanvasTrimUtil()
        End Sub

        Public Sub New()
            Me.jfields_CanvasTrimUtil()
        End Sub

        Private Sub jfields_CanvasTrimUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_stringUtil = StringUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As CanvasTrimUtil
        Return CanvasTrimUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub process(ByVal imageProcessorInput_ As ImageProcessorInput, ByVal cutCanvasFromLeftReduction As Integer, ByVal cutCanvasFromTopReduction As Integer, ByVal cutCanvasFromRightReduction As Integer, ByVal cutCanvasFromBottomReduction As Integer, ByVal visitor As ImageProcessedVisitor)
        Dim bufferedImageArray As BufferedImage() = imageProcessorInput_.getBufferedImageArray()
        Dim subBufferedImageArray As BufferedImage() = New BufferedImage((bufferedImageArray.Length) - 1) {}
        Dim size As Integer = bufferedImageArray.Length
        Dim bufferedImage As BufferedImage = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            bufferedImage = bufferedImageArray(index)
            subBufferedImageArray(index) = bufferedImage.getSubimage(cutCanvasFromLeftReduction, cutCanvasFromTopReduction, (bufferedImage.getWidth() - cutCanvasFromLeftReduction) - cutCanvasFromRightReduction, (bufferedImage.getHeight() - cutCanvasFromTopReduction) - cutCanvasFromBottomReduction)
            visitor.visit(subBufferedImageArray(index), Me.f_stringUtil.f_EMPTY_STRING, index)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

