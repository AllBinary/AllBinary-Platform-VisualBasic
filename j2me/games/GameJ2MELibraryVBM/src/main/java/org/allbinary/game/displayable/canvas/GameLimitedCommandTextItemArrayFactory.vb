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

    Public Class GameLimitedCommandTextItemArrayFactory
        Public f_commandTextItemArrayFactory As CommandTextItemArrayFactory
        Public Shared f_instance As GameLimitedCommandTextItemArrayFactory

        Shared Sub New()
            GameLimitedCommandTextItemArrayFactory.f_instance = New GameLimitedCommandTextItemArrayFactory()
        End Sub

        Public Sub New()
            Me.jfields_GameLimitedCommandTextItemArrayFactory()
        End Sub

        Private Sub jfields_GameLimitedCommandTextItemArrayFactory()
            Me.f_commandTextItemArrayFactory = New CommandTextItemArrayFactory(New LimitCommandsVisitor())
        End Sub
    

        Public Shared Overloads Function getInstance() As GameLimitedCommandTextItemArrayFactory
        Return GameLimitedCommandTextItemArrayFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getCommandTextItemArrayFactory() As CommandTextItemArrayFactory
        Return Me.f_commandTextItemArrayFactory
        End Function
    End Class

End Namespace

