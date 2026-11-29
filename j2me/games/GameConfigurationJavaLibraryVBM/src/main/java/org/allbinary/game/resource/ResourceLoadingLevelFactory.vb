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

    Public Class ResourceLoadingLevelFactory
        Public f_LOAD_EARLY As ResourceLoadingLevel
        Public f_LOAD_TOUCH As ResourceLoadingLevel
        Public f_LOAD_GAME As ResourceLoadingLevel
        Public f_LEVEL As ResourceLoadingLevel
        Public f_MAX_LEVEL As ResourceLoadingLevel
        Public f_LOAD_ALL As ResourceLoadingLevel
        Public f_RESOURCE_LOADING_LEVEL_ARRAY As ResourceLoadingLevel()
        Public Shared f_instance As ResourceLoadingLevelFactory

        Shared Sub New()
            ResourceLoadingLevelFactory.f_instance = New ResourceLoadingLevelFactory()
        End Sub

        Public Sub New()
            Me.jfields_ResourceLoadingLevelFactory()
        End Sub

        Private Sub jfields_ResourceLoadingLevelFactory()
            Me.f_LOAD_EARLY = New ResourceLoadingLevel("Load Early", JInteger.f_MAX_VALUE)
            Me.f_LOAD_TOUCH = New ResourceLoadingLevel("Load Touch", JInteger.f_MAX_VALUE - 1)
            Me.f_LOAD_GAME = New ResourceLoadingLevel("Load Game", JInteger.f_MAX_VALUE - 2)
            Me.f_LEVEL = New ResourceLoadingLevel("Level", JInteger.f_MAX_VALUE - 99)
            Me.f_MAX_LEVEL = New ResourceLoadingLevel("Max Level", JInteger.f_MAX_VALUE - 100)
            Me.f_LOAD_ALL = New ResourceLoadingLevel("Load All", -1)
            Me.f_RESOURCE_LOADING_LEVEL_ARRAY = New ResourceLoadingLevel() {Me.f_LOAD_ALL, Me.f_MAX_LEVEL, Me.f_LEVEL, Me.f_LOAD_GAME, Me.f_LOAD_TOUCH, Me.f_LOAD_EARLY}
        End Sub
    

        Public Shared Overloads Function getInstance() As ResourceLoadingLevelFactory
        Return ResourceLoadingLevelFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getLevelString(ByVal level As Integer) As String
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_RESOURCE_LOADING_LEVEL_ARRAY.Length
            If level = Me.f_RESOURCE_LOADING_LEVEL_ARRAY(index).getLevel() Then
                Return Me.f_RESOURCE_LOADING_LEVEL_ARRAY(index).getName()
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return JInteger.toString(level)
        End Function
    End Class

End Namespace

