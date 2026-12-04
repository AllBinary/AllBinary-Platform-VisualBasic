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

    Public Class TrackingEventCircularStaticPool
        Public f_EVENT_POOL As AllBinaryEventCircularPool
        Public Shared f_instance As TrackingEventCircularStaticPool

        Shared Sub New()
            TrackingEventCircularStaticPool.f_instance = New TrackingEventCircularStaticPool()
        End Sub

        Public Sub New()
            Me.jfields_TrackingEventCircularStaticPool()
        End Sub

        Private Sub jfields_TrackingEventCircularStaticPool()
            Me.f_EVENT_POOL = New AllBinaryEventCircularPool(20)
        End Sub
    

        Public Shared Overloads Function getInstance() As TrackingEventCircularStaticPool
        Return TrackingEventCircularStaticPool.f_instance
        End Function
    

        Public Overridable Overloads Sub init()
        Me.f_EVENT_POOL.initAllBinaryEventCircularPool(New TrackingEventFactory())
        End Sub
    

        Public Overridable Overloads Function getNextInstance(ByVal layerInterface_ As AllBinaryLayer) As TrackingEvent
        Dim trackingEvent_ As TrackingEvent = CType(Me.f_EVENT_POOL.getNextInstance(), TrackingEvent)
        trackingEvent_.setLayerInterfaceForCircularStaticPool(layerInterface_)
        Return trackingEvent_
        End Function
    End Class

End Namespace

