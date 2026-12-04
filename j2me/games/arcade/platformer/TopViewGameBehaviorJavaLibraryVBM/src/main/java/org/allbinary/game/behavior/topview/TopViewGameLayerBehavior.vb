' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class TopViewGameLayerBehavior
        Inherits GameLayerBehavior
        Public f_maxGravityActionIndex As Integer
        Public f_isJumpAction As Boolean
        Public f_isJumpOver As Boolean
        Public f_isFallingWithoutJumpAttempt As Boolean
        Public f_gravityActionIndex As Integer

        Private Sub jfields_TopViewGameLayerBehavior()
            Me.f_isJumpAction = True
            Me.f_isJumpOver = False
            Me.f_isFallingWithoutJumpAttempt = False
            Me.f_gravityActionIndex = 0
        End Sub
    

        Public Sub New(ByVal maxGravityActionIndex As Integer)
            Me.jfields_TopViewGameLayerBehavior()
        Me.f_maxGravityActionIndex = maxGravityActionIndex
        End Sub
    

        Public Overridable Overloads Sub gravity()
        If Me.f_gravityActionIndex = 0 Then
            Me.f_gravityActionIndex += 1
            Me.f_isFallingWithoutJumpAttempt = True
        End If
        End Sub
    

        Public Overridable Overloads Sub land(ByVal velocityProperties_ As VelocityProperties)
        velocityProperties_.getVelocityYBasicDecimalP().setint(0)
        Me.landReset()
        End Sub
    

        Public Overridable Overloads Sub landReset()
        Me.f_gravityActionIndex = 0
        Me.f_isFallingWithoutJumpAttempt = False
        Me.f_isJumpAction = True
        Me.f_isJumpOver = False
        End Sub
    

        Public Overridable Overloads Sub up(ByVal velocityProperties_ As VelocityProperties, ByVal acceleration As BasicAccelerationProperties, ByVal jumpBehavior As InitialJumpBehavior, ByVal accelerationMultiplier As Integer)
        If Not (Me.f_isJumpOver) Then
            If Me.f_gravityActionIndex < Me.f_maxGravityActionIndex Then
                Dim acceleration2 As Integer = (-(acceleration.getForward())) * accelerationMultiplier
                velocityProperties_.getVelocityYBasicDecimalP().addint(acceleration2)
                velocityProperties_.limitXYToForwardAndReverseMaxVelocity()
                Me.f_gravityActionIndex += 1
            Else
            End If
        Else
        End If
        If Me.f_isJumpAction Then
            jumpBehavior.process()
            Me.f_isJumpAction = False
        End If
        End Sub
    

        Public Overridable Overloads Sub inputFrames(ByVal velocityProperties_ As VelocityProperties)
        If (Me.f_gravityActionIndex > 0) AndAlso (velocityProperties_.getVelocityYBasicDecimalP().getUnscaled() > 0) Then
            Me.f_isJumpOver = True
        End If
        End Sub
    End Class

End Namespace

