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

    Public Class CommonGameInitialization
        Inherits BaseGameInitialization
        Public f_commonStrings As CommonStrings

        Private Sub jfields_CommonGameInitialization()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal resourceInitializationArray As ResourceInitialization(), ByVal portion As Integer)
            MyBase.New(resourceInitializationArray, portion)
            Me.jfields_CommonGameInitialization()
        
        End Sub
    

        Public Overloads Overrides Sub init(ByVal abeClientInformation As AbeClientInformationInterface, ByVal commandListener_ As CommandListener, ByVal level As Integer)
        MyBase.init(abeClientInformation, commandListener_, level)
        Dim resourceLoadingLevelFactory_ As ResourceLoadingLevelFactory = ResourceLoadingLevelFactory.getInstance()
        If (Not (Me.isGameInitialized())) AndAlso (level = resourceLoadingLevelFactory_.f_LOAD_ALL.getLevel()) Then
            Me.setGameInitialized(True)
            Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
            SmallIntegerSingletonFactory.getInstance().init()
            progressCanvas_.addNormalPortion(50, "Integers")
            PointFactory.getInstance().init()
            progressCanvas_.addNormalPortion(50, "Points")
            AngleFactory.getInstance()
            progressCanvas_.addNormalPortion(50, "Angles")
            Me.initGame()
            Me.f_resourceInitializationArray(Me.f_GAME_RESOURCES).init()
        End If
        MyBase.resourceInitialization(level)
        End Sub
    

        Public Overridable Overloads Sub initGame()
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    End Class

End Namespace

