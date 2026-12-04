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

    Public Class DropLayerProcessor
        Inherits BasicLayerProcessor
        Public Shared f_LAYER_PROCESSOR As BasicLayerProcessor

        Shared Sub New()
            DropLayerProcessor.f_LAYER_PROCESSOR = New DropLayerProcessor()
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicLayerProcessor
        Return DropLayerProcessor.f_LAYER_PROCESSOR
        End Function
    

        Public Overloads Overrides Sub process(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Dim list As BasicArrayList = Me.getList()
        Dim size As Integer = list.size()
        Dim layerInterface_ As AllBinaryLayer = Nothing
        Dim dropLayerInterface_ As DropLayerInterface = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            layerInterface_ = CType(list.f_objectArray(index), AllBinaryLayer)
            dropLayerInterface_ = CType(layerInterface_, DropLayerInterface)
            layerInterface_ = CType(dropLayerInterface_.getDroppedLayer(), AllBinaryLayer)
            allBinaryLayerManager_.append(layerInterface_)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        list.clear()
        End Sub
    End Class

End Namespace

