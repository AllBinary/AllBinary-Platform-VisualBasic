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

    Public Class LurchRotationAI
        Inherits LurchAI
        Public f_rotationAnimationInterface As IndexedAnimation
    

        Public Sub New(ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(ownerLayerInterface, gameInput_)
        
        Dim rotationAnimationInterfaceCompositeInterface_ As RotationAnimationInterfaceCompositeInterface = CType(Me.getOwnerLayerInterface(), RotationAnimationInterfaceCompositeInterface)
        Me.f_rotationAnimationInterface = rotationAnimationInterfaceCompositeInterface_.getRotationAnimationInterface()
        Me.update()
        End Sub
    

        Public Overloads Overrides Sub reverse()
        MyBase.reverse()
        Me.update()
        End Sub
    

        Public Overloads Sub update()
        If Me.f_currentRelativeAngle = 0 Then
            Dim rotationAnimationInterface_ As RotationAnimationInterface = CType(Me.f_rotationAnimationInterface, RotationAnimationInterface)
            Dim angleIncrementInfo_ As AngleIncrementInfo = rotationAnimationInterface_.getAngleInfoP().getAngleIncrementInfo()
            Dim rotationAnimationInterfaceCompositeInterface_ As RotationAnimationInterfaceCompositeInterface = CType(Me.getOwnerLayerInterface(), RotationAnimationInterfaceCompositeInterface)
            rotationAnimationInterfaceCompositeInterface_.setFrame(angleIncrementInfo_.f_RIGHT_FRAME.intValue())
        ElseIf Me.f_currentRelativeAngle = 180 Then
            Dim rotationAnimationInterface_ As RotationAnimationInterface = CType(Me.f_rotationAnimationInterface, RotationAnimationInterface)
            Dim angleIncrementInfo_ As AngleIncrementInfo = rotationAnimationInterface_.getAngleInfoP().getAngleIncrementInfo()
            Dim rotationAnimationInterfaceCompositeInterface_ As RotationAnimationInterfaceCompositeInterface = CType(Me.getOwnerLayerInterface(), RotationAnimationInterfaceCompositeInterface)
            rotationAnimationInterfaceCompositeInterface_.setFrame(angleIncrementInfo_.f_LEFT_FRAME.intValue())
        End If
        End Sub
    End Class

End Namespace

