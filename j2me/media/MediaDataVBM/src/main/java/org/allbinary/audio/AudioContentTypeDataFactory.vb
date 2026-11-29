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

    Public Class AudioContentTypeDataFactory
        Public f_MIME_AUDIO_TONE As AudioContentTypeData
        Public f_MIME_AUDIO_AMR As AudioContentTypeData
        Public f_MIME_AUDIO_AMR_WB As AudioContentTypeData
        Public f_MIME_AUDIO_WAV As AudioContentTypeData
        Public f_MIME_AUDIO_MIDI As AudioContentTypeData
        Public f_MIME_AUDIO_SP_MIDI As AudioContentTypeData
        Public Shared f_instance As AudioContentTypeDataFactory

        Shared Sub New()
            AudioContentTypeDataFactory.f_instance = New AudioContentTypeDataFactory()
        End Sub

        Private Sub jfields_AudioContentTypeDataFactory()
            Me.f_MIME_AUDIO_TONE = New AudioContentTypeData("audio/x-tone-seq")
            Me.f_MIME_AUDIO_AMR = New AudioContentTypeData("audio/amr")
            Me.f_MIME_AUDIO_AMR_WB = New AudioContentTypeData("audio/amr-wb")
            Me.f_MIME_AUDIO_WAV = New AudioContentTypeData("audio/x-wav")
            Me.f_MIME_AUDIO_MIDI = New AudioContentTypeData("audio/midi")
            Me.f_MIME_AUDIO_SP_MIDI = New AudioContentTypeData("audio/sp-midi")
        End Sub
    

        Public Shared Overloads Function getInstance() As AudioContentTypeDataFactory
        Return AudioContentTypeDataFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AudioContentTypeDataFactory()
        End Sub
    End Class

End Namespace

