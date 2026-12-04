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

    Public Class LayerManagerEventListener
        Implements LayerManagerEventListenerInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        End Sub
    

        Public Overridable Overloads Sub onCreateLayerManagerEvent(ByVal layerManagerEvent_ As LayerManagerEvent)
        End Sub
    

        Public Overridable Overloads Sub onDeleteLayerManagerEvent(ByVal layerManagerEvent_ As LayerManagerEvent)
        End Sub

        Private Sub jimpl_LayerManagerEventListenerInterface_onCreateLayerManagerEvent_1(ByVal jp0 As LayerManagerEvent) Implements LayerManagerEventListenerInterface.onCreateLayerManagerEvent
            Me.onCreateLayerManagerEvent(jp0)
        End Sub

        Private Sub jimpl_LayerManagerEventListenerInterface_onDeleteLayerManagerEvent_2(ByVal jp0 As LayerManagerEvent) Implements LayerManagerEventListenerInterface.onDeleteLayerManagerEvent
            Me.onDeleteLayerManagerEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

