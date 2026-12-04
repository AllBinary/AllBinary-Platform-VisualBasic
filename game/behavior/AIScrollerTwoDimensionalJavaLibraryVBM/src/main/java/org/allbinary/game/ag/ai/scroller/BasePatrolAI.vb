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

    Public Class BasePatrolAI
        Inherits BasicAI
        Public f_maxDistance As Object
        Public f_currentDistance As Integer
        Public f_xTotalDistance As Integer
        Public f_lastKeyDirection As Integer
        Public f_keyDirection As Integer
        Public Shared f_MAX_DISTANCE As Object
        Public Shared f_DIRECTION_ARRAY As Object
        Public Shared f_FIRING_DISTANCE As Object
        Public Shared f_SPEED As Object

        Shared Sub New()
            BasePatrolAI.f_MAX_DISTANCE = SmallIntegerSingletonFactory.getInstance().getAt(2)
            BasePatrolAI.f_DIRECTION_ARRAY = SmallIntegerSingletonFactory.getInstance().getAt(3)
            BasePatrolAI.f_FIRING_DISTANCE = SmallIntegerSingletonFactory.getInstance().getAt(4)
            BasePatrolAI.f_SPEED = SmallIntegerSingletonFactory.getInstance().getAt(5)
        End Sub

        Private Sub jfields_BasePatrolAI()
            Me.f_lastKeyDirection = Canvas.f_RIGHT
            Me.f_keyDirection = Canvas.f_RIGHT
        End Sub
    

        Public Sub New(ByVal hashtable_ As ABHashtable, ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(ownerLayerInterface, gameInput_)
            Me.jfields_BasePatrolAI()
        
        Me.f_maxDistance = CObj(hashtable_.[get](BasePatrolAI.f_MAX_DISTANCE))
        Me.f_currentDistance = JR.intValue(Me.f_maxDistance)
        End Sub
    

        Public Overridable Overloads Sub update()
        Me.updateTotalDistance()
        Me.changeDirectionIfReachedPacingAreaMax()
        End Sub
    

        Public Overloads Sub updateTotalDistance()
        Dim velocityInterfaceCompositeInterface_ As VelocityInterfaceCompositeInterface = CType(Me.getOwnerLayerInterface(), VelocityInterfaceCompositeInterface)
        Dim velocityProperties As BasicVelocityProperties = velocityInterfaceCompositeInterface_.getVelocityProperties()
        Me.f_xTotalDistance = Me.f_xTotalDistance + velocityProperties.getVelocityXBasicDecimalP().getScaled()
        End Sub
    

        Public Overloads Sub changeDirectionIfReachedPacingAreaMax()
        Dim mathUtil_ As MathUtil = MathUtil.getInstance()
        Dim totalDistance As Integer = mathUtil_.abs(Me.f_xTotalDistance)
        If totalDistance > Me.f_currentDistance Then
            Me.nextDirection()
        End If
        End Sub
    

        Public Overridable Overloads Sub nextDirection()
        If Me.f_lastKeyDirection = Canvas.f_LEFT Then
            Me.f_keyDirection = Canvas.f_RIGHT
            Me.f_lastKeyDirection = Me.f_keyDirection
            Me.f_xTotalDistance = 0
        ElseIf Me.f_lastKeyDirection = Canvas.f_RIGHT Then
            Me.f_keyDirection = Canvas.f_LEFT
            Me.f_lastKeyDirection = Me.f_keyDirection
            Me.f_xTotalDistance = 0
        End If
        End Sub
    

        Public Overridable Overloads Sub disable()
        End Sub
    End Class

End Namespace

