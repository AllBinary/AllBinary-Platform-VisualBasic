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

    Public Class MusicStrings
        Public f_SONG_EXTRA As String
        Public f_LEFT_VOLUME As String
        Public f_RIGHT_VOLUME As String
        Public Shared f_instance As MusicStrings

        Shared Sub New()
            MusicStrings.f_instance = New MusicStrings()
        End Sub

        Public Sub New()
            Me.jfields_MusicStrings()
        End Sub

        Private Sub jfields_MusicStrings()
            Me.f_SONG_EXTRA = "SONG"
            Me.f_LEFT_VOLUME = "LEFT_VOLUME"
            Me.f_RIGHT_VOLUME = "RIGHT_VOLUME"
        End Sub
    

        Public Shared Overloads Function getInstance() As MusicStrings
        Return MusicStrings.f_instance
        End Function
    End Class

End Namespace

