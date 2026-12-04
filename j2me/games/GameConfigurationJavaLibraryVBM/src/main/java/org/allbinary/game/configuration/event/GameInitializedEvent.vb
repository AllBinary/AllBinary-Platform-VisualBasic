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

    Public Class GameInitializedEvent
        Inherits AllBinaryEventObject
        Public f_resourceLoadingLevel As ResourceLoadingLevel
        Public f_level As Integer

        Private Sub jfields_GameInitializedEvent()
            Me.f_resourceLoadingLevel = ResourceLoadingLevelFactory.getInstance().f_LEVEL
        End Sub
    

        Public Sub New(ByVal anyType As Object)
            MyBase.New(anyType)
            Me.jfields_GameInitializedEvent()
        
        End Sub
    

        Public Overridable Overloads Sub setLevel(ByVal level As Integer)
        Me.f_level = level
        Me.f_resourceLoadingLevel = ResourceLoadingLevelFactory.getInstance().f_LEVEL
        End Sub
    

        Public Overridable Overloads Function getLevel() As Integer
        Return Me.f_level
        End Function
    

        Public Overridable Overloads Sub setResourceLoadingLevel(ByVal resourceLoadingLevel_ As ResourceLoadingLevel)
        Me.f_resourceLoadingLevel = resourceLoadingLevel_
        Me.f_level = Me.f_resourceLoadingLevel.getLevel()
        End Sub
    

        Public Overridable Overloads Function getResourceLoadingLevel() As ResourceLoadingLevel
        Return Me.f_resourceLoadingLevel
        End Function
    End Class

End Namespace

