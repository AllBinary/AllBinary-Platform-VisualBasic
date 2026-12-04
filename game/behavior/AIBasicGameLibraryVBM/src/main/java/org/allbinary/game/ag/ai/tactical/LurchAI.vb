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

    Public Class LurchAI
        Inherits BasicAI
        Public f_currentRelativeAngle As Integer
        Public f_currentSpeed As Integer

        Private Sub jfields_LurchAI()
            Me.f_currentRelativeAngle = 0
        End Sub
    

        Public Sub New(ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(ownerLayerInterface, gameInput_)
            Me.jfields_LurchAI()
        
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        If Me.f_currentSpeed = (-1) Then
            Me.f_currentSpeed = 5
        Else
            Me.f_currentSpeed = -1
        End If
        Dim ownerLayerInterface As AllBinaryLayer = Me.getOwnerLayerInterface()
        Dim x As Integer = ownerLayerInterface.getXP()
        If (ownerLayerInterface.getXP() - Me.f_currentSpeed) <= 0 Then
            Me.reverse()
            Me.drop()
        End If
        If (ownerLayerInterface.getX2() + Me.f_currentSpeed) > DisplayInfoSingleton.getInstance().getLastWidth() Then
            Me.reverse()
            Me.accelerate()
            Me.drop()
        End If
        If Me.f_currentRelativeAngle = 0 Then
            x = x + Me.f_currentSpeed
        ElseIf Me.f_currentRelativeAngle = 180 Then
            x = x - Me.f_currentSpeed
        End If
        ownerLayerInterface.setPosition(x, ownerLayerInterface.getYP(), ownerLayerInterface.getZP())
        If Me.f_currentRelativeAngle = 0 Then
            MyBase.processKeyAI(Canvas.f_KEY_NUM0)
        ElseIf Me.f_currentRelativeAngle = 180 Then
            MyBase.processKeyAI(Canvas.f_KEY_POUND)
        End If
        End Sub
    

        Public Overridable Overloads Sub reverse()
        If Me.f_currentRelativeAngle = 180 Then
            Me.f_currentRelativeAngle = 0
        ElseIf Me.f_currentRelativeAngle = 0 Then
            Me.f_currentRelativeAngle = 180
        End If
        End Sub
    

        Public Overloads Sub accelerate()
        If Me.f_currentSpeed < 20 Then
            Me.f_currentSpeed += 1
        End If
        End Sub
    

        Public Overloads Sub drop()
        Dim ownerLayerInterface As AllBinaryLayer = Me.getOwnerLayerInterface()
        Dim y As Integer = ownerLayerInterface.getYP()
        If (ownerLayerInterface.getY2() + ownerLayerInterface.getHeight()) > DisplayInfoSingleton.getInstance().getLastHeight() Then
            y = 0
        Else
            y = y + (ownerLayerInterface.getHeight() + 1)
        End If
        ownerLayerInterface.setPosition(ownerLayerInterface.getXP(), y, ownerLayerInterface.getZP())
        End Sub
    End Class

End Namespace

