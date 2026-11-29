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

    Public Class RTSPlayerGameInput
        Inherits PlayerGameInput
        Public f_inputProcessorArray As GameInputProcessor()
        Public f_removeInputProcessorArray As GameInputProcessor()
        Public f_inputList As BasicArrayList
        Public f_isSingleKeyProcessing As Boolean
        Public f_gameCanvas As AllBinaryGameCanvas
        Public f_motionGestureInputList As BasicArrayList
        Public f_scrollPlayerGameInput As ScrollMapPlayerGameInput
        Public f_selectedRTSLayerPlayerGameInput As SelectedRTSLayersPlayerGameInput
        Public f_towerInfoPaintable As RTSLayerInfoPaintable
        Public f_rtsPlayerLayerInterface As RTSPlayerLayerInterface
        Public f_layerPositionFinderInterface As LayerPositionFinderInterface
        Public f_selectedRtsFormInput As RTSFormInput

        Private Sub jfields_RTSPlayerGameInput()
            Me.f_inputProcessorArray = New GameInputProcessor((InputFactory.getInstance().f_MAX) - 1) {}
            Me.f_removeInputProcessorArray = New GameInputProcessor((InputFactory.getInstance().f_MAX) - 1) {}
            Me.f_isSingleKeyProcessing = Features.getInstance().isFeature(InputFeatureFactory.getInstance().f_SINGLE_KEY_REPEAT_PRESS) OrElse Features.getInstance().isFeature(InputFeatureFactory.getInstance().f_SINGLE_KEY_PRESS)
            Me.f_motionGestureInputList = New BasicArrayListD()
            Me.f_selectedRtsFormInput = NullRTSFormInputFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal gameCanvas As AllBinaryGameCanvas, ByVal inputList As BasicArrayList, ByVal playerInputId As Integer, ByVal towerInfoPaintable As RTSLayerInfoPaintable, ByVal rtsPlayerLayerInterface As RTSPlayerLayerInterface, ByVal layerPositionFinderInterface As LayerPositionFinderInterface, ByVal selectRTSLayerVisitorFactoryInterface As SelectRTSLayerVisitorFactoryInterface)
            MyBase.New(inputList, New BasicArrayListD(), playerInputId)
            Me.jfields_RTSPlayerGameInput()
        
        Me.initInputProcessors()
        Me.f_gameCanvas = gameCanvas
        Me.f_inputList = inputList
        Me.f_towerInfoPaintable = towerInfoPaintable
        Me.f_rtsPlayerLayerInterface = rtsPlayerLayerInterface
        Me.f_selectedRTSLayerPlayerGameInput = New SelectedRTSLayersPlayerGameInput(Me.getRTSLayerInfoPaintable(), Me.getRtsPlayerLayerInterface(), Me.f_inputList, playerInputId, selectRTSLayerVisitorFactoryInterface)
        If Not JR.same(Me.f_rtsPlayerLayerInterface, NullRTSLayer.f_NULL_RTS_LAYER) Then
            Me.setSelectedRtsFormInput(Me.f_rtsPlayerLayerInterface.getRTSFormInput())
        End If
        Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(Me.f_gameCanvas.getLayerManager(), GeographicMapCompositeInterface)
        Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
        Me.f_scrollPlayerGameInput = New ScrollMapPlayerGameInput(geographicMapInterface, Me.f_inputList, playerInputId)
        Me.f_layerPositionFinderInterface = layerPositionFinderInterface
        End Sub
    

        Public Overridable Overloads Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager As AllBinaryGameLayerManager)
        Me.f_selectedRTSLayerPlayerGameInput.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        If Not JR.same(Me.f_selectedRtsFormInput, NullRTSFormInputFactory.getInstance()) Then
            Me.f_selectedRtsFormInput.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        End If
        End Sub
    

        Public Overridable Overloads Sub onDisplayChangeEvent(ByVal displayChangeEvent As DisplayChangeEvent)
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "onDisplayChangeEvent")
            Me.getRTSLayerInfoPaintable().update()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "onDisplayChangeEvent", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub left()
        Me.f_rtsPlayerLayerInterface.getCurrentScrollSelectionForm().processInputKey(Canvas.f_LEFT)
        End Sub
    

        Public Overridable Overloads Sub right()
        Me.f_rtsPlayerLayerInterface.getCurrentScrollSelectionForm().processInputKey(Canvas.f_RIGHT)
        End Sub
    

        Public Overridable Overloads Sub initInputProcessors()
        Me.f_inputProcessorArray(Canvas.f_LEFT) = New RTSPlayerLeftGameInputProcessor(Me)
        Me.f_inputProcessorArray(Canvas.f_KEY_NUM0) = Me.f_inputProcessorArray(Canvas.f_LEFT)
        Me.f_inputProcessorArray(Canvas.f_RIGHT) = New RTSPlayerRightGameInputProcessor(Me)
        Me.f_inputProcessorArray(Canvas.f_KEY_POUND) = Me.f_inputProcessorArray(Canvas.f_RIGHT)
        Me.f_removeInputProcessorArray(Canvas.f_KEY_NUM1) = New RTSPlayerFireGameInputProcessor(Me)
        Me.f_removeInputProcessorArray(Canvas.f_KEY_NUM3) = Me.f_removeInputProcessorArray(Canvas.f_KEY_NUM1)
        Me.f_removeInputProcessorArray(Canvas.f_KEY_NUM3) = Me.f_removeInputProcessorArray(Canvas.f_KEY_NUM1)
        Me.f_removeInputProcessorArray(Canvas.f_LEFT) = Me.f_removeInputProcessorArray(Canvas.f_KEY_NUM1)
        Me.f_removeInputProcessorArray(Canvas.f_RIGHT) = Me.f_removeInputProcessorArray(Canvas.f_KEY_NUM1)
        Me.f_removeInputProcessorArray(Canvas.f_KEY_NUM0) = Me.f_removeInputProcessorArray(Canvas.f_KEY_NUM1)
        Me.f_removeInputProcessorArray(Canvas.f_KEY_POUND) = Me.f_removeInputProcessorArray(Canvas.f_KEY_NUM1)
        GameInputProcessorUtil.init(Me.f_inputProcessorArray)
        GameInputProcessorUtil.init(Me.f_removeInputProcessorArray)
        End Sub
    

        Public Overridable Overloads Sub processInput(ByVal layerManager As AllBinaryLayerManager)
        Try
            Me.processMotionInput(layerManager)
            Dim size As Integer = Me.f_inputList.size()
            Dim key As Integer = 0
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim gameKeyEvent As GameKeyEvent = CType(Me.f_inputList.[get](index), GameKeyEvent)
                key = gameKeyEvent.getKey()
                Me.getScrollPlayerGameInput().processInputKey(key)
                Me.getSelectedBuildingPlayerGameInput().processInputKey(key)
                Me.f_inputProcessorArray(key).processEvent(layerManager, gameKeyEvent)
                Me.f_removeInputProcessorArray(key).processEvent(layerManager, gameKeyEvent)
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            If Me.isIsSingleKeyProcessing() Then
                Me.clear()
            Else
                Me.update()
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_gameInputStrings.f_PROCESS_INPUT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub processMotionInput(ByVal layerManager As AllBinaryLayerManager)
        End Sub
    

        Public Overridable Overloads Sub [select](ByVal motionGestureEvent As MotionGestureEvent)
        Dim point As GPoint = motionGestureEvent.getCurrentPoint()
        Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(Me.f_gameCanvas.getLayerManager(), GeographicMapCompositeInterface)
        Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
        Dim allBinaryTiledLayer As AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
        Dim x As Integer = point.getX() + allBinaryTiledLayer.getXP()
        Dim y As Integer = point.getY() + allBinaryTiledLayer.getYP()
        Dim geographicMapCellPosition As GeographicMapCellPosition = geographicMapInterface.getCellPositionAtXYNoThrow(x, y)
        If Not JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
            SecondaryPlayerQueueFactory.getInstance().add(SelectSound.getInstance())
            Dim layer As AllBinaryLayer = Me.f_layerPositionFinderInterface.getLayerInterface(geographicMapCellPosition)
            If JR.same(layer, AllBinaryLayer.f_NULL_ALLBINARY_LAYER) Then
                layer = CollidableDestroyableDamageableLayer.getNullInstance()
            Else
                geographicMapCellPosition = geographicMapInterface.getCellPositionAtXY(layer.getXP(), layer.getYP())
            End If
            Dim foundRTSLayer As CollidableDestroyableDamageableLayer = CType(layer, CollidableDestroyableDamageableLayer)
            Me.setSelectedRTSLayer(foundRTSLayer, geographicMapCellPosition)
        Else
            Dim commonLabels As CommonLabels = CommonLabels.getInstance()
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Off Of Map -").append(commonLabels.f_WIDTH_LABEL).appendint(allBinaryTiledLayer.getWidth()).append(commonLabels.f_HEIGHT_LABEL).appendint(allBinaryTiledLayer.getHeight())), Me, "select")
        End If
        End Sub
    

        Public Overridable Overloads Sub setSelectedRTSLayer(ByVal rtsLayer As CollidableDestroyableDamageableLayer, ByVal geographicMapCellPosition As GeographicMapCellPosition)
        Me.getSelectedBuildingPlayerGameInput().setSelectedRTSLayer(rtsLayer)
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics As Graphics)
        Dim geographicMapCellPosition As GeographicMapCellPosition = Me.getSelectedRtsFormInput().getSelectedGeographicCellPosition()
        Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(Me.f_gameCanvas.getLayerManager(), GeographicMapCompositeInterface)
        Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
        Dim allBinaryTiledLayer As AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
        graphics.setColor(BasicColorFactory.getInstance().f_GREEN.intValue())
        Dim list As BasicArrayList = Me.getSelectedBuildingPlayerGameInput().getPaintSelectedRTSLayersList()
        Dim width As Integer = 0
        Dim height As Integer = 0
        If list.size() > 0 Then
            If True Then
            Dim index As Integer = list.size() - 1
            Do While index >= 0
                Dim rtsLayer As RTSLayer = CType(list.[get](index), RTSLayer)
                width = rtsLayer.getWidth()
                height = rtsLayer.getHeight()
                graphics.drawRect(rtsLayer.getXP() - allBinaryTiledLayer.getXP(), rtsLayer.getYP() - allBinaryTiledLayer.getYP(), width, height)
            jcontinue2:
                index -= 1
            Loop
            End If
            jbreak2:
        ElseIf Not JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION) Then
            Dim point As GPoint = geographicMapCellPosition.getPoint()
            width = allBinaryTiledLayer.getCellWidth()
            height = allBinaryTiledLayer.getCellHeight()
            graphics.drawRect(point.getX() - allBinaryTiledLayer.getXP(), point.getY() - allBinaryTiledLayer.getYP(), width, height)
        End If
        End Sub
    

        Public Overridable Overloads Sub updatePaintable()
        End Sub
    

        Public Overridable Overloads Function getSelectedBuildingPlayerGameInput() As SelectedRTSLayersPlayerGameInput
        Return Me.f_selectedRTSLayerPlayerGameInput
        End Function
    

        Public Overridable Overloads Function getSelectedRtsFormInput() As RTSFormInput
        Return Me.f_selectedRtsFormInput
        End Function
    

        Public Overridable Overloads Sub setSelectedRtsFormInput(ByVal selectedRtsFormInput As RTSFormInput)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("RTSFormInput: ").append(StringUtil.getInstance().toString(selectedRtsFormInput))), Me, "setSelectedRtsFormInput")
        Me.f_selectedRtsFormInput = selectedRtsFormInput
        End Sub
    

        Public Overridable Overloads Function getRtsPlayerLayerInterface() As RTSPlayerLayerInterface
        Return Me.f_rtsPlayerLayerInterface
        End Function
    

        Public Overridable Overloads Function getRTSLayerInfoPaintable() As RTSLayerInfoPaintable
        Return Me.f_towerInfoPaintable
        End Function
    

        Public Overridable Overloads Function getMotionGestureInputList() As BasicArrayList
        Return Me.f_motionGestureInputList
        End Function
    

        Public Overridable Overloads Function getGameCanvas() As AllBinaryGameCanvas
        Return Me.f_gameCanvas
        End Function
    

        Public Overridable Overloads Function isIsSingleKeyProcessing() As Boolean
        Return Me.f_isSingleKeyProcessing
        End Function
    

        Public Overridable Overloads Function getScrollPlayerGameInput() As ScrollMapPlayerGameInput
        Return Me.f_scrollPlayerGameInput
        End Function
    End Class

End Namespace

