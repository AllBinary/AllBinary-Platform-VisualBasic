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

    Public Class Sound
        Implements SoundInterface, Runnable
        Public f_resource As String
        Public f_player As Player

        Private Sub jfields_Sound()
            Me.f_player = NoPlayer.f_NO_PLAYER
        End Sub
    

        Public Sub New(ByVal resource As String)
            Me.jfields_Sound()
        Me.f_resource = resource
        End Sub
    

        Public Overridable Overloads Function getResource() As String
        Return Me.f_resource
        End Function
    

        Public Overridable Overloads Function getPlayerP() As Player
        Return Me.f_player
        End Function
    

        Public Overridable Overloads Sub setPlayerP(ByVal player_ As Player)
        Me.f_player = player_
        End Sub
    

        Public Overridable Overloads Sub init()
        End Sub
    

        Public Overridable Overloads Function getDuration() As Integer
        Return -1
        End Function
    

        Public Overridable Overloads Sub run()
        Try
            Me.f_player.start()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN)
            Else
                Throw
            End If
        End Try
        End Sub

        Private Function jimpl_SoundInterface_getResource_1() As String Implements SoundInterface.getResource
            Return Me.getResource()
        End Function

        Private Function jimpl_SoundInterface_getPlayerP_2() As Player Implements SoundInterface.getPlayerP
            Return Me.getPlayerP()
        End Function

        Private Sub jimpl_SoundInterface_init_3() Implements SoundInterface.init
            Me.init()
        End Sub

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

End Namespace

