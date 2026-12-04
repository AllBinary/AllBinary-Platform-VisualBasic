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

    Public Class CombatGameCanvas
        Inherits AllBinaryGameCanvas
        Public Shared f_basicLayerProcessor As BasicLayerProcessor()

        Shared Sub New()
            CombatGameCanvas.f_basicLayerProcessor = New BasicLayerProcessor((0) - 1) {}
        End Sub
    

        Public Sub New(ByVal cmdListener As CommandListener, ByVal gameLayerManager As AllBinaryGameLayerManager, ByVal highScoresFactoryInterface_ As HighScoresFactoryInterface, ByVal gameInitializationInterfaceFactoryInterface_ As BasicBuildGameInitializerFactory, ByVal buffered As Boolean)
            MyBase.New(cmdListener, gameLayerManager, highScoresFactoryInterface_, gameInitializationInterfaceFactoryInterface_, buffered)
        
        End Sub
    

        Public Overloads Sub CombatGameCanvas_init()
        DestroyEventCircularStaticPool.getInstance().init(Me)
        ProgressCanvasFactory.getInstance().addNormalPortion(50, "Destroy Events")
        End Sub
    

        Public Overloads Overrides Sub initApp(ByVal abeClientInformation As AbeClientInformationInterface)
        Me.CombatGameCanvas_init()
        MyBase.initApp(abeClientInformation)
        End Sub
    

        Public Overridable Overloads Sub initConfigurablePortion(ByVal portion As Integer)
        DestroyedLayerProcessor.init()
        ProgressCanvasFactory.getInstance().addNormalPortion(portion, "Basic Processors")
        Dim features_ As Features = Features.getInstance()
        Dim gameFeatureFactory_ As GameFeatureFactory = GameFeatureFactory.getInstance()
        If features_.isFeature(gameFeatureFactory_.f_DROPPED_ITEMS) AndAlso features_.isFeature(gameFeatureFactory_.f_DROPPED_ITEMS_FROM_DEATH) Then
            CombatGameCanvas.f_basicLayerProcessor = New BasicLayerProcessor((2) - 1) {}
            CombatGameCanvas.f_basicLayerProcessor(0) = DestroyedLayerProcessor.getInstance()
            CombatGameCanvas.f_basicLayerProcessor(1) = DropLayerProcessor.getInstance()
        Else
            CombatGameCanvas.f_basicLayerProcessor = New BasicLayerProcessor((1) - 1) {}
            CombatGameCanvas.f_basicLayerProcessor(0) = DestroyedLayerProcessor.getInstance()
        End If
        End Sub
    

        Public Overloads Overrides Sub processPlayingGame()
        MyBase.processPlayingGame()
        If True Then
        Dim index As Integer = CombatGameCanvas.f_basicLayerProcessor.Length
        Do While (JR.preDec(index)) >= 0
            CombatGameCanvas.f_basicLayerProcessor(index).process(Me.f_gameLayerManager)
        jcontinue1:
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Sub cleanupGame()
        MyBase.cleanupGame()
        If True Then
        Dim index As Integer = CombatGameCanvas.f_basicLayerProcessor.Length
        Do While (JR.preDec(index)) >= 0
            CombatGameCanvas.f_basicLayerProcessor(index).getList().clear()
        jcontinue2:
        Loop
        End If
        jbreak2:
        GroupLayerManagerListener.getInstance().clear()
        GroupLayerManagerListener.getInstance().log()
        DestroyedEventHandler.getInstance().removeAllListeners()
        Me.cleanupManager()
        End Sub
    

        Public Overridable Overloads Sub cleanupManager()
        Me.f_gameLayerManager.cleanup()
        End Sub
    End Class

End Namespace

