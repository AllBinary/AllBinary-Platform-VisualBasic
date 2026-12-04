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
    

        Public Sub New(ByVal groupInterface_ As Group())
            MyBase.New(groupInterface_)
            Me.jfields_TechRTSFormInput()
        
        Dim basicColorFactory_ As BasicColorFactory = BasicColorFactory.getInstance()
        Me.f_noMoneyGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_NO_MONEY, SmallIntegerSingletonFactory.getInstance().getAt(2), basicColorFactory_.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        End Sub
    

        Public Overloads Overrides Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager)
        MyBase.setAllBinaryGameLayerManager(allBinaryGameLayerManager_)
        Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(allBinaryGameLayerManager_, GeographicMapCompositeInterface)
        Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
        Me.f_noMoneyGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        End Sub
    

        Public Overloads Overrides Sub processGameSpecific(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerManager_ As AllBinaryLayerManager, ByVal item As ABCustomItem, ByVal itemIndex As Integer)
        MyBase.process(layerManager_)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim stringMaker_ As StringMaker = New StringMaker()
        Dim technologyRTSInterfaceImageItem_ As TechnologyRTSInterfaceImageItem = CType(item, TechnologyRTSInterfaceImageItem)
        Dim rtsInterface_ As RTSInterface = technologyRTSInterfaceImageItem_.getRtsInterface()
        Me.f_logUtil.putF(JR.toString(stringMaker_.append("isUpgradeable: ").appendboolean(rtsInterface_.isUpgradeable())), Me, commonStrings_.f_PROCESS)
        If rtsInterface_.isUpgradeable() Then
            Dim cost As Integer = rtsInterface_.getUpgradeCost()
            Dim capital_ As Capital = rtsPlayerLayerInterface_.getCapital()
            stringMaker_.delete(0, stringMaker_.length())
            Me.f_logUtil.putF(JR.toString(stringMaker_.appendint(cost).append("<=").appendint(capital_.getTotalMoney())), Me, commonStrings_.f_PROCESS)
            If cost <= capital_.getTotalMoney() Then
                rtsPlayerLayerInterface_.add(BuildingSound.getInstance())
                capital_.removeMoney(cost)
                rtsInterface_.upgrade()
                technologyRTSInterfaceImageItem_.update()
                TechEventHandler.getInstance().fireEvent(Me.f_EVENT)
            Else
                rtsPlayerLayerInterface_.add(ErrorSound.getInstance())
                If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                    GameNotificationEventHandler.getInstance().fireEvent(Me.f_noMoneyGameNotificationEvent)
                End If
            End If
        End If
        End Sub
    End Class

End Namespace

