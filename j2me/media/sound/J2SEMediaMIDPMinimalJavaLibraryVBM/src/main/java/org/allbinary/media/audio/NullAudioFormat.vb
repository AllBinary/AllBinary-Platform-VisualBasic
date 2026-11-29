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

    Public Class NullAudioFormat
        Public Shared f_NULL_AUDIO_FORMAT As AudioFormat

        Shared Sub New()
            NullAudioFormat.f_NULL_AUDIO_FORMAT = New AudioFormat(AudioFormat.f_Encoding.f_PCM_UNSIGNED, 0.0F, 0, 0, 0, 0.0F, False)
        End Sub

        Public Sub New()
        End Sub
    End Class

End Namespace

