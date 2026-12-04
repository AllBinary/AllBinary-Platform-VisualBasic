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

    Public Class OscillateVelocityMovement
        Inherits BasicConstantVelocityMovement
        Public f_oscillateMin As Integer
        Public f_oscillateMax As Integer
        Public f_oscillate As Integer
        Public f_oscillatePositive As Boolean
    

        Public Sub New(ByVal speedBasicDecimal As BasicDecimal, ByVal oscillateMin As Integer, ByVal oscillateMax As Integer)
            MyBase.New(speedBasicDecimal, New VelocityProperties(CInt(speedBasicDecimal.getUnscaled()), CInt(speedBasicDecimal.getUnscaled())))
        
        Me.f_oscillateMin = oscillateMin
        Me.f_oscillateMax = oscillateMax
        End Sub
    

        Public Overloads Overrides Sub process(ByVal layer_ As AllBinaryGameLayer)
        MyBase.process(layer_)
        If Me.f_oscillate < Me.f_oscillateMin Then
            Me.f_oscillatePositive = True
        ElseIf Me.f_oscillate > Me.f_oscillateMax Then
            Me.f_oscillatePositive = False
        End If
        If Me.f_oscillatePositive Then
            Me.f_oscillate += 1
            Me.getVelocityProperties().getVelocityXBasicDecimalP().addint(2000)
        Else
            Me.f_oscillate -= 1
            Me.getVelocityProperties().getVelocityXBasicDecimalP().subtractint(2000)
        End If
        End Sub
    End Class

End Namespace

