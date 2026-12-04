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

    Public Class AbeClassLoader
        Inherits ClassLoader
        Public f_logUtil As LogUtil
        Public f_abCryptUtil As AbCryptUtil
        Public f_LOAD_CLASS As String
        Public f_ENCRYPTED_EXTENSION As String
        Public f_key As String
        Public Shared f_classes As Map
        Public Shared f_PATH As String

        Shared Sub New()
            AbeClassLoader.f_classes = StdUtil.getInstance().createHashMap()
        End Sub

        Private Sub jfields_AbeClassLoader()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_abCryptUtil = AbCryptUtil.getInstance()
            Me.f_LOAD_CLASS = "loadClass"
            Me.f_ENCRYPTED_EXTENSION = JR.str(AbPathData.getInstance().f_EXTENSION_SEP) & "abc"
        End Sub
    

        Public Sub New(ByVal parent As ClassLoader, ByVal key As String)
            MyBase.New(parent)
            Me.jfields_AbeClassLoader()
        
        Me.f_key = key
        AbeClassLoader.f_PATH = JR.str(URLGLOBALS.getWebappPath()) & "WEB-INF/classes/"
        End Sub
    

        Public Overridable Overloads Function findLoadedClass1(ByVal name As String) As String
        Return CType(AbeClassLoader.f_classes.[get](name), String)
        End Function
    

        Public Overridable Overloads Function loadClass(ByVal name As String) As String
        Return Me.loadClass(name, False)
        End Function
    

        Public Overridable Overloads Function loadClass(ByVal name As String, ByVal resolve As Boolean) As String
        Dim loadedWith As String = "findLoadedClass1"
        Dim logBuffer_ As LogBuffer = New LogBuffer()
        Try
            Dim [myClass] As String = Me.findLoadedClass1(name)
            If [myClass] Is Nothing Then
                Try
                    loadedWith = "super.loadClass"
                    Dim normalClass As String = MyBase.loadClass(name, resolve)
                    If normalClass IsNot Nothing Then
                        Return normalClass
                    End If
                Catch jex2 As System.Exception
                    Dim jt2 As Object = JR.throwable(jex2)
                    If TypeOf jt2 Is JClassNotFoundException Then
                        Dim e As JClassNotFoundException = jt2
                    logBuffer_.add(LogFactory.getInstance("Failed to Load Class: " & JR.str(name) & JR.str(("" & ChrW(10) & "with: ")) & JR.str(loadedWith), Me, Me.f_LOAD_CLASS, e))
                    ElseIf TypeOf jt2 Is JException Then
                        Dim e As JException = jt2
                    logBuffer_.add(LogFactory.getInstance("Failed to Load Class: " & JR.str(name) & JR.str(("" & ChrW(10) & "with: ")) & JR.str(loadedWith), Me, Me.f_LOAD_CLASS, e))
                    ElseIf TypeOf jt2 Is NoClassDefFoundError Then
                        Dim e As NoClassDefFoundError = jt2
                    logBuffer_.add(LogFactory.getInstanceF("NoClassDefFoundError Failed Loaded Class: " & JR.str(name) & JR.str(("" & ChrW(10) & "with: ")) & JR.str(loadedWith), Me, Me.f_LOAD_CLASS))
                    Else
                        Throw
                    End If
                End Try
                Dim classBytes As SByte() = Me.loadClassBytesFromFile(name)
                If classBytes Is Nothing Then
                    Throw JR.toThrow(New JClassNotFoundException("My Bytes not loaded for: " & JR.str(name) & JR.str(("" & ChrW(10) & "with: ")) & "loadClassBytes"))
                End If
                [myClass] = Me.defineClass(name, classBytes, 0, classBytes.Length)
                If [myClass] Is Nothing Then
                    Throw JR.toThrow(New JClassNotFoundException("My Class Not Defineable for: " & JR.str(name) & JR.str(("" & ChrW(10) & "with: ")) & "loadClassBytes"))
                End If
                AbeClassLoader.f_classes.put(name, [myClass])
            Else
                logBuffer_.add(LogFactory.getInstanceF("Already Loaded: " & JR.str(name) & JR.str(("" & ChrW(10) & "with: ")) & JR.str(loadedWith), Me, Me.f_LOAD_CLASS))
            End If
            Me.resolveClass([myClass])
            Return [myClass]
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LOADERERROR) Then
                logBuffer_.logAll()
                Me.f_logUtil.put("Failure loading: " & JR.str(name) & JR.str(("" & ChrW(10) & "with: ")) & JR.str(loadedWith), Me, Me.f_LOAD_CLASS, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function loadClassBytesFromFile(ByVal name As String) As SByte()
        Dim [in] As FileInputStream = Nothing
        Dim cname As String = StringUtil.getInstance().f_EMPTY_STRING
        Try
            cname = JR.str(AbeClassLoader.f_PATH) & JR.str(JString.replace(name, "."c, AbPathData.getInstance().f_SEPARATORCHAR)) & JR.str(Me.f_ENCRYPTED_EXTENSION)
            [in] = New FileInputStream(cname)
            Dim decrypted As SByte() = Me.f_abCryptUtil.decrypt([in], Me.f_key)
            Return decrypted
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JIOException Then
                Dim e As JIOException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LOADERERROR) Then
                Me.f_logUtil.put("(Before LogBuffer Output) Failure loading Encrypted: " & JR.str(name) & " File: " & JR.str(cname), "AbeClassLoader", "loadClassBytes", e)
            End If
            StreamUtil.getInstance().close([in])
            ElseIf TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim loadedWith As String = "loadClassBytes"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LOADERERROR) Then
                Me.f_logUtil.put("(Before LogBuffer Output) Failed to Loaded Class: " & JR.str(name) & " File: " & JR.str(cname) & JR.str(("" & ChrW(10) & "with: ")) & JR.str(loadedWith), Me, "loadClassBytes", e)
            End If
            ElseIf TypeOf jt3 Is NoClassDefFoundError Then
                Dim e As NoClassDefFoundError = jt3
            Dim loadedWith As String = "loadClassBytes"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LOADERERROR) Then
                Me.f_logUtil.putF("(Before LogBuffer Output) NoClassDefFoundError Failed Loaded Class: " & JR.str(name) & " File: " & JR.str(cname) & JR.str(("" & ChrW(10) & "with: ")) & JR.str(loadedWith), Me, "loadClassBytes")
            End If
            Else
                Throw
            End If
        End Try
        Return Nothing
        End Function
    

        Public Overridable Overloads Function oldLoadClass(ByVal name As String, ByVal resolve As Boolean) As String
        Dim loadedWith As String = "findLoadedClass1"
        Try
            Dim [myClass] As String = Me.findLoadedClass1(name)
            If [myClass] Is Nothing Then
                Try
                    loadedWith = "super.loadClass"
                    Dim normalClass As String = MyBase.loadClass(name, resolve)
                    If normalClass IsNot Nothing Then
                        Return normalClass
                    End If
                Catch jex5 As System.Exception
                    Dim jt5 As Object = JR.throwable(jex5)
                    If TypeOf jt5 Is JClassNotFoundException Then
                        Dim e As JClassNotFoundException = jt5
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LOADER) Then
                        Me.f_logUtil.putF("Failed Loaded Class: " & JR.str(name) & " with: " & JR.str(loadedWith), Me, Me.f_LOAD_CLASS)
                    End If
                    ElseIf TypeOf jt5 Is JException Then
                        Dim e As JException = jt5
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LOADER) Then
                        Me.f_logUtil.putF("Failed Loaded Class: " & JR.str(name) & " with: " & JR.str(loadedWith), Me, Me.f_LOAD_CLASS)
                    End If
                    ElseIf TypeOf jt5 Is NoClassDefFoundError Then
                        Dim e As NoClassDefFoundError = jt5
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LOADER) Then
                        Me.f_logUtil.putF("Failed Loaded Class: " & JR.str(name) & " with: " & JR.str(loadedWith), Me, Me.f_LOAD_CLASS)
                    End If
                    Else
                        Throw
                    End If
                End Try
                loadedWith = "loadClassBytes"
                Dim classBytes As SByte() = Me.loadClassBytesFromFile(name)
                If classBytes Is Nothing Then
                    Throw JR.toThrow(New JClassNotFoundException("Bytes not loaded for: " & JR.str(name)))
                End If
                [myClass] = Me.defineClass(name, classBytes, 0, classBytes.Length)
                If [myClass] Is Nothing Then
                    Throw JR.toThrow(New JClassNotFoundException("Class Not Defineable for: " & JR.str(name)))
                End If
                AbeClassLoader.f_classes.put(name, [myClass])
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LOADER) Then
                    Me.f_logUtil.putF("Already Loaded: " & JR.str(name) & " with: " & JR.str(loadedWith), Me, Me.f_LOAD_CLASS)
                End If
            End If
            Me.resolveClass([myClass])
            Return [myClass]
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LOADERERROR) Then
                Me.f_logUtil.put("Failure loading: " & JR.str(name), "AbeClassLoader", Me.f_LOAD_CLASS, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

