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

    Public Class AllBinaryGameLayerManager
        Inherits AllBinaryLayerManager
        Public f_backgroundBasicColor As BasicColor
        Public f_foregroundBasicColor As BasicColor
        Public f_gameInfo As GameInfo
        Public f_playerGameInputCompositeInterface As PlayerGameInputCompositeInterface
        Public Shared f_NULL_ALLBINARY_LAYER_MANAGER As Object
        Public Shared f_ID As Object

        Shared Sub New()
            AllBinaryGameLayerManager.f_NULL_ALLBINARY_LAYER_MANAGER = NullUtil.getInstance().f_NULL_OBJECT
            AllBinaryGameLayerManager.f_ID = SmallIntegerSingletonFactory.getInstance().getAt(22)
        End Sub

        Private Sub jfields_AllBinaryGameLayerManager()
            Me.f_playerGameInputCompositeInterface = NullPlayerGameInputComposite.f_NULL_PLAYER_GAME_INPUT_COMPOSITE
        End Sub
    

        Public Shared Overloads Function getNullInstance() As AllBinaryGameLayerManager
        If JR.same(AllBinaryGameLayerManager.f_NULL_ALLBINARY_LAYER_MANAGER, NullUtil.getInstance().f_NULL_OBJECT) Then
            AllBinaryGameLayerManager.f_NULL_ALLBINARY_LAYER_MANAGER = New AllBinaryGameLayerManager(BasicColorFactory.getInstance().f_BLACK, BasicColorFactory.getInstance().f_WHITE, GameInfo.f_NONE)
        End If
        Return CType(AllBinaryGameLayerManager.f_NULL_ALLBINARY_LAYER_MANAGER, AllBinaryGameLayerManager)
        End Function
    

        Public Sub New(ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor, ByVal gameInfo_ As GameInfo)
            Me.jfields_AllBinaryGameLayerManager()
        Me.f_backgroundBasicColor = backgroundBasicColor
        Me.f_foregroundBasicColor = foregroundBasicColor
        Dim itemColorFactory_ As ItemColorFactory = ItemColorFactory.getInstance()
        itemColorFactory_.f_INVERT_PAINT = Me.f_backgroundBasicColor.intValue()
        itemColorFactory_.f_PAINT = Me.f_foregroundBasicColor.intValue()
        Me.f_gameInfo = gameInfo_
        End Sub
    

        Public Overridable Overloads Function getLayerManager() As AllBinaryLayerManager
        Return Me
        End Function
    

        Public Overridable Overloads Sub init()
        End Sub
    

        Public Overridable Overloads Function getBackgroundBasicColor() As BasicColor
        Return Me.f_backgroundBasicColor
        End Function
    

        Public Overridable Overloads Sub setBackgroundBasicColor(ByVal backgroundBasicColor As BasicColor)
        Me.f_backgroundBasicColor = backgroundBasicColor
        ItemColorFactory.getInstance().f_INVERT_PAINT = Me.f_backgroundBasicColor.intValue()
        End Sub
    

        Public Overridable Overloads Function getForegroundBasicColor() As BasicColor
        Return Me.f_foregroundBasicColor
        End Function
    

        Public Overridable Overloads Sub setForegroundBasicColor(ByVal foregroundBasicColor As BasicColor)
        Me.f_foregroundBasicColor = foregroundBasicColor
        ItemColorFactory.getInstance().f_PAINT = Me.f_foregroundBasicColor.intValue()
        End Sub
    

        Public Overridable Overloads Function getGameInfo() As GameInfo
        Return Me.f_gameInfo
        End Function
    

        Public Overridable Overloads Sub setGameInfo(ByVal gameInfo_ As GameInfo)
        Me.f_gameInfo = gameInfo_
        End Sub
    

        Public Overridable Overloads Sub setLayerProcessorList(ByVal list As BasicArrayList)
        Dim layerProcessorInterfaceArray As LayerProcessor() = New LayerProcessor((list.size()) - 1) {}
        Dim size As Integer = layerProcessorInterfaceArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            layerProcessorInterfaceArray(index) = CType(list.f_objectArray(index), LayerProcessor)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.setLayerProcessorArray(layerProcessorInterfaceArray)
        End Sub
    

        Public Overridable Overloads Sub setPlayerGameInputCompositeInterface(ByVal playerGameInputCompositeInterface_ As PlayerGameInputCompositeInterface)
        Me.f_playerGameInputCompositeInterface = playerGameInputCompositeInterface_
        End Sub
    

        Public Overridable Overloads Function getPlayerGameInputCompositeInterface() As PlayerGameInputCompositeInterface
        Return Me.f_playerGameInputCompositeInterface
        End Function
    End Class

End Namespace

