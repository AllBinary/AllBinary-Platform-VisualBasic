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

    Public Class AllBinaryLayerManager
        Inherits LayerManager
        Public f_layerManagerEventHandler As LayerManagerEventHandler
        Public f_createLayerManagerEvent As LayerManagerEvent
        Public f_deleteLayerManagerEvent As LayerManagerEvent
        Public f_basicLayerProcessorArray As LayerProcessor()

        Private Sub jfields_AllBinaryLayerManager()
            Me.f_layerManagerEventHandler = LayerManagerEventHandler.getInstance()
            Me.f_createLayerManagerEvent = New LayerManagerEvent(Me, Me.f_layerManagerEventHandler.f_CREATE)
            Me.f_deleteLayerManagerEvent = New LayerManagerEvent(Me, Me.f_layerManagerEventHandler.f_DELETE)
            Me.f_basicLayerProcessorArray = New LayerProcessor((0) - 1) {}
        End Sub
    

        Public Sub New()
            MyBase.New(LayerManagerNoDebug.getInstance())
            Me.jfields_AllBinaryLayerManager()
        
        End Sub
    

        Public Overridable Overloads Function getLayerProcessorArray() As LayerProcessor()
        Return Me.f_basicLayerProcessorArray
        End Function
    

        Public Overridable Overloads Sub setLayerProcessorArray(ByVal layerProcessorArray As LayerProcessor())
        Me.f_basicLayerProcessorArray = layerProcessorArray
        End Sub
    

        Public Overloads Sub log()
        Dim size As Integer = Me.f_basicLayerProcessorArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim layerProcessorInterface_ As LayerProcessor = Me.f_basicLayerProcessorArray(index)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Sub append(ByVal layerInterface_ As AllBinaryLayer)
        If Not (Me.contains(layerInterface_)) Then
            Me.appendProcessors(layerInterface_)
            MyBase.append(layerInterface_)
        End If
        End Sub
    

        Public Overloads Overrides Sub appendAt(ByVal layerInterface_ As AllBinaryLayer, ByVal index As Integer)
        If Not (Me.contains(layerInterface_)) Then
            Me.appendProcessors(layerInterface_)
            MyBase.appendAt(layerInterface_, index)
        End If
        End Sub
    

        Public Overloads Sub appendProcessors(ByVal layerInterface_ As AllBinaryLayer)
        Me.f_createLayerManagerEvent.setLayerInterface(layerInterface_)
        Me.f_layerManagerEventHandler.fireEvent(Me.f_createLayerManagerEvent)
        Dim layerProcessorInterface_ As LayerProcessor = Nothing
        If True Then
        Dim index As Integer = Me.f_basicLayerProcessorArray.Length
        Do While (JR.preDec(index)) >= 0
            layerProcessorInterface_ = Me.f_basicLayerProcessorArray(index)
            If layerProcessorInterface_.isProcessorLayer(layerInterface_) Then
                layerProcessorInterface_.getLayerManager().append(layerInterface_)
            End If
        jcontinue2:
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Overrides Sub remove(ByVal layerInterface_ As AllBinaryLayer)
        Me.f_deleteLayerManagerEvent.setLayerInterface(layerInterface_)
        Me.f_layerManagerEventHandler.fireDeleteEvent(Me.f_deleteLayerManagerEvent)
        Dim layerProcessorInterface_ As LayerProcessor = Nothing
        If True Then
        Dim index As Integer = Me.f_basicLayerProcessorArray.Length
        Do While (JR.preDec(index)) >= 0
            layerProcessorInterface_ = Me.f_basicLayerProcessorArray(index)
            layerProcessorInterface_.getLayerManager().remove(layerInterface_)
        jcontinue3:
        Loop
        End If
        jbreak3:
        MyBase.remove(layerInterface_)
        End Sub
    

        Public Overridable Overloads Sub process()
        Dim layerProcessorInterface_ As LayerProcessor = Nothing
        Dim size As Integer = Me.f_basicLayerProcessorArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            layerProcessorInterface_ = Me.f_basicLayerProcessorArray(index)
            layerProcessorInterface_.process(Me)
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        End Sub
    

        Public Overloads Overrides Sub cleanup()
        Dim layerProcessorInterface_ As LayerProcessor = Nothing
        Dim size As Integer = Me.f_basicLayerProcessorArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            layerProcessorInterface_ = Me.f_basicLayerProcessorArray(index)
            layerProcessorInterface_.getLayerManager().cleanup()
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        MyBase.cleanup()
        End Sub
    End Class

End Namespace

