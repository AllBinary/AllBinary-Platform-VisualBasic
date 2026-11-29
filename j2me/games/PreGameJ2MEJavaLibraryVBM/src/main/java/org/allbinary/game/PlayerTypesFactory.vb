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

    Public Class PlayerTypesFactory
        Public f_PLAYER_TYPE_ONE As PlayerType
        Public f_PLAYER_TYPE_TWO As PlayerType
        Public f_PLAYER_TYPE_THREE As PlayerType
        Public Shared f_SINGLETON As PlayerTypesFactory

        Shared Sub New()
            PlayerTypesFactory.f_SINGLETON = New PlayerTypesFactory()
        End Sub

        Public Sub New()
            Me.jfields_PlayerTypesFactory()
        End Sub

        Private Sub jfields_PlayerTypesFactory()
            Me.f_PLAYER_TYPE_ONE = New PlayerType("Player Type One", 0)
            Me.f_PLAYER_TYPE_TWO = New PlayerType("Player Type Two", 1)
            Me.f_PLAYER_TYPE_THREE = New PlayerType("Player Type Three", 2)
        End Sub
    

        Public Shared Overloads Function getInstance() As PlayerTypesFactory
        Return PlayerTypesFactory.f_SINGLETON
        End Function
    End Class

End Namespace

