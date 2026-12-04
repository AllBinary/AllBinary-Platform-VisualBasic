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

    Public Class BaseGameInitialization
        Implements GameInitializationInterface
        Public f_resourceInitializationArray As ResourceInitialization()
        Public f_portion As Integer
        Public f_initialized As Boolean
        Public f_EARLY_RESOURCES As Integer
        Public f_GAME_RESOURCES As Integer
        Public f_EARLY_CHANGABLE_RESOURCES As Integer
        Public f_GAME_CHANGABLE_RESOURCES As Integer
        Public f_gameInitialized As Boolean
        Public f_allLoaded As Boolean
        Public Shared f_NULL_BASE_GAME_INITIALIZATION As BaseGameInitialization

        Shared Sub New()
            BaseGameInitialization.f_NULL_BASE_GAME_INITIALIZATION = New BaseGameInitialization(New ResourceInitialization((0) - 1) {}, 0)
        End Sub

        Private Sub jfields_BaseGameInitialization()
            Me.f_EARLY_RESOURCES = 0
            Me.f_GAME_RESOURCES = 1
            Me.f_EARLY_CHANGABLE_RESOURCES = 2
            Me.f_GAME_CHANGABLE_RESOURCES = 3
        End Sub
    

        Public Sub New(ByVal resourceInitializationArray As ResourceInitialization(), ByVal portion As Integer)
            Me.jfields_BaseGameInitialization()
        Me.f_resourceInitializationArray = resourceInitializationArray
        Me.f_portion = portion
        End Sub
    

        Public Overridable Overloads Sub initKey(ByVal portion As Integer)
        End Sub
    

        Public Overridable Overloads Sub initKeyMapping(ByVal abeClientInformation As AbeClientInformationInterface, ByVal portion As Integer)
        If ChangedGameFeatureListener.getInstance().isChangedFeature(InputFeatureFactory.getInstance().f_INPUT_MAPPING) Then
            PlatformInputMappingFactory.getInstance().getPersistentInputMappingInstance().init(abeClientInformation)
            ProgressCanvasFactory.getInstance().addNormalPortion(50, "Game Keys")
            ChangedGameFeatureListener.getInstance().remove(InputFeatureFactory.getInstance().f_INPUT_MAPPING)
        End If
        End Sub
    

        Public Overridable Overloads Sub init(ByVal abeClientInformation As AbeClientInformationInterface, ByVal commandListener_ As CommandListener, ByVal level As Integer)
        Dim resourceLoadingLevelFactory_ As ResourceLoadingLevelFactory = ResourceLoadingLevelFactory.getInstance()
        If (Not (Me.isInitialized())) AndAlso ((level = resourceLoadingLevelFactory_.f_LOAD_ALL.getLevel()) OrElse (level = resourceLoadingLevelFactory_.f_LOAD_EARLY.getLevel())) Then
            Dim localPortion As Integer = 40
            If level = resourceLoadingLevelFactory_.f_LOAD_EARLY.getLevel() Then
                localPortion = 8
            End If
            Me.setInitialized(True)
            Me.initKey(Me.getPortion())
            Me.initKeyMapping(abeClientInformation, Me.getPortion())
            GameKeyEventFactory.getInstance().init()
            Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
            progressCanvas_.addNormalPortion(localPortion, "Game Key Events")
            BasicTouchInputFactory.getInstance().init(PlatformInputMappingFactory.getInstance().getPersistentInputMappingInstance().getInputMapping())
            CancelTouchButtonInputFactory.getInstance()
            progressCanvas_.addNormalPortion(localPortion, "Touch Input")
            CompleteMotionGestureInputToGameMotionGestureInput.getInstance().init()
            progressCanvas_.addNormalPortion(localPortion, "Motion Input")
            GameFeatureImageCacheFactory.init()
            progressCanvas_.addNormalPortion(localPortion, "Image Cache")
            Me.f_resourceInitializationArray(Me.f_EARLY_RESOURCES).init()
        End If
        End Sub
    

        Public Overridable Overloads Sub resourceInitialization(ByVal level As Integer)
        Dim resourceLoadingLevelFactory_ As ResourceLoadingLevelFactory = ResourceLoadingLevelFactory.getInstance()
        If Me.resourceAnimationChange() AndAlso (level = resourceLoadingLevelFactory_.f_LOAD_EARLY.getLevel()) Then
            Me.clearResources()
            Me.f_resourceInitializationArray(Me.f_EARLY_CHANGABLE_RESOURCES).init()
        End If
        If Me.resourceAnimationChange() AndAlso (level = resourceLoadingLevelFactory_.f_LOAD_ALL.getLevel()) Then
            If Me.f_allLoaded Then
                Me.clearResources()
            End If
            If FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance().getList().size() = 0 Then
                Me.f_resourceInitializationArray(Me.f_EARLY_CHANGABLE_RESOURCES).init()
            End If
            Me.f_resourceInitializationArray(Me.f_GAME_CHANGABLE_RESOURCES).init()
            Me.f_allLoaded = True
        End If
        End Sub
    

        Public Overridable Overloads Function resourceAnimationChange() As Boolean
        Dim changedGameFeatureListener_ As ChangedGameFeatureListener = ChangedGameFeatureListener.getInstance()
        Dim gameConfigurationCentral_ As GameConfigurationCentral = GameConfigurationCentral.getInstance()
        If changedGameFeatureListener_.isChangedGameConfiguration(gameConfigurationCentral_.f_SCALE) Then
            Return True
        End If
        If ChangedGameFeatureListener.getInstance().isChangedFeature(MainFeatureFactory.getInstance().f_STATIC) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overloads Sub clearResources()
        Me.f_allLoaded = False
        GameFeatureImageCacheFactory.releaseAll()
        Dim featuredAnimationInterfaceFactoryInterfaceFactory_ As FeaturedAnimationInterfaceFactoryInterfaceFactory = FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance()
        featuredAnimationInterfaceFactoryInterfaceFactory_.clear()
        FeaturedResourceRelativeRelationshipFactory.getInstance().clear()
        End Sub
    

        Public Overridable Overloads Sub setGameInitialized(ByVal gameInitialized As Boolean)
        Me.f_gameInitialized = gameInitialized
        End Sub
    

        Public Overridable Overloads Function isGameInitialized() As Boolean
        Return Me.f_gameInitialized
        End Function
    

        Public Overridable Overloads Function getPortion() As Integer
        Return Me.f_portion
        End Function
    

        Public Overridable Overloads Sub setInitialized(ByVal initialized As Boolean)
        Me.f_initialized = initialized
        End Sub
    

        Public Overridable Overloads Function isInitialized() As Boolean
        Return Me.f_initialized
        End Function

        Private Sub jimpl_GameInitializationInterface_init_1(ByVal jp0 As AbeClientInformationInterface, ByVal jp1 As CommandListener, ByVal jp2 As Integer) Implements GameInitializationInterface.init
            Me.init(jp0, jp1, jp2)
        End Sub
    End Class

End Namespace

