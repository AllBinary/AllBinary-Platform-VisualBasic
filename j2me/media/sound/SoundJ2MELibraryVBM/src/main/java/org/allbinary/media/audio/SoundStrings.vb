' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class SoundStrings
        Public f_STOP_ALL As String
        Public f_CLOSE_ALL As String
        Public f_SOUND As String
        Public f_INIT_SOUND As String
        Public f_STOPPING_SOUND As String
        Public f_CLOSING_SOUND As String
        Public Shared f_instance As SoundStrings

        Shared Sub New()
            SoundStrings.f_instance = New SoundStrings()
        End Sub

        Public Sub New()
            Me.jfields_SoundStrings()
        End Sub

        Private Sub jfields_SoundStrings()
            Me.f_STOP_ALL = "stopAll"
            Me.f_CLOSE_ALL = "closeAll"
            Me.f_SOUND = " Sound: "
            Me.f_INIT_SOUND = "Initializing Sound: "
            Me.f_STOPPING_SOUND = "Stopping Sound: "
            Me.f_CLOSING_SOUND = "Closing Sound: "
        End Sub
    

        Public Shared Overloads Function getInstance() As SoundStrings
        Return SoundStrings.f_instance
        End Function
    End Class

End Namespace

