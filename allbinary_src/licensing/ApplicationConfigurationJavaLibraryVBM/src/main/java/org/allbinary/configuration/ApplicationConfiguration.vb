' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ApplicationConfiguration
        Public f_logUtil As LogUtil
        Public f_fullscreen As Boolean
        Public f_showTitleBar As Boolean
        Public f_progressBarView As Boolean
        Public f_FILE As String
        Public Shared f_instance As Object

        Shared Sub New()
            ApplicationConfiguration.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_ApplicationConfiguration()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_fullscreen = True
            Me.f_showTitleBar = False
            Me.f_progressBarView = False
            Me.f_FILE = "ReloadConfiguration.dat"
        End Sub
    

        Public Shared Overloads Function getInstance() As ApplicationConfiguration
        If JR.same(ApplicationConfiguration.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            ApplicationConfiguration.f_instance = New ApplicationConfiguration()
        End If
        Return CType(ApplicationConfiguration.f_instance, ApplicationConfiguration)
        End Function
    

        Public Sub New()
            Me.jfields_ApplicationConfiguration()
        Try
            If FileFactory.getInstance().isFile(Me.f_FILE) Then
                Me.read()
            Else
                Me.write()
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub read()
        Dim fileInputStreamFactory As FileStreamFactory = FileStreamFactory.getInstance()
        Dim fileInputStream As InputStream = fileInputStreamFactory.getFileInputStreamInstance(StringUtil.getInstance().f_EMPTY_STRING, Me.f_FILE)
        Dim dataInputStream_ As AbDataInputStream = New AbDataInputStream(fileInputStream)
        Dim fullScreen As Integer = dataInputStream_.readInt()
        If fullScreen = 0 Then
            Me.setFullscreen(False)
        ElseIf fullScreen = 1 Then
            Me.setFullscreen(True)
        Else
            Throw JR.toThrow(New JException("Invalid FullScreen ActivityConfiguration"))
        End If
        Dim progressBarView As Integer = dataInputStream_.readInt()
        If progressBarView = 0 Then
            Me.setProgressBarView(False)
        ElseIf progressBarView = 1 Then
            Me.setProgressBarView(True)
        Else
            Throw JR.toThrow(New JException("Invalid ProgressBarView ActivityConfiguration"))
        End If
        Dim showTitleBar As Integer = dataInputStream_.readInt()
        If showTitleBar = 0 Then
            Me.setShowTitleBar(False)
        ElseIf showTitleBar = 1 Then
            Me.setShowTitleBar(True)
        Else
            Throw JR.toThrow(New JException("Invalid ShowTitleBar ActivityConfiguration"))
        End If
        Me.f_logUtil.putF("Read Configuration: " & JR.str(JR.toString(Me)), Me, "read")
        End Sub
    

        Public Overridable Overloads Sub write()
        Dim closeable_ As Closeable = NullCloseable.f_NULL_CLOSEABLE
        Try
            Me.f_logUtil.putF("Write Configuration: " & JR.str(JR.toString(Me)), Me, "write")
            Dim fileInputStreamFactory As FileStreamFactory = FileStreamFactory.getInstance()
            Dim fileOutputStream As OutputStream = fileInputStreamFactory.getFileOutputStreamInstance(StringUtil.getInstance().f_EMPTY_STRING, Me.f_FILE)
            Dim dataOutputStream_ As AbDataOutputStream = New AbDataOutputStream(fileOutputStream)
            closeable_ = dataOutputStream_
            If Me.isFullscreen() Then
                dataOutputStream_.writeInt(1)
            Else
                dataOutputStream_.writeInt(0)
            End If
            If Me.isProgressBarView() Then
                dataOutputStream_.writeInt(1)
            Else
                dataOutputStream_.writeInt(0)
            End If
            If Me.isShowTitleBar() Then
                dataOutputStream_.writeInt(1)
            Else
                dataOutputStream_.writeInt(0)
            End If
            dataOutputStream_.flush()
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        Finally
            StreamUtil.getInstance().close(closeable_)
        End Try
        End Sub
    

        Public Overridable Overloads Sub update(ByVal gameFeature As Feature)
        If JR.same(gameFeature, MainFeatureFactory.getInstance().f_FULL_SCREEN) Then
            Dim features_ As Features = Features.getInstance()
            If features_.isFeature(gameFeature) Then
                If Not (Me.isFullscreen()) Then
                    Me.setFullscreen(True)
                    Me.write()
                End If
            Else
                If Me.isFullscreen() Then
                    Me.setFullscreen(False)
                    Me.write()
                End If
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub setFullscreen(ByVal fullscreen As Boolean)
        Me.f_fullscreen = fullscreen
        End Sub
    

        Public Overridable Overloads Function isFullscreen() As Boolean
        Return Me.f_fullscreen
        End Function
    

        Public Overridable Overloads Sub setShowTitleBar(ByVal showTitleBar As Boolean)
        Me.f_showTitleBar = showTitleBar
        End Sub
    

        Public Overridable Overloads Function isShowTitleBar() As Boolean
        Return Me.f_showTitleBar
        End Function
    

        Public Overridable Overloads Sub setProgressBarView(ByVal progressBarView As Boolean)
        Me.f_progressBarView = progressBarView
        End Sub
    

        Public Overridable Overloads Function isProgressBarView() As Boolean
        Return Me.f_progressBarView
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("isFullscreen: ")
        stringBuffer.appendboolean(Me.isFullscreen())
        stringBuffer.append(" isProgressBarView: ")
        stringBuffer.appendboolean(Me.isProgressBarView())
        stringBuffer.append(" isShowTitleBar: ")
        stringBuffer.appendboolean(Me.isShowTitleBar())
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

