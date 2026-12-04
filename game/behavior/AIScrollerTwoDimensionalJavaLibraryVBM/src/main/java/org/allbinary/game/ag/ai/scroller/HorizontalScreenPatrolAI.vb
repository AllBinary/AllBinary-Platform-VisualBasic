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

    Public Class HorizontalScreenPatrolAI
        Inherits BasicAI
        Public f_keyDirection As Integer
        Public f_displayInfoSingleton As DisplayInfoSingleton
        Public f_firingX As Integer
        Public f_firedIndex As Integer
        Public f_MAX_FIRE As Integer
        Public f_timeDelayHelper As TimeDelayHelper
        Public f_secondaryPlayerQueue As PlayerQueue
        Public f_sound_u0 As Sound
        Public Shared f_SOUND_u5 As Object

        Shared Sub New()
            HorizontalScreenPatrolAI.f_SOUND_u5 = SmallIntegerSingletonFactory.getInstance().getAt(433)
        End Sub

        Private Sub jfields_HorizontalScreenPatrolAI()
            Me.f_keyDirection = Canvas.f_LEFT
            Me.f_displayInfoSingleton = DisplayInfoSingleton.getInstance()
            Me.f_firingX = Me.f_displayInfoSingleton.getLastHalfWidth()
            Me.f_firedIndex = 0
            Me.f_MAX_FIRE = 28
            Me.f_timeDelayHelper = New TimeDelayHelper(240)
            Me.f_secondaryPlayerQueue = SecondaryPlayerQueueFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal hashtable_ As ABHashtable, ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(ownerLayerInterface, gameInput_)
            Me.jfields_HorizontalScreenPatrolAI()
        
        Me.f_sound_u0 = CType(hashtable_.[get](HorizontalScreenPatrolAI.f_SOUND_u5), Sound)
        If Me.f_sound_u0 Is Nothing Then
            Throw JR.toThrow(New JException("No Sound Provided!!"))
        End If
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        MyBase.processKeyAI(Me.f_keyDirection)
        If Me.f_timeDelayHelper.isTimeTNT() Then
            Dim layerInterface_ As AllBinaryLayer = Me.getOwnerLayerInterface()
            Dim currentOwnerLayerX As Integer = layerInterface_.getXP()
            If currentOwnerLayerX < (-(layerInterface_.getWidth())) Then
                Dim y As Integer = MyRandomFactory.getInstance().getAbsoluteNextIntAllowZero(50)
                layerInterface_.setPosition((Me.f_displayInfoSingleton.getLastWidth() + layerInterface_.getWidth()) + 50, y, layerInterface_.getZP())
                Me.f_firedIndex = 0
                Me.f_firingX = Me.f_displayInfoSingleton.getLastHalfWidth() + MyRandomFactory.getInstance().getNextInt(Me.f_displayInfoSingleton.getLastHalfWidth())
                Me.f_secondaryPlayerQueue.add(Me.f_sound_u0)
            End If
            If (currentOwnerLayerX < Me.f_firingX) AndAlso (currentOwnerLayerX > (-(layerInterface_.getWidth()))) Then
                MyBase.processKeyAI(Canvas.f_KEY_NUM1)
                Dim gameLayerManager As AllBinaryGameLayerManager = CType(allBinaryLayerManager_, AllBinaryGameLayerManager)
                Dim FIRE As Integer = (gameLayerManager.getGameInfo().getCurrentLevel() + 12) >> 2
                If FIRE > Me.f_MAX_FIRE Then
                    FIRE = Me.f_MAX_FIRE
                End If
                If Me.f_firedIndex > FIRE Then
                    Me.f_firedIndex = 0
                    Me.f_firingX = JInteger.f_MIN_VALUE
                End If
                Me.f_firedIndex += 1
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub nextDirection()
        End Sub
    End Class

End Namespace

