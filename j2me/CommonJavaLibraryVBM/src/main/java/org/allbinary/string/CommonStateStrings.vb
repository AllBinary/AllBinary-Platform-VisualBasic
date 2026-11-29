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

    Public Class CommonStateStrings
        Public f_CONTEXT As String
        Public f_FINISH As String
        Public f_CREATE As String
        Public f_START As String
        Public f_RESTART As String
        Public f_RESUME As String
        Public f_PAUSE As String
        Public f_STOP As String
        Public f_DESTROY As String
        Public f_BIND As String
        Public f_ON_SAVE_INSTANCE_STATE As String
        Public f_ON_START_COMMAND As String
        Public Shared f_instance As CommonStateStrings

        Shared Sub New()
            CommonStateStrings.f_instance = New CommonStateStrings()
        End Sub

        Public Sub New()
            Me.jfields_CommonStateStrings()
        End Sub

        Private Sub jfields_CommonStateStrings()
            Me.f_CONTEXT = "Context: "
            Me.f_FINISH = "finish"
            Me.f_CREATE = "onCreate"
            Me.f_START = "onStart"
            Me.f_RESTART = "onRestart"
            Me.f_RESUME = "onResume"
            Me.f_PAUSE = "onPause"
            Me.f_STOP = "onStop"
            Me.f_DESTROY = "onDestroy"
            Me.f_BIND = "onBind"
            Me.f_ON_SAVE_INSTANCE_STATE = "onSaveInstanceState"
            Me.f_ON_START_COMMAND = "onStartCommand"
        End Sub
    

        Public Shared Overloads Function getInstance() As CommonStateStrings
        Return CommonStateStrings.f_instance
        End Function
    End Class

End Namespace

