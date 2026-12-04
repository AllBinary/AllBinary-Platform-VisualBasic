' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class SelectAdvancedRTSLayerVisitor
        Inherits Visitor
        Public f_selectedRTSLayersPlayerGameInput As SelectedRTSLayersPlayerGameInput
    

        Public Sub New(ByVal selectedRTSLayersPlayerGameInput_ As SelectedRTSLayersPlayerGameInput)
        Me.f_selectedRTSLayersPlayerGameInput = selectedRTSLayersPlayerGameInput_
        End Sub
    

        Public Overloads Overrides Function visit(ByVal anyType As Object) As Object
        Dim selectedLayer As CollidableDestroyableDamageableLayer = CType(anyType, CollidableDestroyableDamageableLayer)
        If (Not JR.same(selectedLayer, CollidableDestroyableDamageableLayer.getNullInstance())) AndAlso (selectedLayer.[getType]() = BuildingLayer.getStaticType()) Then
            Dim rtsGameLayer As AdvancedRTSGameLayer = CType(selectedLayer, AdvancedRTSGameLayer)
            Dim assignWaypointsUtil_ As AssignWaypointsUtil = AssignWaypointsUtil.getInstance()
            Dim list As BasicArrayList = Me.f_selectedRTSLayersPlayerGameInput.getSelectedBasicArrayList()
            Dim currentRTSLayer As RTSLayer = Nothing
            Dim unitLayer_ As UnitLayer = Nothing
            If True Then
            Dim index As Integer = list.size() - 1
            Do While index >= 0
                currentRTSLayer = CType(list.[get](index), RTSLayer)
                If currentRTSLayer.[getType]() = UnitLayer.getStaticType() Then
                    unitLayer_ = CType(currentRTSLayer, UnitLayer)
                    unitLayer_.setParentLayer(rtsGameLayer)
                    assignWaypointsUtil_.[set](unitLayer_, rtsGameLayer)
                End If
            jcontinue1:
                index -= 1
            Loop
            End If
            jbreak1:
        End If
        Return NullUtil.getInstance().f_NULL_OBJECT
        End Function
    End Class

End Namespace

