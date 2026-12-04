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

    Public Class GameLayerUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function isOnScreen(ByVal layer_ As AllBinaryLayer) As Boolean
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Dim viewPosition As ViewPositionBase = layer_.getViewPosition()
        Return GameLayerUtil.isInside(viewPosition.getX(), viewPosition.getY(), viewPosition.getX2(), viewPosition.getY2(), 0, 0, displayInfo.getLastWidth(), displayInfo.getLastHeight())
        End Function
    

        Public Shared Overloads Function isInside(ByVal rectX1 As Integer, ByVal rectY1 As Integer, ByVal rectX2 As Integer, ByVal rectY2 As Integer, ByVal rect2X1 As Integer, ByVal rect2Y1 As Integer, ByVal rect2X2 As Integer, ByVal rect2Y2 As Integer) As Boolean
        If (((rectX1 > rect2X1) AndAlso (rectX2 < rect2X2)) AndAlso (rectY1 > rect2Y1)) AndAlso (rectY2 < rect2Y2) Then
            Return True
        Else
            Return False
        End If
        End Function
    End Class

End Namespace

