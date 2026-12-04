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

    Public Class TerrainEventCircularStaticPool
        Public f_EVENT_POOL As AllBinaryEventCircularPool
        Public Shared f_instance As TerrainEventCircularStaticPool

        Shared Sub New()
            TerrainEventCircularStaticPool.f_instance = New TerrainEventCircularStaticPool()
        End Sub

        Public Sub New()
            Me.jfields_TerrainEventCircularStaticPool()
        End Sub

        Private Sub jfields_TerrainEventCircularStaticPool()
            Me.f_EVENT_POOL = New AllBinaryEventCircularPool(20)
        End Sub
    

        Public Shared Overloads Function getInstance() As TerrainEventCircularStaticPool
        Return TerrainEventCircularStaticPool.f_instance
        End Function
    

        Public Overridable Overloads Sub init()
        Me.f_EVENT_POOL.initAllBinaryEventCircularPool(New TerrainEventFactory())
        End Sub
    

        Public Overridable Overloads Function getNext(ByVal basicTerrainInfo_ As BasicTerrainInfo) As TerrainEvent
        Dim trackingEvent As TerrainEvent = CType(Me.f_EVENT_POOL.getNextInstance(), TerrainEvent)
        trackingEvent.setBasicTerrainInfoForCircularStaticPool(basicTerrainInfo_)
        Return trackingEvent
        End Function
    End Class

End Namespace

