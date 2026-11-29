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

    Public Class MediaPlayerUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As MediaPlayerUtil

        Shared Sub New()
            MediaPlayerUtil.f_instance = New MediaPlayerUtil()
        End Sub

        Public Sub New()
            Me.jfields_MediaPlayerUtil()
        End Sub

        Private Sub jfields_MediaPlayerUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As MediaPlayerUtil
        Return MediaPlayerUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub waitForMediaPlayer(ByVal mediaPlayer As MediaPlayer)
        Dim MESSAGE As String = "Not Stopped Waiting"
        Dim METHOD_NAME As String = "wait"
        Dim index As Integer = 0
        Do While mediaPlayer.isPlaying() AndAlso (index < 50)
            Me.f_logUtil.putF(MESSAGE, Me, METHOD_NAME)
            Thread.sleep(100)
            index += 1
        jcontinue1:
        Loop
        jbreak1:
        End Sub
    End Class

End Namespace

