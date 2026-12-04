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

    Public Class ImageComparisonSearch
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_isSameHeight As Boolean
        Public f_isSameWidth As Boolean
        Public f_pixelsThatMatch As Integer
        Public f_pixelsIgnored As Integer
        Public f_imageHeight As Integer
        Public f_imageWidth As Integer
        Public f_tolerance As Integer
        Public f_nonMatchingPixelVector As BasicArrayList
        Public f_bufferedImages As BufferedImage()
        Public f_matchingPercent As Single

        Private Sub jfields_ImageComparisonSearch()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_matchingPercent = -1
        End Sub
    

        Public Sub New(ByVal bufferedImage As BufferedImage, ByVal bufferedImage2 As BufferedImage, ByVal tolerance As Integer)
            Me.jfields_ImageComparisonSearch()
        Me.f_nonMatchingPixelVector = New BasicArrayListD()
        Me.setBufferedImages(New BufferedImage((2) - 1) {})
        Me.getBufferedImages()(0) = bufferedImage
        Me.getBufferedImages()(1) = bufferedImage2
        Me.f_imageHeight = bufferedImage.getHeight()
        Me.f_imageWidth = bufferedImage.getWidth()
        If bufferedImage.getHeight() <> bufferedImage2.getHeight() Then
            Me.f_isSameHeight = False
            If Me.f_imageHeight > bufferedImage2.getHeight() Then
                Me.f_imageHeight = bufferedImage2.getHeight()
            End If
        Else
            Me.f_isSameHeight = True
        End If
        If bufferedImage.getWidth() <> bufferedImage2.getWidth() Then
            Me.f_isSameWidth = False
            If Me.f_imageWidth > bufferedImage2.getWidth() Then
                Me.f_imageWidth = bufferedImage2.getWidth()
            End If
        Else
            Me.f_isSameWidth = True
        End If
        If (Not (Me.f_isSameWidth)) OrElse (Not (Me.f_isSameHeight)) Then
            Dim imageUtil_ As ImageUtil = ImageUtil.getInstance()
            Me.f_logUtil.putF("Images were not the same size? Most likely a resolution change.", Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Me.f_logUtil.putF("1: " & JR.str(imageUtil_.toString(bufferedImage)), Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Me.f_logUtil.putF("2: " & JR.str(imageUtil_.toString(bufferedImage2)), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Overloads Function getMatchingPercent() As Single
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
        Return "ImageComparisonInfo: " & " Number Of Matching Pixels: " & JR.str(Me.f_pixelsThatMatch) & JR.str(("" & ChrW(10) & "Number Of Non-Matching Pixels: ")) & JR.str(Me.getNonMatchingPixelVector().size()) & JR.str(("" & ChrW(10) & "Number Of Pixels Ignored: ")) & JR.str(Me.f_pixelsIgnored) & JR.str(("" & ChrW(10) & "Matching Percentage: ")) & JR.str(Me.getMatchingPercent())
        End Function
    

        Public Overridable Overloads Function getBufferedImages() As BufferedImage()
        Return Me.f_bufferedImages
        End Function
    

        Public Overloads Sub setBufferedImages(ByVal bufferedImages As BufferedImage())
        Me.f_bufferedImages = bufferedImages
        End Sub
    

        Public Overridable Overloads Function getTolerance() As Integer
        Return Me.f_tolerance
        End Function
    

        Public Overridable Overloads Sub setTolerance(ByVal tolerance As Integer)
        Me.f_tolerance = tolerance
        End Sub
    End Class

End Namespace

