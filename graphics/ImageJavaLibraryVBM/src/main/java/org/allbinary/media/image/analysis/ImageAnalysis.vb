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

    Public Class ImageAnalysis
        Public f_logUtil As LogUtil
        Public Shared f_instance As ImageAnalysis

        Shared Sub New()
            ImageAnalysis.f_instance = New ImageAnalysis()
        End Sub

        Private Sub jfields_ImageAnalysis()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageAnalysis
        Return ImageAnalysis.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ImageAnalysis()
        End Sub
    

        Public Overridable Overloads Function process(ByVal bufferedImageArray As BufferedImage(), ByVal colorRangeInterface_ As ColorRangeInterface) As ImageAnalysisResults()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_START) & JR.str(JR.toString(colorRangeInterface_)), Me, commonStrings_.f_PROCESS)
        Dim imageAnalysisResultsArray As ImageAnalysisResults() = New ImageAnalysisResults((bufferedImageArray.Length) - 1) {}
        If True Then
        Dim index As Integer = 0
        Do While index < bufferedImageArray.Length
            imageAnalysisResultsArray(index) = ImageAnalysis.process(bufferedImageArray(index), colorRangeInterface_)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return imageAnalysisResultsArray
        End Function
    

        Public Shared Overloads Function process(ByVal bufferedImage As BufferedImage, ByVal colorRangeInterface_ As ColorRangeInterface) As ImageAnalysisResults
        Dim imageAnalysisResults_ As ImageAnalysisResults = New ImageAnalysisResults()
        Dim redTotal As Long = 0
        Dim greenTotal As Long = 0
        Dim blueTotal As Long = 0
        If True Then
        Dim indexY As Integer = 0
        Do While indexY < bufferedImage.getHeight()
            If True Then
            Dim indexX As Integer = 0
            Do While indexX < bufferedImage.getWidth()
                Dim keyInteger As Object = JInteger.valueOf(bufferedImage.getRGB(indexX, indexY))
                Dim colorCacheable_ As ColorCacheable = CType(ColorCacheFactory.getInstance().[get](keyInteger), ColorCacheable)
                Dim color_ As Color = colorCacheable_.getColor()
                ImageAnalysis.processColorRangeResults(imageAnalysisResults_, colorRangeInterface_, color_)
                ImageAnalysis.processImageColorResults(imageAnalysisResults_.getImageColorResults(), colorRangeInterface_, color_)
                redTotal = redTotal + color_.getRed()
                greenTotal = greenTotal + color_.getGreen()
                blueTotal = blueTotal + color_.getBlue()
            jcontinue3:
                indexX += 1
            Loop
            End If
            jbreak3:
        jcontinue2:
            indexY += 1
        Loop
        End If
        jbreak2:
        Dim totalPixels As Long = imageAnalysisResults_.getImageColorRangeResults().getTotalPixelsChecked()
        Dim colorAverage_ As ColorAverage = imageAnalysisResults_.getImageColorResults().getColorAverage()
        colorAverage_.setAvgRed((CSng(redTotal)) / totalPixels)
        colorAverage_.setAvgGreen((CSng(greenTotal)) / totalPixels)
        colorAverage_.setAvgBlue((CSng(blueTotal)) / totalPixels)
        Return imageAnalysisResults_
        End Function
    

        Public Shared Overloads Sub processColorRangeResults(ByVal imageAnalysisResults_ As ImageAnalysisResults, ByVal colorRangeInterface_ As ColorRangeInterface, ByVal color_ As Color)
        If colorRangeInterface_.isInRange(color_) Then
            imageAnalysisResults_.getImageColorRangeResults().addMatchingPixelsChecked()
        Else
        End If
        imageAnalysisResults_.getImageColorRangeResults().addTotalPixelsChecked()
        End Sub
    

        Public Shared Overloads Sub processImageColorResults(ByVal imageColorResults_ As ImageColorResults, ByVal colorRangeInterface_ As ColorRangeInterface, ByVal color_ As Color)
        If color_.getRed() < imageColorResults_.getColorRange().getMinRed() Then
            imageColorResults_.getColorRange().setMinRed(color_.getRed())
        End If
        If color_.getGreen() < imageColorResults_.getColorRange().getMinGreen() Then
            imageColorResults_.getColorRange().setMinGreen(color_.getGreen())
        End If
        If color_.getBlue() < imageColorResults_.getColorRange().getMinBlue() Then
            imageColorResults_.getColorRange().setMinBlue(color_.getBlue())
        End If
        If color_.getRed() > imageColorResults_.getColorRange().getMaxRed() Then
            imageColorResults_.getColorRange().setMaxRed(color_.getRed())
        End If
        If color_.getGreen() > imageColorResults_.getColorRange().getMaxGreen() Then
            imageColorResults_.getColorRange().setMaxGreen(color_.getGreen())
        End If
        If color_.getBlue() > imageColorResults_.getColorRange().getMaxBlue() Then
            imageColorResults_.getColorRange().setMaxBlue(color_.getBlue())
        End If
        End Sub
    End Class

End Namespace

