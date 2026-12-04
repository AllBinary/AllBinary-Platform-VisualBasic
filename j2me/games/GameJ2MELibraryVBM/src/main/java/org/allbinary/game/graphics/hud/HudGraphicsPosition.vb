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

    Public Class HudGraphicsPosition
        Public f_anchor As Integer
        Public f_point As GPoint
        Public Shared f_NULL_HUD_GRAPHICS_POSITION As HudGraphicsPosition

        Shared Sub New()
            HudGraphicsPosition.f_NULL_HUD_GRAPHICS_POSITION = New HudGraphicsPosition(PointFactory.getInstance().f_ZERO_ZERO, 9)
        End Sub

        Private Sub jfields_HudGraphicsPosition()
            Me.f_point = PointFactory.getInstance().f_ZERO_ZERO
        End Sub
    

        Public Sub New(ByVal point_ As GPoint, ByVal anchor As Integer)
            Me.jfields_HudGraphicsPosition()
        Me.setAnchor(anchor)
        Me.setPoint(point_)
        End Sub
    

        Public Overridable Overloads Function getAnchor() As Integer
        Return Me.f_anchor
        End Function
    

        Public Overloads Sub setAnchor(ByVal anchor As Integer)
        Me.f_anchor = anchor
        End Sub
    

        Public Overridable Overloads Function getPoint() As GPoint
        Return Me.f_point
        End Function
    

        Public Overridable Overloads Sub setPoint(ByVal point_ As GPoint)
        Me.f_point = point_
        End Sub
    End Class

End Namespace

