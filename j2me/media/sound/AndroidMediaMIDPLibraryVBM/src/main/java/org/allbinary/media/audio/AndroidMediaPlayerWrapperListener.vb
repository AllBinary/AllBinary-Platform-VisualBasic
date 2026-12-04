' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class AndroidMediaPlayerWrapperListener
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_androidMediaPlayerWrapper As AndroidMediaPlayerWrapper
        Public f_mOnBufferingUpdateListener As OnBufferingUpdateListener
        Public f_mOnPreparedListener As OnPreparedListener
        Public f_mOnErrorListener As OnErrorListener
        Public f_mOnCompletionListener As OnCompletionListener

        Private Sub jfields_AndroidMediaPlayerWrapperListener()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_androidMediaPlayerWrapper = AndroidMediaPlayerWrapper.f_NULL_ANDROID_MEDIA_PLAYER_WRAPPER
            Me.f_mOnBufferingUpdateListener = New AndroidMediaPlayerOnBufferingUpdateListener(Me)
            Me.f_mOnPreparedListener = New AndroidMediaPlayerOnPreparedListener(Me)
            Me.f_mOnErrorListener = New AndroidMediaPlayerOnErrorListener(Me)
            Me.f_mOnCompletionListener = New AndroidMediaPlayerOnCompletionListener(Me)
        End Sub
    

        Public Sub New(ByVal androidMediaPlayerWrapper_ As AndroidMediaPlayerWrapper)
            Me.jfields_AndroidMediaPlayerWrapperListener()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Me.f_androidMediaPlayerWrapper = androidMediaPlayerWrapper_
            Dim mediaPlayer As MediaPlayer = androidMediaPlayerWrapper_.getMediaPlayer()
            mediaPlayer.setOnCompletionListener(Me.f_mOnCompletionListener)
            mediaPlayer.setOnBufferingUpdateListener(Me.f_mOnBufferingUpdateListener)
            mediaPlayer.setOnPreparedListener(Me.f_mOnPreparedListener)
            mediaPlayer.setOnErrorListener(Me.f_mOnErrorListener)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

    Public Class MediaPlayerOnBufferingUpdateListener
        Implements OnBufferingUpdateListener

        Public Sub New()
        End Sub
        

        Public Overridable Overloads Sub onBufferingUpdate(ByVal mediaPlayer As MediaPlayer, ByVal i As Integer)
        End Sub
    End Class

    Public Class MediaPlayerOnPreparedListener
        Implements OnPreparedListener

        Public Sub New()
        End Sub
        

        Public Overridable Overloads Sub onPrepared(ByVal mp As MediaPlayer)
        End Sub
    End Class

    Public Class MediaPlayerOnErrorListener
        Implements OnErrorListener

        Public Sub New()
        End Sub
        

        Public Overridable Overloads Function onError(ByVal mp As MediaPlayer, ByVal what As Integer, ByVal extra As Integer) As Boolean
            Return False
        End Function
    End Class

    Public Class MediaPlayerOnCompletionListener
        Implements OnCompletionListener

        Public Sub New()
        End Sub
        

        Public Overridable Overloads Sub onCompletion(ByVal mp As MediaPlayer)
        End Sub
    End Class

    Public Class AndroidMediaPlayerOnBufferingUpdateListener
        Inherits MediaPlayerOnBufferingUpdateListener
        Public f_ON_BUFFERING_UPDATE As String
        Public f_androidMediaPlayerWrapperListener As AndroidMediaPlayerWrapperListener

        Private Sub jfields_AndroidMediaPlayerOnBufferingUpdateListener()
            Me.f_ON_BUFFERING_UPDATE = "onBufferingUpdate()"
        End Sub
        

        Public Sub New(ByVal androidMediaPlayerWrapperListener_ As AndroidMediaPlayerWrapperListener)
            Me.jfields_AndroidMediaPlayerOnBufferingUpdateListener()
            Me.f_androidMediaPlayerWrapperListener = androidMediaPlayerWrapperListener_
        End Sub
        

        Public Overridable Overloads Sub onBufferingUpdate(ByVal mediaPlayer As MediaPlayer, ByVal i As Integer)
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            logUtil_.putF(JR.toString(New StringMaker().append("Update buffer: ").appendint(i).append("%")), Me, Me.f_ON_BUFFERING_UPDATE)
            Me.f_androidMediaPlayerWrapperListener.f_androidMediaPlayerWrapper.update(PlayerListener.JStatic.f_DEVICE_UNAVAILABLE)
        End Sub
    End Class

    Public Class AndroidMediaPlayerOnPreparedListener
        Inherits MediaPlayerOnPreparedListener
        Public f_ON_PREPARE As String
        Public f_androidMediaPlayerWrapperListener As AndroidMediaPlayerWrapperListener

        Private Sub jfields_AndroidMediaPlayerOnPreparedListener()
            Me.f_ON_PREPARE = "onPrepare()"
        End Sub
        

        Public Sub New(ByVal androidMediaPlayerWrapperListener_ As AndroidMediaPlayerWrapperListener)
            Me.jfields_AndroidMediaPlayerOnPreparedListener()
            Me.f_androidMediaPlayerWrapperListener = androidMediaPlayerWrapperListener_
        End Sub
        

        Public Overridable Overloads Sub onPrepared(ByVal mp As MediaPlayer)
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            logUtil_.putF(commonStrings_.f_START, Me, Me.f_ON_PREPARE)
            Me.f_androidMediaPlayerWrapperListener.f_androidMediaPlayerWrapper.update(PlayerListener.JStatic.f_DEVICE_AVAILABLE)
        End Sub
    End Class

    Public Class AndroidMediaPlayerOnErrorListener
        Inherits MediaPlayerOnErrorListener
        Public f_ON_ERROR As String
        Public f_androidMediaPlayerWrapperListener As AndroidMediaPlayerWrapperListener

        Private Sub jfields_AndroidMediaPlayerOnErrorListener()
            Me.f_ON_ERROR = "onError()"
        End Sub
        

        Public Sub New(ByVal androidMediaPlayerWrapperListener_ As AndroidMediaPlayerWrapperListener)
            Me.jfields_AndroidMediaPlayerOnErrorListener()
            Me.f_androidMediaPlayerWrapperListener = androidMediaPlayerWrapperListener_
        End Sub
        

        Public Overridable Overloads Function onError(ByVal mp As MediaPlayer, ByVal what As Integer, ByVal extra As Integer) As Boolean
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            logUtil_.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_START_LABEL).append("What: ").appendint(what).append(" Extra: ").appendint(extra)), Me, Me.f_ON_ERROR)
            Me.f_androidMediaPlayerWrapperListener.f_androidMediaPlayerWrapper.update(PlayerListener.JStatic.f_ERROR)
            Return True
        End Function
    End Class

    Public Class AndroidMediaPlayerOnCompletionListener
        Inherits MediaPlayerOnCompletionListener
        Public f_ON_COMPLETE As String
        Public f_androidMediaPlayerWrapperListener As AndroidMediaPlayerWrapperListener

        Private Sub jfields_AndroidMediaPlayerOnCompletionListener()
            Me.f_ON_COMPLETE = "onComplete()"
        End Sub
        

        Public Sub New(ByVal androidMediaPlayerWrapperListener_ As AndroidMediaPlayerWrapperListener)
            Me.jfields_AndroidMediaPlayerOnCompletionListener()
            Me.f_androidMediaPlayerWrapperListener = androidMediaPlayerWrapperListener_
        End Sub
        

        Public Overridable Overloads Sub onCompletion(ByVal mp As MediaPlayer)
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            logUtil_.putF(commonStrings_.f_START, Me, Me.f_ON_COMPLETE)
            Me.f_androidMediaPlayerWrapperListener.f_androidMediaPlayerWrapper.update(PlayerListener.JStatic.f_END_OF_MEDIA)
        End Sub
    End Class

End Namespace

