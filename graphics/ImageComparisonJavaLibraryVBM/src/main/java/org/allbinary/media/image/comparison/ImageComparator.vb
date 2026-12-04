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

    Public Class ImageComparator
        Public f_imageComparatorConstraintsInterface As ImageComparatorConstraintsInterface
    

        Public Sub New(ByVal imageComparatorConstraintsInterface_ As ImageComparatorConstraintsInterface)
        Me.f_imageComparatorConstraintsInterface = imageComparatorConstraintsInterface_
        End Sub
    

        Public Overloads Sub process(ByVal imageComparisonInfo As ImageComparisonResult, ByVal point_ As GPoint)
        Dim isCollsionWithAvoidRectangles As Boolean = Me.f_imageComparatorConstraintsInterface.isCollisionWithAvoidRectangles(point_)
        If Not (isCollsionWithAvoidRectangles) Then
            Dim rgb1 As Integer = imageComparisonInfo.getBufferedImages()(0).getRGB(point_.getX(), point_.getY())
            Dim rgb2 As Integer = imageComparisonInfo.getBufferedImages()(1).getRGB(point_.getX(), point_.getY())
            Dim automaticCacheInterface_ As AutomaticCacheInterface = ColorCacheFactory.getInstance()
            Dim colorInteger As Object = JInteger.valueOf(rgb1)
            Dim colorCacheable_ As ColorCacheable = CType(automaticCacheInterface_.[get](colorInteger), ColorCacheable)
            Dim color_ As Color = colorCacheable_.getColor()
            Dim colorInteger2 As Object = JInteger.valueOf(rgb2)
            Dim colorCacheable2 As ColorCacheable = CType(automaticCacheInterface_.[get](colorInteger), ColorCacheable)
            Dim color2 As Color = colorCacheable_.getColor()
            If Me.f_imageComparatorConstraintsInterface.isColorAllowed(0, point_, color_) OrElse Me.f_imageComparatorConstraintsInterface.isColorAllowed(1, point_, color2) Then
                If JMath.abs(rgb1 - rgb2) <= imageComparisonInfo.getTolerance() Then
                    imageComparisonInfo.f_pixelsThatMatch += 1
                Else
                    imageComparisonInfo.add(PixelDeltaFactory.getInstance(point_.getX(), point_.getY(), rgb1, rgb2))
                End If
            End If
        Else
            imageComparisonInfo.f_pixelsIgnored += 1
        End If
        End Sub
    

        Public Overridable Overloads Function compare(ByVal bufferedImage1 As BufferedImage, ByVal bufferedImage2 As BufferedImage, ByVal frameOne As Object, ByVal frameTwo As Object, ByVal tolerance As Integer) As ImageComparisonResult
        Return Me.compare(bufferedImage1, bufferedImage2, frameOne, frameTwo, tolerance, StringUtil.getInstance().f_EMPTY_STRING)
        End Function
    

        Public Overridable Overloads Function compare(ByVal bufferedImage1 As BufferedImage, ByVal bufferedImage2 As BufferedImage, ByVal frameOne As Object, ByVal frameTwo As Object, ByVal tolerance As Integer, ByVal name As String) As ImageComparisonResult
        If (bufferedImage1 Is Nothing) OrElse (bufferedImage2 Is Nothing) Then
            Throw JR.toThrow(New JException("Input images must not be null."))
        End If
        Dim imageComparisonInfo As ImageComparisonResult = New ImageComparisonResult(name, bufferedImage1, bufferedImage2, frameOne, frameTwo, tolerance)
        If True Then
        Dim indexY As Integer = 0
        Do While indexY < imageComparisonInfo.f_imageHeight
            If True Then
            Dim indexX As Integer = 0
            Do While indexX < imageComparisonInfo.f_imageWidth
                Me.process(imageComparisonInfo, PointFactory.getInstance().createXY(indexX, indexY))
                If imageComparisonInfo.getNonMatchingPixelVector().size() > Me.f_imageComparatorConstraintsInterface.getMaxNonMatchingPixelDeltas() Then
                    GoTo jbreak2
                End If
            jcontinue2:
                indexX += 1
            Loop
            End If
            jbreak2:
        jcontinue1:
            indexY += 1
        Loop
        End If
        jbreak1:
        Return imageComparisonInfo
        End Function
    End Class

End Namespace

