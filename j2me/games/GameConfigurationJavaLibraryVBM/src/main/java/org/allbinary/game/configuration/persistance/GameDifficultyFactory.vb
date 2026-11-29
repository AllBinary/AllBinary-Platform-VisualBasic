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

    Public Class GameDifficultyFactory
        Public f_level As Integer
        Public Shared f_instance As GameDifficultyFactory

        Shared Sub New()
            GameDifficultyFactory.f_instance = New GameDifficultyFactory()
        End Sub

        Public Sub New()
            Me.jfields_GameDifficultyFactory()
        End Sub

        Private Sub jfields_GameDifficultyFactory()
            Me.f_level = 0
        End Sub
    

        Public Shared Overloads Function getInstance() As GameDifficultyFactory
        Return GameDifficultyFactory.f_instance
        End Function
    

        Public Overridable Overloads Sub setLevel(ByVal level As Integer)
        Me.f_level = level
        End Sub
    

        Public Overridable Overloads Function getLevel() As Integer
        Return Me.f_level
        End Function
    End Class

End Namespace

