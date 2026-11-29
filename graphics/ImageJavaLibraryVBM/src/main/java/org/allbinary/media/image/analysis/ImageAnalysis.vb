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
    

        Public Overridable Overloads Function process(ByVal bufferedImageArray As BufferedImage(), ByVal colorRangeInterface As ColorRangeInterface) As ImageAnalysisResults()
        Dim commonStrings As CommonStrings = CommonStrings.getInstance()
        Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_START) & JR.str(JR.toString(colorRangeInterface)), Me, commonStrings.f_PROCESS)
        Dim imageAnalysisResultsArray As ImageAnalysisResults() = New ImageAnalysisResults((bufferedImageArray.Length) - 1) {}
        If True Then
        Dim index As Integer = 0
        Do While index < bufferedImageArray.Length
            imageAnalysisResultsArray(index) = ImageAnalysis.process(bufferedImageArray(index), colorRangeInterface)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return imageAnalysisResultsArray
        End Function
    

        Public Shared Overloads Function process(ByVal bufferedImage As BufferedImage, ByVal colorRangeInterface As ColorRangeInterface) As ImageAnalysisResults
        Dim imageAnalysisResults As ImageAnalysisResults = New ImageAnalysisResults()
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
                Dim colorCacheable As ColorCacheable = CType(ColorCacheFactory.getInstance().[get](keyInteger), ColorCacheable)
                Dim color As Color = colorCacheable.getColor()
                ImageAnalysis.processColorRangeResults(imageAnalysisResults, colorRangeInterface, color)
                ImageAnalysis.processImageColorResults(imageAnalysisResults.getImageColorResults(), colorRangeInterface, color)
                redTotal = redTotal + color.getRed()
                greenTotal = greenTotal + color.getGreen()
                blueTotal = blueTotal + color.getBlue()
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
        Dim totalPixels As Long = imageAnalysisResults.getImageColorRangeResults().getTotalPixelsChecked()
        Dim colorAverage As ColorAverage = imageAnalysisResults.getImageColorResults().getColorAverage()
        colorAverage.setAvgRed((CSng(redTotal)) / totalPixels)
        colorAverage.setAvgGreen((CSng(greenTotal)) / totalPixels)
        colorAverage.setAvgBlue((CSng(blueTotal)) / totalPixels)
        Return imageAnalysisResults
        End Function
    

        Public Shared Overloads Sub processColorRangeResults(ByVal imageAnalysisResults As ImageAnalysisResults, ByVal colorRangeInterface As ColorRangeInterface, ByVal color As Color)
        If colorRangeInterface.isInRange(color) Then
            imageAnalysisResults.getImageColorRangeResults().addMatchingPixelsChecked()
        Else
        End If
        imageAnalysisResults.getImageColorRangeResults().addTotalPixelsChecked()
        End Sub
    

        Public Shared Overloads Sub processImageColorResults(ByVal imageColorResults As ImageColorResults, ByVal colorRangeInterface As ColorRangeInterface, ByVal color As Color)
        If color.getRed() < imageColorResults.getColorRange().getMinRed() Then
            imageColorResults.getColorRange().setMinRed(color.getRed())
        End If
        If color.getGreen() < imageColorResults.getColorRange().getMinGreen() Then
            imageColorResults.getColorRange().setMinGreen(color.getGreen())
        End If
        If color.getBlue() < imageColorResults.getColorRange().getMinBlue() Then
            imageColorResults.getColorRange().setMinBlue(color.getBlue())
        End If
        If color.getRed() > imageColorResults.getColorRange().getMaxRed() Then
            imageColorResults.getColorRange().setMaxRed(color.getRed())
        End If
        If color.getGreen() > imageColorResults.getColorRange().getMaxGreen() Then
            imageColorResults.getColorRange().setMaxGreen(color.getGreen())
        End If
        If color.getBlue() > imageColorResults.getColorRange().getMaxBlue() Then
            imageColorResults.getColorRange().setMaxBlue(color.getBlue())
        End If
        End Sub
    End Class

End Namespace

