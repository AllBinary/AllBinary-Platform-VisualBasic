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

    Public Class GameInitializationUtil
        Public f_EVENT As GameInitializedEvent
        Public Shared f_instance As GameInitializationUtil

        Shared Sub New()
            GameInitializationUtil.f_instance = New GameInitializationUtil()
        End Sub

        Public Sub New()
            Me.jfields_GameInitializationUtil()
        End Sub

        Private Sub jfields_GameInitializationUtil()
            Me.f_EVENT = New GameInitializedEvent(Me)
        End Sub
    

        Public Overloads Sub initDemo(ByVal abeClientInformation As AbeClientInformationInterface, ByVal canvas As MyCanvas, ByVal gameInitializationInterfaceFactoryInterface As BasicBuildGameInitializerFactory)
        Dim mainFeatureFactory As MainFeatureFactory = MainFeatureFactory.getInstance()
        If ChangedGameFeatureListener.getInstance().isChangedFeature(mainFeatureFactory.f_STATIC) Then
            Dim gameInitializationInterface As GameInitializationInterface = gameInitializationInterfaceFactoryInterface.getInstance()
            Dim features As Features = Features.getInstance()
            If features.isFeature(mainFeatureFactory.f_LOAD_ALL) Then
                Me.initGame(abeClientInformation, canvas, gameInitializationInterfaceFactoryInterface)
            ElseIf features.isFeature(mainFeatureFactory.f_LOAD_ONDEMAND) Then
                Dim resourceLoadingLevelFactory As ResourceLoadingLevelFactory = ResourceLoadingLevelFactory.getInstance()
                gameInitializationInterface.init(abeClientInformation, canvas.getCustomCommandListener(), resourceLoadingLevelFactory.f_LOAD_EARLY.getLevel())
                Me.f_EVENT.setResourceLoadingLevel(resourceLoadingLevelFactory.f_LOAD_EARLY)
            Else
                Throw JR.toThrow(New JException("No Loading Feature Available"))
            End If
            GameInitializedEventHandler.getInstance().fireEvent(Me.f_EVENT)
        End If
        End Sub
    

        Public Overloads Sub initGame(ByVal abeClientInformation As AbeClientInformationInterface, ByVal canvas As MyCanvas, ByVal gameInitializationInterfaceFactoryInterface As BasicBuildGameInitializerFactory)
        If ChangedGameFeatureListener.getInstance().isChangedFeature(MainFeatureFactory.getInstance().f_STATIC) Then
            Dim gameInitializationInterface As GameInitializationInterface = gameInitializationInterfaceFactoryInterface.getInstance()
            Dim resourceLoadingLevelFactory As ResourceLoadingLevelFactory = ResourceLoadingLevelFactory.getInstance()
            gameInitializationInterface.init(abeClientInformation, canvas.getCustomCommandListener(), resourceLoadingLevelFactory.f_LOAD_ALL.getLevel())
            Me.f_EVENT.setResourceLoadingLevel(resourceLoadingLevelFactory.f_LOAD_ALL)
            GameInitializedEventHandler.getInstance().fireEvent(Me.f_EVENT)
            ChangedGameFeatureListener.getInstance().remove(MainFeatureFactory.getInstance().f_STATIC)
        End If
        End Sub
    

        Public Shared Overloads Function getInstance() As GameInitializationUtil
        Return GameInitializationUtil.f_instance
        End Function
    End Class

End Namespace

