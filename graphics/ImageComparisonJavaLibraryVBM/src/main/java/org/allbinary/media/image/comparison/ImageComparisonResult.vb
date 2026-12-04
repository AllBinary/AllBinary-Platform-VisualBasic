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

    Public Class ImageComparisonResult
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_bufferedImages As BufferedImage()
        Public f_name As String
        Public f_isSameHeight As Boolean
        Public f_isSameWidth As Boolean
        Public f_imageHeight As Integer
        Public f_imageWidth As Integer
        Public f_nonMatchingPixelVector As BasicArrayList
        Public f_frameOne As Object
        Public f_frameTwo As Object
        Public f_pixelsThatMatch As Integer
        Public f_pixelsIgnored As Integer
        Public f_tolerance As Integer
        Public f_matchingPercent As Single

        Private Sub jfields_ImageComparisonResult()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_bufferedImages = New BufferedImage((2) - 1) {}
            Me.f_matchingPercent = -1
        End Sub
    

        Public Sub New(ByVal name As String, ByVal bufferedImage As BufferedImage, ByVal bufferedImage2 As BufferedImage, ByVal frameOne As Object, ByVal frameTwo As Object, ByVal tolerance As Integer)
            Me.jfields_ImageComparisonResult()
        Me.f_name = name
        Me.f_nonMatchingPixelVector = New BasicArrayListD()
        Me.f_bufferedImages(0) = bufferedImage
        Me.f_bufferedImages(1) = bufferedImage2
        Me.f_frameOne = frameOne
        Me.f_frameTwo = frameTwo
        Me.setTolerance(0)
        Dim imageHeight As Integer = bufferedImage.getHeight()
        Dim imageWidth As Integer = bufferedImage.getWidth()
        If bufferedImage.getHeight() <> bufferedImage2.getHeight() Then
            Me.f_isSameHeight = False
            If imageHeight > bufferedImage2.getHeight() Then
                imageHeight = bufferedImage2.getHeight()
            End If
        Else
            Me.f_isSameHeight = True
        End If
        If bufferedImage.getWidth() <> bufferedImage2.getWidth() Then
            Me.f_isSameWidth = False
            If imageWidth > bufferedImage2.getWidth() Then
                imageWidth = bufferedImage2.getWidth()
            End If
        Else
            Me.f_isSameWidth = True
        End If
        Me.f_imageWidth = imageWidth
        Me.f_imageHeight = imageHeight
        If (Not (Me.f_isSameWidth)) OrElse (Not (Me.f_isSameHeight)) Then
            Dim imageUtil_ As ImageUtil = ImageUtil.getInstance()
            Me.f_logUtil.putF("Images were not the same size? Most likely a resolution change.", Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Me.f_logUtil.putF("1: " & JR.str(imageUtil_.toString(bufferedImage)), Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Me.f_logUtil.putF("2: " & JR.str(imageUtil_.toString(bufferedImage2)), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Overridable Overloads Function getMatchingPercent() As Single
        If Me.f_matchingPercent = (-1) Then
            Me.f_matchingPercent = (CSng(Me.f_pixelsThatMatch)) / (Me.f_imageWidth * Me.f_imageHeight)
        End If
        Return Me.f_matchingPercent
        End Function
    

        Public Overridable Overloads Sub add(ByVal pixel As PixelDelta)
        Me.f_nonMatchingPixelVector.add(pixel)
        End Sub
    

        Public Overridable Overloads Function getNonMatchingPixelVector() As BasicArrayList
        Return Me.f_nonMatchingPixelVector
        End Function
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append("ImageComparisonInfo: ").append(Me.f_name).append(" Number Of Matching Pixels: ").appendint(Me.f_pixelsThatMatch).append(("" & ChrW(10) & "Number Of Non-Matching Pixels: ")).appendint(Me.getNonMatchingPixelVector().size()).append(("" & ChrW(10) & "Number Of Pixels Ignored: ")).appendint(Me.f_pixelsIgnored).append(("" & ChrW(10) & "Matching Percentage: ")).appendfloat(Me.getMatchingPercent()))
        End Function
    

        Public Overridable Overloads Function getBufferedImages() As BufferedImage()
        Return Me.f_bufferedImages
        End Function
    

        Public Overridable Overloads Function getTolerance() As Integer
        Return Me.f_tolerance
        End Function
    

        Public Overloads Sub setTolerance(ByVal tolerance As Integer)
        Me.f_tolerance = tolerance
        End Sub
    

        Public Overridable Overloads Function getFrameOne() As Object
        Return Me.f_frameOne
        End Function
    

        Public Overridable Overloads Function getFrameTwo() As Object
        Return Me.f_frameTwo
        End Function
    End Class

End Namespace

