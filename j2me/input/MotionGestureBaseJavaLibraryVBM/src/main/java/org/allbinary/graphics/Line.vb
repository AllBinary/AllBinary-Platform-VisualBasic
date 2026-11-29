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

    Public Class Line
        Public f_p1 As GPoint
        Public f_p2 As GPoint
        Public f_deltaX As Double
        Public f_deltaY As Double
    

        Public Sub New(ByVal p1 As GPoint, ByVal p2 As GPoint)
        Me.f_p1 = PointFactory.getInstance().f_ZERO_ZERO
        Me.f_p2 = Me.f_p1
        Me.setP1(p1)
        Me.setP2(p2)
        End Sub
    

        Public Overridable Overloads Function getGradient() As Double
        Return Me.getDeltaY() / Me.getDeltaX()
        End Function
    

        Public Overloads Sub update()
        Me.f_deltaX = (CDbl(Me.getP1().getX())) - Me.getP2().getX()
        Me.f_deltaY = (CDbl(Me.getP1().getY())) - Me.getP2().getY()
        End Sub
    

        Public Overridable Overloads Function getDeltaX() As Double
        Return Me.f_deltaX
        End Function
    

        Public Overridable Overloads Function getDeltaY() As Double
        Return Me.f_deltaY
        End Function
    

        Public Overridable Overloads Function getP1() As GPoint
        Return Me.f_p1
        End Function
    

        Public Overridable Overloads Function getP2() As GPoint
        Return Me.f_p2
        End Function
    

        Public Overridable Overloads Sub setP1(ByVal p1 As GPoint)
        Me.f_p1 = p1
        Me.update()
        End Sub
    

        Public Overridable Overloads Sub setP2(ByVal p2 As GPoint)
        Me.f_p2 = p2
        Me.update()
        End Sub
    End Class

End Namespace

