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

    Public Class HorizontaRotationManeuverAI
        Inherits BasicAI
        Implements ArtificialIntelligenceTransitionInterface
        Public f_circularIndexUtil As CircularIndexUtil
        Public f_currentSpeedDivisor As Integer
        Public f_rotationAnimationInterface As IndexedAnimation
        Public f_baseVelocityInterface As BasicVelocityProperties
        Public f_velocityInterface As VelocityInterface

        Private Sub jfields_HorizontaRotationManeuverAI()
            Me.f_circularIndexUtil = CircularIndexUtil.createInstanceAt(10, JInteger.f_MAX_VALUE)
            Me.f_currentSpeedDivisor = 5
        End Sub
    

        Public Sub New(ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput As GameInput)
            MyBase.New(ownerLayerInterface, gameInput)
            Me.jfields_HorizontaRotationManeuverAI()
        
        Dim rotationAnimationInterfaceCompositeInterface As RotationAnimationInterfaceCompositeInterface = CType(Me.getOwnerLayerInterface(), RotationAnimationInterfaceCompositeInterface)
        Me.f_rotationAnimationInterface = rotationAnimationInterfaceCompositeInterface.getRotationAnimationInterface()
        Dim velocityInterfaceCompositeInterface As VelocityInterfaceCompositeInterface = CType(Me.getOwnerLayerInterface(), VelocityInterfaceCompositeInterface)
        Me.f_baseVelocityInterface = velocityInterfaceCompositeInterface.getVelocityProperties()
        Me.f_velocityInterface = CType(Me.f_baseVelocityInterface, VelocityInterface)
        Dim rotationAnimationInterface As RotationAnimationInterface = CType(Me.f_rotationAnimationInterface, RotationAnimationInterface)
        Dim angleIncrementInfo As AngleIncrementInfo = rotationAnimationInterface.getAngleInfoP().getAngleIncrementInfo()
        rotationAnimationInterfaceCompositeInterface.setFrame(angleIncrementInfo.f_RIGHT_FRAME.intValue())
        End Sub
    

        Public Overridable Overloads Sub transition()
        Dim rotationAnimationInterface As RotationAnimationInterface = CType(Me.f_rotationAnimationInterface, RotationAnimationInterface)
        Dim angleIncrementInfo As AngleIncrementInfo = rotationAnimationInterface.getAngleInfoP().getAngleIncrementInfo()
        Dim rotationAnimationInterfaceCompositeInterface As RotationAnimationInterfaceCompositeInterface = CType(Me.getOwnerLayerInterface(), RotationAnimationInterfaceCompositeInterface)
        rotationAnimationInterfaceCompositeInterface.setFrame(angleIncrementInfo.f_RIGHT_FRAME.intValue())
        Dim allbinaryLayer As AllBinaryLayer = Me.getOwnerLayerInterface()
        allbinaryLayer.setPosition(allbinaryLayer.getXP(), 1, allbinaryLayer.getZP())
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager As AllBinaryLayerManager)
        Dim rotationAnimationInterface As RotationAnimationInterface = (CType(Me.f_rotationAnimationInterface, RotationAnimationInterface))
        Dim angleIncrementInfo As AngleIncrementInfo = rotationAnimationInterface.getAngleInfoP().getAngleIncrementInfo()
        Dim frame As Integer = Me.f_rotationAnimationInterface.getFrame()
        Dim ownerLayerInterface As AllBinaryLayer = Me.getOwnerLayerInterface()
        If ((ownerLayerInterface.getXP() - ownerLayerInterface.getWidth()) <= 0) AndAlso (frame = angleIncrementInfo.f_LEFT_FRAME.intValue()) Then
            Me.reverse()
            Me.drop()
        End If
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        If ((ownerLayerInterface.getX2() + ownerLayerInterface.getWidth()) > displayInfo.getLastWidth()) AndAlso (frame = angleIncrementInfo.f_RIGHT_FRAME.intValue()) Then
            Me.reverse()
            Me.accelerate()
            Me.drop()
        End If
        Dim index As Integer = Me.f_circularIndexUtil.getIndex()
        If ((index Mod Me.f_currentSpeedDivisor) = 0) AndAlso ((index Mod 2) = 0) Then
            MyBase.processKeyAI(Canvas.f_UP)
            Me.f_velocityInterface.limitMaxXYVelocity(Me.f_velocityInterface.getMaxForwardVelocity() \ Me.f_currentSpeedDivisor)
        End If
        Me.f_circularIndexUtil.[next]()
        If frame = angleIncrementInfo.f_LEFT_FRAME.intValue() Then
            MyBase.processKeyAI(Canvas.f_KEY_NUM0)
        ElseIf frame = angleIncrementInfo.f_RIGHT_FRAME.intValue() Then
            MyBase.processKeyAI(Canvas.f_KEY_POUND)
        End If
        End Sub
    

        Public Overridable Overloads Sub reverse()
        Dim rotationAnimationInterface As RotationAnimationInterface = CType(Me.f_rotationAnimationInterface, RotationAnimationInterface)
        Dim angleIncrementInfo As AngleIncrementInfo = rotationAnimationInterface.getAngleInfoP().getAngleIncrementInfo()
        Dim frame As Integer = Me.f_rotationAnimationInterface.getFrame()
        If frame = angleIncrementInfo.f_LEFT_FRAME.intValue() Then
            Dim rotationAnimationInterfaceCompositeInterface As RotationAnimationInterfaceCompositeInterface = CType(Me.getOwnerLayerInterface(), RotationAnimationInterfaceCompositeInterface)
            rotationAnimationInterfaceCompositeInterface.setFrame(angleIncrementInfo.f_RIGHT_FRAME.intValue())
            Me.f_baseVelocityInterface.zero()
        ElseIf frame = angleIncrementInfo.f_RIGHT_FRAME.intValue() Then
            Dim rotationAnimationInterfaceCompositeInterface As RotationAnimationInterfaceCompositeInterface = CType(Me.getOwnerLayerInterface(), RotationAnimationInterfaceCompositeInterface)
            rotationAnimationInterfaceCompositeInterface.setFrame(angleIncrementInfo.f_LEFT_FRAME.intValue())
            Me.f_baseVelocityInterface.zero()
        End If
        End Sub
    

        Public Overloads Sub accelerate()
        If Me.f_currentSpeedDivisor > 1 Then
            Me.f_currentSpeedDivisor -= 1
        End If
        End Sub
    

        Public Overloads Sub drop()
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Dim ownerLayerInterface As AllBinaryLayer = Me.getOwnerLayerInterface()
        Dim y As Integer = ownerLayerInterface.getYP()
        If (ownerLayerInterface.getY2() + ownerLayerInterface.getHeight()) > displayInfo.getLastHeight() Then
            y = 0
        Else
            y = y + (ownerLayerInterface.getHeight() + 1)
        End If
        ownerLayerInterface.setPosition(ownerLayerInterface.getXP(), y, ownerLayerInterface.getZP())
        End Sub
    

        Public Overloads Overrides Function getId() As Integer
        Return ArtificialIntelligence.f_AI_ID
        End Function

        Private Sub jimpl_ArtificialIntelligenceTransitionInterface_transition_1() Implements ArtificialIntelligenceTransitionInterface.transition
            Me.transition()
        End Sub
    End Class

End Namespace

