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

    Public Class LayerProcessor
        Implements LayerProcessorInterface
        Public f_commonStrings As CommonStrings
        Public f_layerManager As LayerManager

        Private Sub jfields_LayerProcessor()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal layerManager_ As LayerManager)
            Me.jfields_LayerProcessor()
        Me.f_layerManager = layerManager_
        End Sub
    

        Public Overridable Overloads Sub processAt(ByVal allBinaryLayerManager_ As AllBinaryLayerManager, ByVal layerInterface_ As AllBinaryLayer, ByVal index As Integer)
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Function isProcessorLayer(ByVal layerInterface_ As AllBinaryLayer) As Boolean
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Function getLayerManager() As LayerManager
        Return Me.f_layerManager
        End Function
    

        Public Overridable Overloads Sub process(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Dim layerManager_ As LayerManager = Me.getLayerManager()
        Dim size As Integer = layerManager_.getSize()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.processAt(allBinaryLayerManager_, CType(layerManager_.getLayerAt(index), AllBinaryLayer), index)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub

        Private Function jimpl_LayerProcessorInterface_getLayerManager_1() As LayerManager Implements LayerProcessorInterface.getLayerManager
            Return Me.getLayerManager()
        End Function

        Private Sub jimpl_LayerProcessorInterface_processAt_2(ByVal jp0 As AllBinaryLayerManager, ByVal jp1 As AllBinaryLayer, ByVal jp2 As Integer) Implements LayerProcessorInterface.processAt
            Me.processAt(jp0, jp1, jp2)
        End Sub

        Private Function jimpl_LayerProcessorInterface_isProcessorLayer_3(ByVal jp0 As AllBinaryLayer) As Boolean Implements LayerProcessorInterface.isProcessorLayer
            Return Me.isProcessorLayer(jp0)
        End Function

        Private Sub jimpl_BasicLayerProcessorInterface_process_1(ByVal jp0 As AllBinaryLayerManager) Implements BasicLayerProcessorInterface.process
            Me.process(jp0)
        End Sub
    End Class

End Namespace

