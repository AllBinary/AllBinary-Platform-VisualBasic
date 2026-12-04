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

    Public Class ImageAnalysisResults
        Public f_imageColorRangeResults As ImageColorRangeResults
        Public f_imageColorResults As ImageColorResults
        Public f_averageAmbientLevel As Single
    

        Public Sub New()
        Me.f_imageColorRangeResults = New ImageColorRangeResults()
        Me.f_imageColorResults = New ImageColorResults()
        End Sub
    

        Public Overridable Overloads Function getImageColorRangeResults() As ImageColorRangeResults
        Return Me.f_imageColorRangeResults
        End Function
    

        Public Overridable Overloads Sub setImageColorRangeResults(ByVal imageColorRangeResults_ As ImageColorRangeResults)
        Me.f_imageColorRangeResults = imageColorRangeResults_
        End Sub
    

        Public Overridable Overloads Function getAverageAmbientLevel() As Single
        Return Me.f_averageAmbientLevel
        End Function
    

        Public Overridable Overloads Sub setAverageAmbientLevel(ByVal averageAmbientLevel As Single)
        Me.f_averageAmbientLevel = averageAmbientLevel
        End Sub
    

        Public Overridable Overloads Function getImageColorResults() As ImageColorResults
        Return Me.f_imageColorResults
        End Function
    

        Public Overridable Overloads Sub setImageColorResults(ByVal imageColorResults_ As ImageColorResults)
        Me.f_imageColorResults = imageColorResults_
        End Sub
    End Class

End Namespace

