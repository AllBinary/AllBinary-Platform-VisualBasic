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

    Public Class ImageColorResults
        Public f_colorRange As ColorRange
        Public f_colorAverage As ColorAverage
    

        Public Sub New()
        Me.setColorRange(New ColorRange())
        Me.getColorRange().setMaxRed(-1)
        Me.getColorRange().setMaxGreen(-1)
        Me.getColorRange().setMaxBlue(-1)
        Me.getColorRange().setMinRed(256)
        Me.getColorRange().setMinGreen(256)
        Me.getColorRange().setMinBlue(256)
        Me.setColorAverage(New ColorAverage())
        End Sub
    

        Public Overridable Overloads Function getColorRange() As ColorRange
        Return Me.f_colorRange
        End Function
    

        Public Overridable Overloads Sub setColorRange(ByVal colorRange_ As ColorRange)
        Me.f_colorRange = colorRange_
        End Sub
    

        Public Overridable Overloads Function getColorAverage() As ColorAverage
        Return Me.f_colorAverage
        End Function
    

        Public Overridable Overloads Sub setColorAverage(ByVal colorAverage_ As ColorAverage)
        Me.f_colorAverage = colorAverage_
        End Sub
    End Class

End Namespace

