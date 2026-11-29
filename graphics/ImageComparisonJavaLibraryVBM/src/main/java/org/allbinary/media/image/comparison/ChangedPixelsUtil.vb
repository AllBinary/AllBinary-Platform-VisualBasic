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

    Public Class ChangedPixelsUtil
        Public Const f_START_X As Integer = 0
        Public Const f_START_Y As Integer = 0
        Public Const f_OFFSET As Integer = 0
        Public Const f_SCAN_SIZE As Integer = 0
        Public Shared f_CLEAR_INT_ARRAY As Integer()

        Shared Sub New()
            ChangedPixelsUtil.f_CLEAR_INT_ARRAY = New Integer((1800 * 1600) - 1) {}
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function generateBufferedImageChacheables(ByVal imageComparisonInfo As ImageComparisonResult) As BufferedImageCacheable()
        Dim bufferedImageCacheables As BufferedImageCacheable() = Nothing
        Dim originalBufferedImage As BufferedImage = imageComparisonInfo.getBufferedImages()(0)
        bufferedImageCacheables = New BufferedImageCacheable((2) - 1) {}
        Dim bufferedImageInfo As BufferedImageInfo = BufferedImageInfoFactory.getInstance(imageComparisonInfo.f_imageWidth, imageComparisonInfo.f_imageHeight, originalBufferedImage.[getType]())
        Dim poolInterface As PoolInterface = BufferedImagePoolSingleton.getInstance()
        If True Then
        Dim index As Integer = 0
        Do While index < bufferedImageCacheables.Length
            Dim bufferedImageCacheable As BufferedImageCacheable = CType(poolInterface.remove(bufferedImageInfo), BufferedImageCacheable)
            bufferedImageCacheables(index) = bufferedImageCacheable
            bufferedImageCacheables(index).getBufferedImage().setRGB(ChangedPixelsUtil.f_START_X, ChangedPixelsUtil.f_START_Y, bufferedImageInfo.getWidth(), bufferedImageInfo.getHeight(), ChangedPixelsUtil.f_CLEAR_INT_ARRAY, ChangedPixelsUtil.f_OFFSET, ChangedPixelsUtil.f_SCAN_SIZE)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim vector As BasicArrayList = imageComparisonInfo.getNonMatchingPixelVector()
        Dim size As Integer = vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim pixelDelta As PixelDelta = CType(vector.[get](index), PixelDelta)
            If pixelDelta.getColorDelta() Is Nothing Then
                JSystem.f_out.print("ColorDelta")
                JSystem.[exit](0)
            End If
            bufferedImageCacheables(0).getBufferedImage().setRGB(pixelDelta.getPoint().getX(), pixelDelta.getPoint().getY(), pixelDelta.getColorDelta().getRgb1())
            bufferedImageCacheables(1).getBufferedImage().setRGB(pixelDelta.getPoint().getX(), pixelDelta.getPoint().getY(), pixelDelta.getColorDelta().getRgb2())
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return bufferedImageCacheables
        End Function
    End Class

End Namespace

