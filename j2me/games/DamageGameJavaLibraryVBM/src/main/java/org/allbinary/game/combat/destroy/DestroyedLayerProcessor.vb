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

    Public Class DestroyedLayerProcessor
        Inherits BasicLayerProcessor
        Public Shared f_DESTROYED_LAYER_PROCESSOR As BasicLayerProcessor

        Shared Sub New()
            DestroyedLayerProcessor.f_DESTROYED_LAYER_PROCESSOR = BasicLayerProcessor.f_NULL_LAYER_PROCESSOR
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub init()
        DestroyedLayerProcessor.f_DESTROYED_LAYER_PROCESSOR = New DestroyedLayerProcessor()
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicLayerProcessor
        Return DestroyedLayerProcessor.f_DESTROYED_LAYER_PROCESSOR
        End Function
    

        Public Overloads Overrides Sub process(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Dim list As BasicArrayList = Me.getList()
        Dim size As Integer = list.size()
        Dim destroyedEventHandler_ As DestroyedEventHandler = DestroyedEventHandler.getInstance()
        Dim destroyEventCircularStaticPool_ As DestroyEventCircularStaticPool = DestroyEventCircularStaticPool.getInstance()
        Dim destroyedEvent_ As DestroyedEvent = Nothing
        Dim layerInterface_ As AllBinaryLayer = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim layerInterfaceCanBeNull As Object = list.f_objectArray(index)
            If layerInterfaceCanBeNull IsNot Nothing Then
                layerInterface_ = CType(layerInterfaceCanBeNull, AllBinaryLayer)
                allBinaryLayerManager_.remove(layerInterface_)
                destroyedEvent_ = destroyEventCircularStaticPool_.getInstanceForLayer(layerInterface_)
                destroyedEventHandler_.fireEvent(destroyedEvent_)
            Else
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        list.clear()
        End Sub
    End Class

End Namespace

