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

    Public Class GameLevelDisplayChangeEventListenersFactory
        Public f_list As BasicArrayList
        Public Shared f_instance As GameLevelDisplayChangeEventListenersFactory

        Shared Sub New()
            GameLevelDisplayChangeEventListenersFactory.f_instance = New GameLevelDisplayChangeEventListenersFactory()
        End Sub

        Public Sub New()
            Me.jfields_GameLevelDisplayChangeEventListenersFactory()
        End Sub

        Private Sub jfields_GameLevelDisplayChangeEventListenersFactory()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As GameLevelDisplayChangeEventListenersFactory
        Return GameLevelDisplayChangeEventListenersFactory.f_instance
        End Function
    

        Public Overloads Sub add(ByVal displayChangeEventListener_ As DisplayChangeEventListener)
        Me.f_list.add(displayChangeEventListener_)
        DisplayChangeEventHandler.getInstance().addListenerInterface(displayChangeEventListener_)
        End Sub
    

        Public Overloads Sub clear()
        Dim displayChangeEventHandler_ As BasicEventHandler = DisplayChangeEventHandler.getInstance()
        Dim displayChangeEventListener_ As DisplayChangeEventListener = Nothing
        If True Then
        Dim index As Integer = Me.f_list.size()
        Do While (JR.preDec(index)) >= 0
            displayChangeEventListener_ = CType(Me.f_list.f_objectArray(index), DisplayChangeEventListener)
            displayChangeEventHandler_.removeListener(displayChangeEventListener_)
        jcontinue1:
        Loop
        End If
        jbreak1:
        Me.f_list.clear()
        End Sub
    End Class

End Namespace

