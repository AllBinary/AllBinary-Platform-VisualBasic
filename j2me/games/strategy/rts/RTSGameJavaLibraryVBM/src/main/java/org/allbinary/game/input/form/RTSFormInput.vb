' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class RTSFormInput
        Public f_logUtil As LogUtil
        Public f_groupCommonFactory As GroupCommonFactory
        Public f_hashtable As ABHashtable
        Public f_newUnconstructedRTSLayerInterfaceArray As CollidableDestroyableDamageableLayer()
        Public f_groupInterfaceArray As Group()
        Public f_selectedGeographicCellPosition As GeographicMapCellPosition
        Public f_stickyItemSelected As Boolean
        Public f_selectedStickyItemIndex As Integer
        Public f_selectedStickyItem As ABCustomItem

        Private Sub jfields_RTSFormInput()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_groupCommonFactory = GroupCommonFactory.getInstance()
            Me.f_hashtable = StdUtil.getInstance().createHashtable()
            Me.f_newUnconstructedRTSLayerInterfaceArray = New CollidableDestroyableDamageableLayer((7) - 1) {}
            Me.f_selectedGeographicCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
            Me.f_selectedStickyItem = ABCustomItem.getNullInstance()
        End Sub
    

        Public Sub New(ByVal groupInterfaceArray As Group())
            Me.jfields_RTSFormInput()
        Dim size As Integer = Me.f_newUnconstructedRTSLayerInterfaceArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_newUnconstructedRTSLayerInterfaceArray(index) = CollidableDestroyableDamageableLayer.getNullInstance()
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_groupInterfaceArray = groupInterfaceArray
        Me.f_hashtable.put(DirectionFactory.getInstance().f_NAME, DirectionFactory.getInstance().f_DOWN)
        If groupInterfaceArray IsNot Nothing Then
            Me.f_hashtable.put(Me.f_groupCommonFactory.f_ID, groupInterfaceArray)
        End If
        End Sub
    

        Public Overridable Overloads Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager)
        End Sub
    

        Public Overridable Overloads Sub processAtPoint(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerManager_ As AllBinaryLayerManager, ByVal point As GPoint)
        Dim index As Integer = Me.getIndexAt(rtsPlayerLayerInterface_, point)
        If index < 0 Then
            Return
        End If
        Dim scrollSelectionForm_ As ScrollSelectionForm = rtsPlayerLayerInterface_.getCurrentScrollSelectionForm()
        Dim item As ABCustomItem = scrollSelectionForm_.[get](index)
        If item Is Nothing Then
            Return
        End If
        Me.processGameSpecific(associatedRtsLayer, rtsPlayerLayerInterface_, layerManager_, item, index)
        End Sub
    

        Public Overridable Overloads Sub process(ByVal layerManager_ As AllBinaryLayerManager)
        Me.setAllBinaryGameLayerManager(CType(layerManager_, AllBinaryGameLayerManager))
        End Sub
    

        Public Overridable Overloads Sub processGameSpecific(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerManager_ As AllBinaryLayerManager, ByVal item As ABCustomItem, ByVal index As Integer)
        End Sub
    

        Public Overridable Overloads Function processSticky(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerManager_ As AllBinaryLayerManager, ByVal point As GPoint) As Boolean
        Dim index As Integer = Me.getIndexAt(rtsPlayerLayerInterface_, point)
        If index < 0 Then
            Return False
        End If
        Dim scrollSelectionForm_ As ScrollSelectionForm = rtsPlayerLayerInterface_.getCurrentScrollSelectionForm()
        Dim item As ABCustomItem = scrollSelectionForm_.[get](index)
        If item Is Nothing Then
            Return False
        End If
        Me.processStickyGameSpecific(associatedRtsLayer, rtsPlayerLayerInterface_, layerManager_, item, index)
        Return True
        End Function
    

        Public Overridable Overloads Sub processStickyGameSpecific(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerManager_ As AllBinaryLayerManager, ByVal item As ABCustomItem, ByVal index As Integer)
        End Sub
    

        Public Overridable Overloads Function getItemAt(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal point As GPoint) As ABCustomItem
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Point: ").append(StringUtil.getInstance().toString(point))), Me, "getItemAt")
        Dim scrollSelectionForm_ As ScrollSelectionForm = rtsPlayerLayerInterface_.getCurrentScrollSelectionForm()
        Return scrollSelectionForm_.getSelectedItem(point)
        End Function
    

        Public Overridable Overloads Function getIndexAt(ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal point As GPoint) As Integer
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Point: ").append(StringUtil.getInstance().toString(point))), Me, "getItemAt")
        Dim scrollSelectionForm_ As ScrollSelectionForm = rtsPlayerLayerInterface_.getCurrentScrollSelectionForm()
        Return scrollSelectionForm_.getSelectedIndexForPoint(point)
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal layerManager_ As AllBinaryLayerManager, ByVal aItem As ABCustomItem, ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As CollidableDestroyableDamageableLayer
        Dim item As LayerInterfaceFactoryImageItem = CType(aItem, LayerInterfaceFactoryImageItem)
        Dim layerInterfaceFactoryInterface_ As LayerInterfaceFactoryInterface = item.getLayerInterfaceFactoryInterface()
        Dim cellPoint As GPoint = geographicMapCellPosition_.getPoint()
        If layerInterfaceFactoryInterface_ IsNot Nothing Then
            Me.f_hashtable.put(AllBinaryGameLayerManager.f_ID, layerManager_)
            Return CType(layerInterfaceFactoryInterface_.getNextInstance(Me.getHashtable(), cellPoint.getX(), cellPoint.getY(), cellPoint.getZ()), RTSLayer)
        End If
        Return CollidableDestroyableDamageableLayer.getNullInstance()
        End Function
    

        Public Overridable Overloads Function getSelectedGeographicCellPosition() As GeographicMapCellPosition
        Return Me.f_selectedGeographicCellPosition
        End Function
    

        Public Overridable Overloads Sub setSelectedGeographicCellPosition(ByVal selectedGeographicCellPosition As GeographicMapCellPosition)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Selected GeographicMapCellPosition: ").append(JR.toString(selectedGeographicCellPosition))), Me, "setSelectedGeographicCellPosition")
        Me.f_selectedGeographicCellPosition = selectedGeographicCellPosition
        End Sub
    

        Public Overridable Overloads Function isStickyItemSelected() As Boolean
        Return Me.f_stickyItemSelected
        End Function
    

        Public Overridable Overloads Sub setStickyItemSelected(ByVal stickyItemSelected As Boolean)
        Me.f_stickyItemSelected = stickyItemSelected
        End Sub
    

        Public Overridable Overloads Function getSelectedStickyItem() As ABCustomItem
        Return Me.f_selectedStickyItem
        End Function
    

        Public Overridable Overloads Sub setSelectedStickyItem(ByVal selectedStickyItem As ABCustomItem)
        Me.f_selectedStickyItem = selectedStickyItem
        End Sub
    

        Public Overridable Overloads Function getSelectedStickyItemIndex() As Integer
        Return Me.f_selectedStickyItemIndex
        End Function
    

        Public Overridable Overloads Sub setSelectedStickyItemIndex(ByVal selectedStickyItemIndex As Integer)
        Me.f_selectedStickyItemIndex = selectedStickyItemIndex
        End Sub
    

        Public Overridable Overloads Function getHashtable() As ABHashtable
        Return Me.f_hashtable
        End Function
    End Class

End Namespace

