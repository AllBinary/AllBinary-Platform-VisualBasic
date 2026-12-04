' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class TerrainEventListener
        Implements TerrainEventListenerInterface
        Public f_list As BasicArrayList

        Public Sub New()
            Me.jfields_TerrainEventListener()
        End Sub

        Private Sub jfields_TerrainEventListener()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onTerrainEvent(ByVal terrainEvent_ As TerrainEvent)
        Me.f_list.clear()
        Me.f_list.add(terrainEvent_)
        End Sub
    

        Public Overridable Overloads Function getList() As BasicArrayList
        Return Me.f_list
        End Function

        Private Sub jimpl_TerrainEventListenerInterface_onTerrainEvent_1(ByVal jp0 As TerrainEvent) Implements TerrainEventListenerInterface.onTerrainEvent
            Me.onTerrainEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

