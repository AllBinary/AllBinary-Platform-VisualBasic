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

    Public Class AllBinaryMediaManager
        Public Const f_THIS As String = "AllBinaryMediaManagerAndroid"
        Public Shared f_mostUsedTotal As Integer

        Shared Sub New()
            AllBinaryMediaManager.f_mostUsedTotal = 0
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function isMuted() As Boolean
        Return False
        End Function
    

        Public Shared Overloads Sub setMuted(ByVal aMuted As Boolean)
        End Sub
    

        Public Shared Overloads Function update() As Boolean
        Return True
        End Function
    

        Public Shared Overloads Sub init(ByVal soundsFactoryInterface_ As SoundsFactoryInterface)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim commonString As CommonStrings = CommonStrings.getInstance()
        logUtil_.putF(commonString.f_START, AllBinaryMediaManager.f_THIS, commonString.f_INIT)
        AllBinaryMediaManager.shutdown(soundsFactoryInterface_)
        ProgressCanvasFactory.getInstance().addNormalPortion(50, "Media Manager")
        TsUtil.getInstance().gc()
        Call New Sounds(soundsFactoryInterface_).init()
        logUtil_.putF(commonString.f_END, AllBinaryMediaManager.f_THIS, commonString.f_INIT)
        End Sub
    

        Public Shared Overloads Sub shutdown(ByVal soundsFactoryInterface_ As SoundsFactoryInterface)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim commonString As CommonStrings = CommonStrings.getInstance()
        logUtil_.putF(commonString.f_START, AllBinaryMediaManager.f_THIS, "shutdown")
        If soundsFactoryInterface_.isInitialized() Then
            Call New Sounds(soundsFactoryInterface_).stopAll()
            Dim soundInterfaceArray As Sound() = soundsFactoryInterface_.getSoundInterfaceArray()
            Dim player_ As Player = Nothing
            Dim player2 As Player = Nothing
            Dim androidMediaPlayerWrapper_ As AndroidMediaPlayerWrapper = Nothing
            If True Then
            Dim i As Integer = 0
            Do While i < soundInterfaceArray.Length
                If soundInterfaceArray(i) IsNot Nothing Then
                    player_ = soundInterfaceArray(i).getPlayerP()
                    If player_ IsNot Nothing Then
                        player2 = (CType(player_, PlayerComposite)).getPlayerP()
                        If TypeOf player2 Is AndroidMediaPlayerWrapper Then
                            androidMediaPlayerWrapper_ = CType(player2, AndroidMediaPlayerWrapper)
                            MediaPlayerUtil.getInstance().waitForMediaPlayer(androidMediaPlayerWrapper_.getMediaPlayer())
                        Else
                            Throw JR.toThrow(New JException("Unknown Property Player: " & JR.str(JR.getClass(player_))))
                        End If
                    End If
                End If
            jcontinue1:
                i += 1
            Loop
            End If
            jbreak1:
            Call New Sounds(soundsFactoryInterface_).closeAll()
            TsUtil.getInstance().gc()
            soundsFactoryInterface_.setInitialized(False)
            AllBinaryMediaManager.f_mostUsedTotal = 0
        End If
        logUtil_.putF(commonString.f_START, AllBinaryMediaManager.f_THIS, "shutdown")
        End Sub
    

        Public Shared Overloads Function createPlayer(ByVal resource As String) As Player
        AllBinaryMediaManager.f_mostUsedTotal += 1
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        If Features.getInstance().isFeature(GameFeatureFactory.getInstance().f_SOUND) Then
            Try
                Return New AndroidMediaPlayerWrapper(resource)
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                logUtil_.put("Could not create AndroidMediaPlayerWrapper using NoPlayer at " & JR.str(CommonLabels.getInstance().f_TOTAL_LABEL) & JR.str(AllBinaryMediaManager.f_mostUsedTotal), AllBinaryMediaManager.f_THIS, "createPlayer", e)
                Return NoPlayer.f_NO_PLAYER
                Else
                    Throw
                End If
            End Try
        Else
            Return NoPlayer.f_NO_PLAYER
        End If
        End Function
    

        Public Shared Overloads Function createPlayerFromInputStream(ByVal stream As InputStream, ByVal type As String) As Player
        Throw JR.toThrow(New MediaException("No Input Stream Player"))
        End Function
    

        Public Shared Overloads Sub playTone(ByVal frequency As Integer, ByVal time As Integer, ByVal volume As Integer)
        Throw JR.toThrow(New MediaException("No Tone Player"))
        End Sub
    

        Public Shared Overloads Function isInitialized() As Boolean
        Return True
        End Function
    End Class

End Namespace

