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

    Public Class DestroyEventCircularStaticPool
        Public f_EVENT_POOL As AllBinaryEventCircularPool
        Public Shared f_instance As DestroyEventCircularStaticPool

        Shared Sub New()
            DestroyEventCircularStaticPool.f_instance = New DestroyEventCircularStaticPool()
        End Sub

        Private Sub jfields_DestroyEventCircularStaticPool()
            Me.f_EVENT_POOL = New AllBinaryEventCircularPool(20)
        End Sub
    

        Public Shared Overloads Function getInstance() As DestroyEventCircularStaticPool
        Return DestroyEventCircularStaticPool.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_DestroyEventCircularStaticPool()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal combatGameCanvas As AllBinaryGameCanvas)
        Me.f_EVENT_POOL.initAllBinaryEventCircularPool(New DestroyEventFactory(combatGameCanvas))
        End Sub
    

        Public Overridable Overloads Function getInstanceForLayer(ByVal layerInterface_ As AllBinaryLayer) As DestroyedEvent
        Dim destroyedEvent_ As DestroyedEvent = CType(Me.f_EVENT_POOL.getNextInstance(), DestroyedEvent)
        destroyedEvent_.setLayerInterfaceForCircularStaticPool(layerInterface_)
        Return destroyedEvent_
        End Function
    End Class

End Namespace

