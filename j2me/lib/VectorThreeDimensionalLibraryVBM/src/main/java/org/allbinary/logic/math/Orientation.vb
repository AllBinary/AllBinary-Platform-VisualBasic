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

    Public Class Orientation
        Public f_yaw As BasicDecimal
        Public f_pitch As BasicDecimal
        Public f_roll As BasicDecimal
        Public Shared f_NONE As Orientation
        Public Shared f_SINGLETON As Orientation

        Shared Sub New()
            Orientation.f_NONE = New Orientation(0, 0, 0)
            Orientation.f_SINGLETON = New Orientation(0, 0, 0)
        End Sub

        Private Sub jfields_Orientation()
            Me.f_yaw = New BasicDecimal(0)
            Me.f_pitch = New BasicDecimal(0)
            Me.f_roll = New BasicDecimal(0)
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal yaw As Integer, ByVal pitch As Integer, ByVal roll As Integer) As Orientation
        Orientation.f_SINGLETON.f_yaw.setint(yaw)
        Orientation.f_SINGLETON.f_pitch.setint(pitch)
        Orientation.f_SINGLETON.f_roll.setint(roll)
        Return Orientation.f_SINGLETON
        End Function
    

        Public Sub New(ByVal yaw As Integer, ByVal pitch As Integer, ByVal roll As Integer)
            Me.jfields_Orientation()
        Me.f_yaw.setint(yaw)
        Me.f_pitch.setint(pitch)
        Me.f_roll.setint(roll)
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Y: ")
        stringBuffer.append(JR.toString(Me.f_yaw))
        stringBuffer.append(" P: ")
        stringBuffer.append(JR.toString(Me.f_pitch))
        stringBuffer.append(" R: ")
        stringBuffer.append(JR.toString(Me.f_roll))
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

