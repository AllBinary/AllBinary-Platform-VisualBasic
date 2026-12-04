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

    Public Class ImageColorRangeResults
        Public f_colorRangeInterface As ColorRangeInterface
        Public f_matchingPixelsChecked As Long
        Public f_totalPixelsChecked As Long
    

        Public Sub New()
        Me.setColorRangeInterface(CType(New ColorRange(), ColorRangeInterface))
        End Sub
    

        Public Overridable Overloads Function getColorRangeInterface() As ColorRangeInterface
        Return Me.f_colorRangeInterface
        End Function
    

        Public Overridable Overloads Sub setColorRangeInterface(ByVal colorRangeInterface_ As ColorRangeInterface)
        Me.f_colorRangeInterface = colorRangeInterface_
        End Sub
    

        Public Overridable Overloads Function getMatchingPixelsChecked() As Long
        Return Me.f_matchingPixelsChecked
        End Function
    

        Public Overridable Overloads Sub setMatchingPixelsChecked(ByVal matchingPixelsChecked As Long)
        Me.f_matchingPixelsChecked = matchingPixelsChecked
        End Sub
    

        Public Overridable Overloads Sub addMatchingPixelsChecked()
        Me.f_matchingPixelsChecked += 1L
        End Sub
    

        Public Overridable Overloads Function getTotalPixelsChecked() As Long
        Return Me.f_totalPixelsChecked
        End Function
    

        Public Overridable Overloads Sub addTotalPixelsChecked()
        Me.f_totalPixelsChecked += 1L
        End Sub
    

        Public Overridable Overloads Sub setTotalPixelsChecked(ByVal totalPixelsChecked As Long)
        Me.f_totalPixelsChecked = totalPixelsChecked
        End Sub
    

        Public Overridable Overloads Function getPercent() As Single
        Return ((CSng(Me.getMatchingPixelsChecked())) / Me.getTotalPixelsChecked())
        End Function
    End Class

End Namespace

