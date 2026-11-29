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

    Public Class TechRTSFormInput
        Inherits RTSFormInput
        Public f_EVENT As AllBinaryEventObject
        Public f_noMoneyGameNotificationEvent As GameNotificationEvent

        Private Sub jfields_TechRTSFormInput()
            Me.f_EVENT = New AllBinaryEventObject(Me)
        End Sub
    

        Public Sub New(ByVal groupInterface As Group())
            MyBase.New(groupInterface)
            Me.jfields_TechRTSFormInput()
        
        Dim basicColorFactory As BasicColorFactory = BasicColorFactory.getInstance()
        Me.f_noMoneyGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_NO_MONEY, SmallIntegerSingletonFactory.getInstance().getAt(2), basicColorFactory.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        End Sub
    

        Public Overloads Overrides Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager As AllBinaryGameLayerManager)
        MyBase.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(allBinaryGameLayerManager, GeographicMapCompositeInterface)
        Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
        Me.f_noMoneyGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        End Sub
    

        Public Overloads Overrides Sub processGameSpecific(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface As RTSPlayerLayerInterface, ByVal layerManager As AllBinaryLayerManager, ByVal item As ABCustomItem, ByVal itemIndex As Integer)
        MyBase.process(layerManager)
        Dim commonStrings As CommonStrings = CommonStrings.getInstance()
        Dim stringMaker As StringMaker = New StringMaker()
        Dim technologyRTSInterfaceImageItem As TechnologyRTSInterfaceImageItem = CType(item, TechnologyRTSInterfaceImageItem)
        Dim rtsInterface As RTSInterface = technologyRTSInterfaceImageItem.getRtsInterface()
        Me.f_logUtil.putF(JR.toString(stringMaker.append("isUpgradeable: ").appendboolean(rtsInterface.isUpgradeable())), Me, commonStrings.f_PROCESS)
        If rtsInterface.isUpgradeable() Then
            Dim cost As Integer = rtsInterface.getUpgradeCost()
            Dim capital As Capital = rtsPlayerLayerInterface.getCapital()
            stringMaker.delete(0, stringMaker.length())
            Me.f_logUtil.putF(JR.toString(stringMaker.appendint(cost).append("<=").appendint(capital.getTotalMoney())), Me, commonStrings.f_PROCESS)
            If cost <= capital.getTotalMoney() Then
                rtsPlayerLayerInterface.add(BuildingSound.getInstance())
                capital.removeMoney(cost)
                rtsInterface.upgrade()
                technologyRTSInterfaceImageItem.update()
                TechEventHandler.getInstance().fireEvent(Me.f_EVENT)
            Else
                rtsPlayerLayerInterface.add(ErrorSound.getInstance())
                If Not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) Then
                    GameNotificationEventHandler.getInstance().fireEvent(Me.f_noMoneyGameNotificationEvent)
                End If
            End If
        End If
        End Sub
    End Class

End Namespace

