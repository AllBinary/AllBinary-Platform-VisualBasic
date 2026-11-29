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

    Public Class DemoGameMidletStateFactory
        Public f_NONE As DemoGameMidletState
        Public f_START_DEMO As DemoGameMidletState
        Public f_START_GAME As DemoGameMidletState
        Public f_START_INPUT_MAPPING As DemoGameMidletState
        Public Shared f_STATE As DemoGameMidletStateFactory

        Shared Sub New()
            DemoGameMidletStateFactory.f_STATE = New DemoGameMidletStateFactory()
        End Sub

        Private Sub jfields_DemoGameMidletStateFactory()
            Me.f_NONE = New DemoGameMidletState()
            Me.f_START_DEMO = New DemoGameMidletState()
            Me.f_START_GAME = New DemoGameMidletState()
            Me.f_START_INPUT_MAPPING = New DemoGameMidletState()
        End Sub
    

        Public Sub New()
            Me.jfields_DemoGameMidletStateFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As DemoGameMidletStateFactory
        Return DemoGameMidletStateFactory.f_STATE
        End Function
    End Class

End Namespace

