' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class RuntimeEnvironmentVariables
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings

        Private Sub jfields_RuntimeEnvironmentVariables()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_RuntimeEnvironmentVariables()
        End Sub
    

        Public Overridable Overloads Function getTest1() As String
        Return JSystem.getProperty("java.java.home")
        End Function
    

        Public Overridable Overloads Function getVariable(ByVal var As String) As String
        Dim environmentVariables As Properties = Me.[get]()
        Return environmentVariables.getProperty(var)
        End Function
    

        Public Overridable Overloads Function [get]() As Properties
        Try
            Dim process As Process = Nothing
            Dim environmentVariables As Properties = New Properties()
            Dim operatingSystemInterface_ As GenericOperatingSystem = OperatingSystemFactory.getInstance().getOperatingSystemInstance()
            Dim osName As String = operatingSystemInterface_.getName()
            Dim linuxCommand As String = "env"
            Dim windowsCommand As String = "cmd.exe /c set"
            Dim solarisCommand As String = linuxCommand
            Dim operatingSystems_ As OperatingSystems = OperatingSystems.getInstance()
            If JString.compareTo(osName, operatingSystems_.f_LINUX) = 0 Then
                process = Runtime.getRuntime().exec(linuxCommand)
            ElseIf JString.indexOf(osName, operatingSystems_.f_WINDOWS) >= 0 Then
                process = Runtime.getRuntime().exec(windowsCommand)
            ElseIf JString.compareTo(osName, operatingSystems_.f_SOLARIS) = 0 Then
                process = Runtime.getRuntime().exec(solarisCommand)
            Else
                Throw JR.toThrow(New JException())
            End If
            Dim processInputStreamReader As InputStreamReader = New InputStreamReader(process.getInputStream())
            Dim bufferedReader As BufferedReader = New BufferedReader(processInputStreamReader)
            Dim keyValuePair As String = Nothing
            Do While (JR.assign(keyValuePair, bufferedReader.readLine())) IsNot Nothing
                Dim index As Integer = JString.indexOf(keyValuePair, "="c)
                Dim key As String = JString.substring(keyValuePair, 0, index)
                Dim value As String = JString.substring(keyValuePair, index + 1)
                environmentVariables.put(key, value)
            jcontinue1:
            Loop
            jbreak1:
            Return environmentVariables
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_OSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "get()", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getTempDir() As String
        Try
            Return JSystem.getProperty("java.io.tmpdir")
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_OSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getTempDir()", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getLibraryPath() As String
        Try
            Return JSystem.getProperty("java.library.path")
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_OSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getLibraryPath()", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getClassPath() As String
        Try
            Return JSystem.getProperty("java.class.path")
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_OSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getClassPath()", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub updateLibraryPath(ByVal libPath As String)
        Try
            Dim existingPath As String = Me.getLibraryPath()
            JSystem.setProperty("java.library.path", JR.str(libPath) & ":" & JR.str(existingPath))
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_OSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "updateLibraryPath()", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getUserHome() As String
        Try
            Return JSystem.getProperty("user.home")
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_OSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getUserHome()", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getUserDir() As String
        Try
            Return JSystem.getProperty("user.dir")
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_OSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getUserDir()", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub [set]()
        Try
        Catch jex8 As System.Exception
            Dim jt8 As Object = JR.throwable(jex8)
            If TypeOf jt8 Is JException Then
                Dim e As JException = jt8
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_OSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "get()", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub setVariable(ByVal var As String, ByVal val As String)
        Try
            Dim process As Process = Nothing
            Dim operatingSystemInterface_ As GenericOperatingSystem = OperatingSystemFactory.getInstance().getOperatingSystemInstance()
            Dim operatingSystems_ As OperatingSystems = OperatingSystems.getInstance()
            Dim osName As String = operatingSystemInterface_.getName()
            Dim windowsCommand As String = "cmd.exe /c set" & JR.str(var) & "=" & JR.str(val)
            If JString.compareTo(osName, operatingSystems_.f_LINUX) = 0 Then
                Throw JR.toThrow(New JException())
            ElseIf JString.indexOf(osName, operatingSystems_.f_WINDOWS) >= 0 Then
                process = Runtime.getRuntime().exec(windowsCommand)
            ElseIf JString.compareTo(osName, operatingSystems_.f_SOLARIS) = 0 Then
                Throw JR.toThrow(New JException())
            Else
                Throw JR.toThrow(New JException())
            End If
        Catch jex9 As System.Exception
            Dim jt9 As Object = JR.throwable(jex9)
            If TypeOf jt9 Is JException Then
                Dim e As JException = jt9
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_OSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "setVariable()", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

