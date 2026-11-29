' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class AnalogLocationInput
        Public f_playerId As Integer
        Public f_customGPoint As CustomGPoint
        Public f_rz As Integer
        Public f_rightTrigger As Integer
        Public f_leftTrigger As Integer
        Public Shared f_NULL_ANALOG_LOCATION_INPUT As AnalogLocationInput

        Shared Sub New()
            AnalogLocationInput.f_NULL_ANALOG_LOCATION_INPUT = New AnalogLocationInput(-1)
        End Sub
    

        Public Sub New(ByVal playerId As Integer)
        Me.f_playerId = playerId
        Me.f_customGPoint = New CustomGPoint(0, 0, 0)
        End Sub
    

        Public Overridable Overloads Function getPlayerId() As Integer
        Return Me.f_playerId
        End Function
    

        Public Overridable Overloads Function getCustomGPoint() As CustomGPoint
        Return Me.f_customGPoint
        End Function
    

        Public Overridable Overloads Function getRz() As Integer
        Return Me.f_rz
        End Function
    

        Public Overridable Overloads Sub setRz(ByVal rz As Integer)
        Me.f_rz = rz
        End Sub
    

        Public Overridable Overloads Function getRightTrigger() As Integer
        Return Me.f_rightTrigger
        End Function
    

        Public Overridable Overloads Sub setRightTrigger(ByVal rightTrigger As Integer)
        Me.f_rightTrigger = rightTrigger
        End Sub
    

        Public Overridable Overloads Function getLeftTrigger() As Integer
        Return Me.f_leftTrigger
        End Function
    

        Public Overridable Overloads Sub setLeftTrigger(ByVal leftTrigger As Integer)
        Me.f_leftTrigger = leftTrigger
        End Sub
    End Class

End Namespace

