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

    Public Class CompositeRTSFormInput
        Inherits RTSFormInput
        Public f_rtsFormInputArray As RTSFormInput()
        Public f_itemIndex As Integer()
        Public f_isPrimaryWaypointCreator As Boolean
    

        Public Sub New(ByVal groupInterface As Group(), ByVal isPrimaryWaypointCreator As Boolean, ByVal itemIndex As Integer())
            MyBase.New(groupInterface)
        
        Me.f_itemIndex = itemIndex
        Me.f_isPrimaryWaypointCreator = isPrimaryWaypointCreator
        Me.f_rtsFormInputArray = New RTSFormInput((2) - 1) {}
        Me.f_rtsFormInputArray(0) = New WaypointRTSFormInput(Me.f_groupInterfaceArray, isPrimaryWaypointCreator)
        Me.f_rtsFormInputArray(1) = New UnitRTSFormInput(Me.f_groupInterfaceArray)
        End Sub
    

        Public Overloads Overrides Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager As AllBinaryGameLayerManager)
        MyBase.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(allBinaryGameLayerManager, GeographicMapCompositeInterface)
        Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
        Dim size As Integer = Me.f_rtsFormInputArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_rtsFormInputArray(index).setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Sub processAtPoint(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface As RTSPlayerLayerInterface, ByVal layerManager As AllBinaryLayerManager, ByVal point As GPoint)
        Dim scrollSelectionForm As ScrollSelectionForm = rtsPlayerLayerInterface.getCurrentScrollSelectionForm()
        Dim index As Integer = scrollSelectionForm.getSelectedIndexForPoint(point)
        If Me.isStickyItemSelected() AndAlso (JR.same(associatedRtsLayer, CollidableDestroyableDamageableLayer.getNullInstance())) Then
            If Me.getSelectedStickyItemIndex() <= Me.f_itemIndex(0) Then
                Me.f_rtsFormInputArray(0).processAtPoint(associatedRtsLayer, rtsPlayerLayerInterface, layerManager, point)
            End If
        ElseIf index > Me.f_itemIndex(0) Then
            Me.f_rtsFormInputArray(1).processAtPoint(associatedRtsLayer, rtsPlayerLayerInterface, layerManager, point)
        End If
        End Sub
    

        Public Overloads Overrides Sub processGameSpecific(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface As RTSPlayerLayerInterface, ByVal layerManager As AllBinaryLayerManager, ByVal item As ABCustomItem, ByVal index As Integer)
        Dim commonStrings As CommonStrings = CommonStrings.getInstance()
        Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_INDEX_LABEL) & JR.str(index) & " > " & JR.str(Me.f_itemIndex(0)), Me, commonStrings.f_PROCESS)
        If Me.isStickyItemSelected() AndAlso (JR.same(associatedRtsLayer, CollidableDestroyableDamageableLayer.getNullInstance())) Then
            If Me.getSelectedStickyItemIndex() <= Me.f_itemIndex(0) Then
                Me.f_rtsFormInputArray(0).processGameSpecific(associatedRtsLayer, rtsPlayerLayerInterface, layerManager, item, index)
            End If
        ElseIf index > Me.f_itemIndex(0) Then
            Me.f_rtsFormInputArray(1).processGameSpecific(associatedRtsLayer, rtsPlayerLayerInterface, layerManager, item, index)
        End If
        End Sub
    

        Public Overloads Overrides Function processSticky(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface As RTSPlayerLayerInterface, ByVal layerManager As AllBinaryLayerManager, ByVal point As GPoint) As Boolean
        Return Me.f_rtsFormInputArray(0).processSticky(associatedRtsLayer, rtsPlayerLayerInterface, layerManager, point)
        End Function
    

        Public Overloads Overrides Sub processStickyGameSpecific(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface As RTSPlayerLayerInterface, ByVal layerManager As AllBinaryLayerManager, ByVal item As ABCustomItem, ByVal index As Integer)
        Me.f_rtsFormInputArray(0).processStickyGameSpecific(associatedRtsLayer, rtsPlayerLayerInterface, layerManager, item, index)
        End Sub
    

        Public Overloads Overrides Function getSelectedStickyItemIndex() As Integer
        Return Me.f_rtsFormInputArray(0).getSelectedStickyItemIndex()
        End Function
    

        Public Overloads Overrides Function isStickyItemSelected() As Boolean
        Return Me.f_rtsFormInputArray(0).isStickyItemSelected()
        End Function
    

        Public Overloads Overrides Sub setStickyItemSelected(ByVal stickyItemSelected As Boolean)
        Me.f_rtsFormInputArray(0).setStickyItemSelected(stickyItemSelected)
        End Sub
    

        Public Overloads Overrides Function getSelectedStickyItem() As ABCustomItem
        Return Me.f_rtsFormInputArray(0).getSelectedStickyItem()
        End Function
    

        Public Overloads Overrides Sub setSelectedStickyItem(ByVal selectedStickyItem As ABCustomItem)
        Me.f_rtsFormInputArray(0).setSelectedStickyItem(selectedStickyItem)
        End Sub
    End Class

End Namespace

