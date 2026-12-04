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

    Public Class TerrainPatrolAI
        Inherits PacePatrolAI
        Public f_terrainEventListener As TerrainEventListener
        Public f_DOWN As Angle
        Public f_CLIFF As BasicTerrainInfo

        Private Sub jfields_TerrainPatrolAI()
            Me.f_terrainEventListener = New TerrainEventListener()
            Me.f_DOWN = AngleFactory.getInstance().f_DOWN
            Me.f_CLIFF = New BasicTerrainInfo(Me.f_DOWN)
        End Sub
    

        Public Sub New(ByVal hashtable_ As ABHashtable, ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(hashtable_, ownerLayerInterface, gameInput_)
            Me.jfields_TerrainPatrolAI()
        
        TerrainEventHandler.getInstance(ownerLayerInterface).addListener(Me.f_terrainEventListener)
        Me.f_terrainEventListener.onTerrainEvent(TerrainEventCircularStaticPool.getInstance().getNext(Me.f_CLIFF))
        End Sub
    

        Public Overloads Overrides Sub update()
        MyBase.update()
        Me.changeDirectionIfCliffReached()
        End Sub
    

        Public Overloads Sub changeDirectionIfCliffReached()
        Dim list As BasicArrayList = Me.f_terrainEventListener.getList()
        Dim size As Integer = list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim terrainEvent_ As TerrainEvent = CType(list.removeAt(index), TerrainEvent)
            Dim basicTerrainInfo_ As BasicTerrainInfo = terrainEvent_.getBasicTerrainInfo()
            Dim angle_ As Angle = basicTerrainInfo_.getAngle()
            If JR.same(angle_, Me.f_DOWN) Then
                Me.nextDirection()
                If Not (Me.f_isFollowLimitedByTerrain) Then
                    Me.f_logUtil.putF("Following Limited", Me, "onTerrainEvent")
                    Me.f_isFollowLimitedByTerrain = True
                End If
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

