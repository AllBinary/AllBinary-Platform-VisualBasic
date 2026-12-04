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

    Public Class ImagesRatioUtil
        Public f_logUtil As LogUtil
        Public f_imageUtil As ImageUtil
        Public Shared f_instance As ImagesRatioUtil

        Shared Sub New()
            ImagesRatioUtil.f_instance = New ImagesRatioUtil()
        End Sub

        Private Sub jfields_ImagesRatioUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_imageUtil = ImageUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ImagesRatioUtil
        Return ImagesRatioUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ImagesRatioUtil()
        End Sub
    

        Public Overridable Overloads Function isEqual(ByVal bufferedImageArray As BufferedImage(), ByVal totalImages As Integer) As Boolean
        Dim [end] As Integer = totalImages
        If bufferedImageArray.Length < totalImages Then
        [end] = bufferedImageArray.Length
        End If
        Dim ratio As Double = ((CDbl(bufferedImageArray(0).getWidth())) / bufferedImageArray(0).getHeight())
        If True Then
        Dim index As Integer = 1
        Do While index < [end]
            If ratio <> ((CDbl(bufferedImageArray(index).getWidth())) / bufferedImageArray(index).getHeight()) Then
                Return False
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return True
        End Function
    

        Public Overridable Overloads Function getAverage(ByVal bufferedImageArray As BufferedImage(), ByVal totalImages As Integer) As Double
        Dim ratio As Double = 0
        Dim [end] As Integer = totalImages
        If bufferedImageArray.Length < totalImages Then
        [end] = bufferedImageArray.Length
        End If
        If True Then
        Dim index As Integer = 0
        Do While index < [end]
            ratio = ratio + ((CDbl(bufferedImageArray(index).getWidth())) / bufferedImageArray(index).getHeight())
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return ((ratio) / [end])
        End Function
    

        Public Overridable Overloads Function fudge(ByVal bufferedImage As BufferedImage, ByVal ratio As Double) As BufferedImage
        Dim imageRatio As Double = ((CDbl(bufferedImage.getWidth())) / bufferedImage.getHeight())
        Dim point_ As Point = New Point()
        Dim newHeight As Integer = bufferedImage.getHeight()
        Dim newWidth As Integer = bufferedImage.getWidth()
        If ratio > imageRatio Then
            newWidth = JR.d2i(((CDbl(bufferedImage.getHeight())) * ratio))
            point_.f_x = (newWidth - bufferedImage.getWidth()) \ 2
        Else
            newHeight = JR.d2i(((CDbl(bufferedImage.getWidth())) / ratio))
            point_.f_y = (newHeight - bufferedImage.getHeight()) \ 2
        End If
        Dim commonLabels_ As CommonLabels = CommonLabels.getInstance()
        Me.f_logUtil.putF(JR.str(commonLabels_.f_WIDTH_LABEL) & JR.str(bufferedImage.getWidth()) & " newWidth: " & JR.str(newWidth) & JR.str(commonLabels_.f_HEIGHT_LABEL) & JR.str(bufferedImage.getHeight()) & " newHeight: " & JR.str(newHeight) & " needed ratio: " & JR.str(((CDbl(newWidth)) / newHeight)), Me, "fudge")
        Dim newBufferedImage As BufferedImage = Me.f_imageUtil.create(newWidth, newHeight)
        Dim g As Graphics2D = newBufferedImage.createGraphics()
        If point_.f_x > 0 Then
            Dim firstColumnBufferedImage As BufferedImage = bufferedImage.getSubimage(0, 0, 1, bufferedImage.getHeight())
            Dim lastColumnBufferedImage As BufferedImage = bufferedImage.getSubimage(bufferedImage.getWidth() - 1, 0, 1, bufferedImage.getHeight())
            Me.f_logUtil.putF("Draw some columns to fill in gap", Me, "fudge")
            If True Then
            Dim index As Integer = 0
            Do While index < point_.f_x
                g.drawImage(firstColumnBufferedImage, index, 0, Nothing)
                g.drawImage(lastColumnBufferedImage, newWidth - index, 0, Nothing)
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
        End If
        If point_.f_y > 0 Then
            Dim firstRowBufferedImage As BufferedImage = bufferedImage.getSubimage(0, 0, bufferedImage.getWidth(), 1)
            Dim lastRowBufferedImage As BufferedImage = bufferedImage.getSubimage(0, bufferedImage.getHeight() - 1, bufferedImage.getWidth(), 1)
            Me.f_logUtil.putF("Draw some rows to fill in gap", Me, "fudge")
            If True Then
            Dim index As Integer = 0
            Do While index < point_.f_y
                g.drawImage(firstRowBufferedImage, 0, index, Nothing)
                g.drawImage(lastRowBufferedImage, 0, newHeight - index, Nothing)
            jcontinue4:
                index += 1
            Loop
            End If
            jbreak4:
        End If
        g.drawImage(bufferedImage, point_.f_x, point_.f_y, bufferedImage.getWidth(), bufferedImage.getHeight(), Nothing)
        Return newBufferedImage
        End Function
    

        Public Overridable Overloads Function fudge(ByVal bufferedImageArray As BufferedImage(), ByVal totalImages As Integer, ByVal ratio As Double) As BufferedImage()
        Dim [end] As Integer = totalImages
        If bufferedImageArray.Length < totalImages Then
        [end] = bufferedImageArray.Length
        End If
        Dim fudgedBufferedImageArray As BufferedImage() = New BufferedImage(([end]) - 1) {}
        If True Then
        Dim index As Integer = 0
        Do While index < [end]
            fudgedBufferedImageArray(index) = Me.fudge(bufferedImageArray(index), ratio)
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        Return fudgedBufferedImageArray
        End Function
    End Class

End Namespace

