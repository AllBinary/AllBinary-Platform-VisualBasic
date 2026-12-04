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

    Public Class GraphicsAnalysisUtil
        Public Const f_MAX As Integer = 122
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getNominator(ByVal bufferedImage As BufferedImage, ByVal min_x As Object, ByVal max_x As Object, ByVal y As Object) As Double
        If True Then
        Dim index As Integer = JR.intValue(max_x)
        Do While index > JR.intValue(min_x)
            Dim colorInteger As Object = JInteger.valueOf(bufferedImage.getRGB(index, JR.intValue(y)))
            Dim automaticCacheInterface_ As AutomaticCacheInterface = ColorCacheFactory.getInstance()
            Dim colorCacheable_ As ColorCacheable = CType(automaticCacheInterface_.[get](colorInteger), ColorCacheable)
            Dim color_ As Color = colorCacheable_.getColor()
            If ((color_.getRed() < GraphicsAnalysisUtil.f_MAX) AndAlso (color_.getGreen() < GraphicsAnalysisUtil.f_MAX)) AndAlso (color_.getBlue() < GraphicsAnalysisUtil.f_MAX) Then
            Else
                Return index - JR.intValue(min_x)
            End If
        jcontinue1:
            index = index - 1
        Loop
        End If
        jbreak1:
        Return 0
        End Function
    End Class

End Namespace

