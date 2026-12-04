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

    Public Class SelectedRTSLayersPlayerGameInput
        Inherits PlayerGameInput
        Public f_inputProcessorArray As GameInputProcessor()
        Public f_list As BasicArrayList
        Public f_isSingleKeyProcessing As Boolean
        Public f_selectedRTSLayersList As BasicArrayList
        Public f_preSelectedRTSLayersList As BasicArrayList
        Public f_paintSelectedRTSLayersList As BasicArrayList
        Public f_rtsPlayerLayerInterface As RTSPlayerLayerInterface
        Public f_selectRTSLayerVisitorInterface As Visitor
        Public f_upgradeGameNotificationEvent As GameNotificationEvent
        Public f_noMoneyGameNotificationEvent As GameNotificationEvent
        Public f_downgradeGameNotificationEvent As GameNotificationEvent

        Private Sub jfields_SelectedRTSLayersPlayerGameInput()
            Me.f_inputProcessorArray = New GameInputProcessor((InputFactory.getInstance().f_MAX) - 1) {}
            Me.f_isSingleKeyProcessing = Features.getInstance().isFeature(InputFeatureFactory.getInstance().f_SINGLE_KEY_REPEAT_PRESS) OrElse Features.getInstance().isFeature(InputFeatureFactory.getInstance().f_SINGLE_KEY_PRESS)
            Me.f_selectedRTSLayersList = New BasicArrayListD()
            Me.f_preSelectedRTSLayersList = New BasicArrayListD()
            Me.f_paintSelectedRTSLayersList = BasicArrayListUtil.getInstance().getImmutableInstance()
        End Sub
    

        Public Sub New(ByVal towerInfoPaintable As RTSLayerInfoPaintable, ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal list As BasicArrayList, ByVal playerInputId As Integer, ByVal selectRTSLayerVisitorFactoryInterface_ As SelectRTSLayerVisitorFactoryInterface)
            MyBase.New(list, New BasicArrayListD(), playerInputId)
            Me.jfields_SelectedRTSLayersPlayerGameInput()
        
        Me.initInputProcessors()
        Me.f_rtsPlayerLayerInterface = rtsPlayerLayerInterface_
        Me.f_list = list
        Me.f_selectRTSLayerVisitorInterface = selectRTSLayerVisitorFactoryInterface_.create(Me)
        Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Dim basicColorFactory_ As BasicColorFactory = BasicColorFactory.getInstance()
        Me.f_upgradeGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_UPGRADE, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_PINK, BooleanFactory.getInstance().f_FALSE)
        Me.f_noMoneyGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_NO_MONEY, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_PINK, BooleanFactory.getInstance().f_FALSE)
        Me.f_downgradeGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_DOWNGRADE, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_PINK, BooleanFactory.getInstance().f_FALSE)
        End Sub
    

        Public Overridable Overloads Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager)
        Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(allBinaryGameLayerManager_, GeographicMapCompositeInterface)
        Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
        Me.f_upgradeGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        Me.f_noMoneyGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        Me.f_downgradeGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        End Sub
    

        Public Overridable Overloads Function isSelected(ByVal rtsLayer_ As RTSLayer) As Boolean
        If Me.f_selectedRTSLayersList.contains(rtsLayer_) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Sub upgrade()
        Dim anyChanged As Boolean = False
        If True Then
        Dim index As Integer = Me.f_selectedRTSLayersList.size() - 1
        Do While index >= 0
            Dim rtsLayer_ As RTSLayer = CType(Me.f_selectedRTSLayersList.[get](index), RTSLayer)
            If rtsLayer_.isUpgradeable() Then
                Dim capital_ As Capital = Me.f_rtsPlayerLayerInterface.getCapital()
                Dim upgradeCost As Integer = rtsLayer_.getUpgradeCost()
                If upgradeCost <= capital_.getTotalMoney() Then
                    anyChanged = True
                    Me.f_rtsPlayerLayerInterface.add(UpgradeSound.getInstance())
                    rtsLayer_.upgrade()
                    capital_.removeMoney(upgradeCost)
                    If Not (Me.f_rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) Then
                        GameNotificationEventHandler.getInstance().fireEvent(Me.f_upgradeGameNotificationEvent)
                    End If
                Else
                    Me.f_rtsPlayerLayerInterface.add(ErrorSound.getInstance())
                    If Not (Me.f_rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) Then
                        GameNotificationEventHandler.getInstance().fireEvent(Me.f_noMoneyGameNotificationEvent)
                    End If
                End If
            End If
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        If anyChanged Then
            Dim rtsPlayerGameInput_ As RTSPlayerGameInput = (CType(Me.f_rtsPlayerLayerInterface.getPlayerGameInput(), RTSPlayerGameInput))
            rtsPlayerGameInput_.updatePaintable()
        End If
        End Sub
    

        Public Overridable Overloads Sub downgrade()
        Dim anyChanged As Boolean = False
        If True Then
        Dim index As Integer = Me.f_selectedRTSLayersList.size()
        Do While (JR.preDec(index)) >= 0
            Dim rtsLayer_ As RTSLayer = CType(Me.f_selectedRTSLayersList.[get](index), RTSLayer)
            If rtsLayer_.isDowngradeable() Then
                anyChanged = True
                Me.f_rtsPlayerLayerInterface.add(DowngradeSound.getInstance())
                Dim downgradeCost As Integer = rtsLayer_.getDowngradeCost()
                rtsLayer_.downgrade()
                Dim capital_ As Capital = Me.f_rtsPlayerLayerInterface.getCapital()
                capital_.addMoney(downgradeCost)
                If Not (Me.f_rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) Then
                    GameNotificationEventHandler.getInstance().fireEvent(Me.f_downgradeGameNotificationEvent)
                End If
            End If
        jcontinue2:
        Loop
        End If
        jbreak2:
        If anyChanged Then
            Dim rtsPlayerGameInput_ As RTSPlayerGameInput = (CType(Me.f_rtsPlayerLayerInterface.getPlayerGameInput(), RTSPlayerGameInput))
            rtsPlayerGameInput_.updatePaintable()
        End If
        End Sub
    

        Public Overridable Overloads Sub initInputProcessors()
        Me.f_inputProcessorArray(Canvas.f_KEY_NUM1) = New SelectedRTSLayersPlayerUpgradeGameInputProcessor(Me)
        Me.f_inputProcessorArray(Canvas.f_KEY_NUM3) = New SelectedRTSLayersPlayerDowngradeGameInputProcessor(Me)
        GameInputProcessorUtil.init(Me.f_inputProcessorArray)
        End Sub
    

        Public Overridable Overloads Sub processInputKey(ByVal key As Integer)
        If Me.f_selectedRTSLayersList IsNot Nothing Then
            Me.f_inputProcessorArray(key).processEvent(AllBinaryGameLayerManager.getNullInstance(), GameKeyEvent.f_NONE)
        End If
        End Sub
    

        Public Overridable Overloads Sub processInput(ByVal layerManager_ As AllBinaryLayerManager)
        Try
            Dim size As Integer = Me.f_list.size()
            Dim key As Integer = 0
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim gameKeyEvent_ As GameKeyEvent = CType(Me.f_list.[get](index), GameKeyEvent)
                key = gameKeyEvent_.getKey()
                Me.processInputKey(key)
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
            If Me.f_isSingleKeyProcessing Then
                Me.clear()
            Else
                Me.update()
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_gameInputStrings.f_PROCESS_INPUT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getSelectedBasicArrayList() As BasicArrayList
        Return Me.f_selectedRTSLayersList
        End Function
    

        Public Overridable Overloads Sub addSelectedRTSLayer(ByVal selectedLayer As RTSLayer)
        Me.f_paintSelectedRTSLayersList = BasicArrayListUtil.getInstance().getImmutableInstance()
        If JR.same(selectedLayer, CollidableDestroyableDamageableLayer.getNullInstance()) Then
            Me.deselectAll()
            Me.f_selectedRTSLayersList.clear()
        Else
            If Not (Me.f_selectedRTSLayersList.contains(selectedLayer)) Then
                Me.f_selectedRTSLayersList.add(selectedLayer)
            End If
        End If
        Me.f_paintSelectedRTSLayersList = Me.f_selectedRTSLayersList
        End Sub
    

        Public Overridable Overloads Sub setSelectedRTSLayer(ByVal selectedLayer As CollidableDestroyableDamageableLayer)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Selected Layer: ")
        If selectedLayer IsNot Nothing Then
            stringBuffer.append(selectedLayer.getName())
        End If
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "setSelectedRTSLayer")
        Me.f_paintSelectedRTSLayersList = BasicArrayListUtil.getInstance().getImmutableInstance()
        Me.f_selectRTSLayerVisitorInterface.visit(selectedLayer)
        Me.deselectAll()
        If Me.f_selectedRTSLayersList.size() > 0 Then
            Me.getPreSelectedRTSLayersList().clear()
            Dim tempList As BasicArrayList = Me.getPreSelectedRTSLayersList()
            Me.f_preSelectedRTSLayersList = Me.f_selectedRTSLayersList
            Me.f_selectedRTSLayersList = tempList
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Preselected: ").append(JR.toString(Me.f_preSelectedRTSLayersList))), Me, "setSelectedRTSLayer")
        End If
        If Not JR.same(selectedLayer, CollidableDestroyableDamageableLayer.getNullInstance()) Then
            Me.f_selectedRTSLayersList.add(selectedLayer)
        End If
        Me.f_paintSelectedRTSLayersList = Me.f_selectedRTSLayersList
        End Sub
    

        Public Overridable Overloads Function getLastSelectedRtsLayer() As CollidableDestroyableDamageableLayer
        If Me.isAnyRTSLayerSelected() Then
            Return CType(Me.f_selectedRTSLayersList.[get](Me.f_selectedRTSLayersList.size() - 1), CollidableDestroyableDamageableLayer)
        Else
            Return CollidableDestroyableDamageableLayer.getNullInstance()
        End If
        End Function
    

        Public Overridable Overloads Sub selectAllPreselected()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Select all Preselected: ")
        stringBuffer.append(JR.toString(Me.f_preSelectedRTSLayersList))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selectAllPreselected")
        If True Then
        Dim index As Integer = Me.f_preSelectedRTSLayersList.size() - 1
        Do While index >= 0
            Dim rtsLayer_ As RTSLayer = CType(Me.f_preSelectedRTSLayersList.[get](index), RTSLayer)
            rtsLayer_.[select]()
        jcontinue4:
            index -= 1
        Loop
        End If
        jbreak4:
        End Sub
    

        Public Overridable Overloads Sub deselectAllPreselected()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Deselect all Preselected: ")
        stringBuffer.append(JR.toString(Me.f_preSelectedRTSLayersList))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "deselectAllPreselected")
        If True Then
        Dim index As Integer = Me.f_preSelectedRTSLayersList.size() - 1
        Do While index >= 0
            Dim rtsLayer_ As RTSLayer = CType(Me.f_preSelectedRTSLayersList.[get](index), RTSLayer)
            rtsLayer_.deselect()
        jcontinue5:
            index -= 1
        Loop
        End If
        jbreak5:
        Me.f_preSelectedRTSLayersList.clear()
        End Sub
    

        Public Overridable Overloads Sub deselectAll()
        If True Then
        Dim index As Integer = Me.f_selectedRTSLayersList.size() - 1
        Do While index >= 0
            Dim rtsLayer_ As RTSLayer = CType(Me.f_selectedRTSLayersList.[get](index), RTSLayer)
            rtsLayer_.deselect()
        jcontinue6:
            index -= 1
        Loop
        End If
        jbreak6:
        End Sub
    

        Public Overridable Overloads Function isAnyRTSLayerSelected() As Boolean
        If Me.f_selectedRTSLayersList.size() = 0 Then
            Return False
        End If
        Return True
        End Function
    

        Public Overridable Overloads Function getPaintSelectedRTSLayersList() As BasicArrayList
        Return Me.f_paintSelectedRTSLayersList
        End Function
    

        Public Overridable Overloads Function getPreSelectedRTSLayersList() As BasicArrayList
        Return Me.f_preSelectedRTSLayersList
        End Function
    End Class

End Namespace

