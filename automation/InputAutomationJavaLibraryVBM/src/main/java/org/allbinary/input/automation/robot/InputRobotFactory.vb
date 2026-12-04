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

    Public Class InputRobotFactory
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_hashtable As ABHashtable
        Public f_helpSetListenerInterface As HelpSetListener
        Public Shared f_inputRobotFactory As InputRobotFactory

        Shared Sub New()
            InputRobotFactory.f_inputRobotFactory = New InputRobotFactory()
        End Sub

        Private Sub jfields_InputRobotFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_hashtable = StdUtil.getInstance().createHashtable()
        End Sub
    

        Public Shared Overloads Function getInstance() As InputRobotFactory
        Return InputRobotFactory.f_inputRobotFactory
        End Function
    

        Public Sub New()
            Me.jfields_InputRobotFactory()
        Try
            Dim graphenv As GraphicsEnvironment = GraphicsEnvironment.getLocalGraphicsEnvironment()
            Dim screens As GraphicsDevice() = graphenv.getScreenDevices()
            Dim inputRobotInterface_ As InputRobotInterface = Nothing
            If True Then
            Dim i As Integer = 0
            Do While i < screens.Length
                inputRobotInterface_ = CType(New InputRobot(screens(i)), InputRobotInterface)
                Me.f_logUtil.putF("Adding Robot: " & JR.str(inputRobotInterface_.getName()), Me, "getRobots")
                Me.[get]().put(inputRobotInterface_.getName(), inputRobotInterface_)
            jcontinue1:
                i += 1
            Loop
            End If
            jbreak1:
            Me.f_logUtil.putF("Number Of Robots: " & JR.str(Me.f_hashtable.size()), Me, "getRobots")
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e_ As JException = jt1
            Me.f_logUtil.putF(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub addListener(ByVal helpSetListenerInterface As HelpSetListener)
        Me.f_helpSetListenerInterface = helpSetListenerInterface
        End Sub
    

        Public Overridable Overloads Sub add(ByVal inputRobotInterface_ As InputRobotInterface)
        Me.f_logUtil.putF("Adding InputRobotInterface: " & JR.str(inputRobotInterface_.getName()), Me, "add")
        Me.[get]().put(inputRobotInterface_.getName(), inputRobotInterface_)
        Dim helpSet As HelpSet = inputRobotInterface_.getHelpSet()
        If Me.f_helpSetListenerInterface IsNot Nothing Then
            If helpSet IsNot Nothing Then
                If Not (JavaHelpSetNotifier.isNotified(helpSet)) Then
                    Dim helpSetEvent As HelpSetEvent = New HelpSetEvent(Me, helpSet, HelpSetEvent.f_HELPSET_ADDED)
                    Me.f_helpSetListenerInterface.helpSetAdded(helpSetEvent)
                End If
            Else
                Me.f_logUtil.putF("Null HelpSet For: " & JR.str(inputRobotInterface_.getName()), Me, "add")
            End If
        Else
            Me.f_logUtil.putF("No HelpSet Listener", Me, "add")
        End If
        End Sub
    

        Public Overridable Overloads Sub loadLibraries()
        Dim [set] As [Set] = Me.[get]().keySet()
        Me.f_logUtil.putF("Loading Libraries", Me, "loadLibraries")
        Dim nameArray As Object() = [set].toArray()
        Dim size As Integer = nameArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim inputRobotInterface_ As InputRobotInterface = InputRobotFactory.getInstance().[get](CType(nameArray(index), String))
            InputRobotFactory.loadLibrary(inputRobotInterface_)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Shared Overloads Sub loadLibraries(ByVal collection_ As Collection)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        logUtil_.putF("Loading Libraries", "InputRobotFactory", "loadLibraries")
        Dim iterator_ As Iterator = collection_.iterator()
        Do While iterator_.hasNext()
            InputRobotFactory.loadLibrary(CType(iterator_.[next](), InputRobotInterface))
        jcontinue3:
        Loop
        jbreak3:
        End Sub
    

        Public Shared Overloads Sub loadLibrary(ByVal inputRobotInterface_ As InputRobotInterface)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        If InterfaceUtil.isImplemented("SecuredNativeLibraryInterface", inputRobotInterface_) Then
            logUtil_.putF("Loading Library: " & JR.str(inputRobotInterface_.getName()), "InputRobotFactory", "loadLibraries")
            Dim securedNativeLibraryInterface_ As SecuredNativeLibraryInterface = CType(inputRobotInterface_, SecuredNativeLibraryInterface)
            securedNativeLibraryInterface_.load()
        End If
        End Sub
    

        Public Overridable Overloads Sub unloadLibraries()
        Me.f_logUtil.putF("Unloading Libraries", Me, "unloadLibraries")
        Dim [set] As [Set] = Me.[get]().keySet()
        Dim inputRobotInterface_ As InputRobotInterface = Nothing
        Dim inputRobotArray As Object() = [set].toArray()
        Dim size As Integer = inputRobotArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            inputRobotInterface_ = Me.[get](CType(inputRobotArray(index), String))
            If InterfaceUtil.isImplemented("SecuredNativeLibraryInterface", inputRobotInterface_) Then
                Me.f_logUtil.putF("Unloading Library: " & JR.str(inputRobotInterface_.getName()), Me, "unloadLibraries")
                Dim securedNativeLibraryInterface_ As SecuredNativeLibraryInterface = CType(inputRobotInterface_, SecuredNativeLibraryInterface)
                securedNativeLibraryInterface_.unload()
            End If
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        End Sub
    

        Public Overridable Overloads Function [get]() As ABHashtable
        Return Me.f_hashtable
        End Function
    

        Public Overridable Overloads Function [get](ByVal name As String) As InputRobotInterface
        Me.f_logUtil.putF("Getting Robot: " & JR.str(name), Me, "getRobots")
        Return CType(Me.f_hashtable.[get](name), InputRobotInterface)
        End Function
    End Class

End Namespace

