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

    Public Class InputAutomationNewBundleRunnable
        Implements RunnableInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_inputAutomationBundleActivator As InputAutomationBundleActivator
        Public f_running As Boolean
        Public f_fileBasicArrayList As BasicArrayList
        Public Const f_FILE As String = "file:"
        Public Const f_JAR_DIR_PROP As String = "org.knopflerfish.gosg.jars"
        Public Const f_INPUT_AUTMATION_MODULE_BUNDLE_JAR_PATH As String = "ia/auto"
        Public Const f_MODULES_START_LEVEL As Integer = 8

        Private Sub jfields_InputAutomationNewBundleRunnable()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal inputAutomationBundleActivator_ As InputAutomationBundleActivator)
            Me.jfields_InputAutomationNewBundleRunnable()
        Me.f_inputAutomationBundleActivator = inputAutomationBundleActivator_
        Me.f_fileBasicArrayList = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub setThread(ByVal thread_ As Thread)
        End Sub
    

        Public Overridable Overloads Function isRunning() As Boolean
        Return Me.f_running
        End Function
    

        Public Overridable Overloads Sub setRunning(ByVal running As Boolean)
        Me.f_running = running
        End Sub
    

        Public Overloads Sub updateModules()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "updateModules")
        Dim list_ As BasicArrayList = Me.findNewModules()
        Dim size As Integer = list_.size()
        Dim bundle_ As Bundle = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            bundle_ = Me.install(CType(list_.[get](index), URL))
            If bundle_ IsNot Nothing Then
                bundle_.start(InputAutomationNewBundleRunnable.f_MODULES_START_LEVEL)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Function getAllJarSymbolicNameHashMap() As HashMap
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "getAllJarSymbolicNameHashMap")
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        Dim jarFileBasicArrayList As BasicArrayList = Me.getJarModuleFileBasicArrayList()
        Me.f_logUtil.putF("Jar Module Files: " & JR.str(jarFileBasicArrayList), Me, "getAllJarSymbolicNameHashMap")
        Dim size As Integer = jarFileBasicArrayList.size()
        Dim file_ As File = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            file_ = CType(jarFileBasicArrayList.[get](index), File)
            If Not (file_.isDirectory()) Then
                Dim fileInputStream As FileInputStream = New FileInputStream(file_)
                Dim jarInputStream As JarInputStream = New JarInputStream(fileInputStream)
                Dim manifest As Manifest = jarInputStream.getManifest()
                If manifest Is Nothing Then
                Else
                    Dim symbolicName As String = manifest.getMainAttributes().getValue(Constants.JStatic.f_BUNDLE_SYMBOLICNAME)
                    If symbolicName IsNot Nothing Then
                    hashMap.put(symbolicName, New URL(JR.str(InputAutomationNewBundleRunnable.f_FILE) & JR.str(file_.getAbsolutePath())))
                    End If
                End If
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return hashMap
        End Function
    

        Public Overloads Function getJarModuleFileBasicArrayList() As BasicArrayList
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "getJarModuleFileBasicArrayList")
        Dim baseJarPath As String = JSystem.getProperty(InputAutomationNewBundleRunnable.f_JAR_DIR_PROP)
        If JString.startsWith(baseJarPath, InputAutomationNewBundleRunnable.f_FILE) Then
            baseJarPath = JString.substring(baseJarPath, JString.length(InputAutomationNewBundleRunnable.f_FILE))
        End If
        Dim jarFileFilter As FileFilter = BasicFileFilterUtil.getInstance(".jar")
        Dim path As String = JR.str(baseJarPath) & JR.str(InputAutomationNewBundleRunnable.f_INPUT_AUTMATION_MODULE_BUNDLE_JAR_PATH)
        Me.f_logUtil.putF("Path: " & JR.str(path), Me, "getJarModuleFileBasicArrayList")
        Dim file_ As File = New File(path)
        Me.f_logUtil.putF("File: " & JR.str(file_.getAbsolutePath()) & " isDirectory: " & JR.str(file_.isDirectory()), Me, "getJarModuleFileBasicArrayList")
        Return SubDirectory.getInstance().search(jarFileFilter, FileWrapperUtil.wrapFile(file_))
        End Function
    

        Public Overloads Function getInstalledJarSymbolicNameBasicArrayList() As BasicArrayList
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "getInstalledJarSymbolicNameBasicArrayList")
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        Dim bundleContext_ As BundleContext = InputAutomationBundleActivator.getBundleContext()
        Dim bundleArray As Bundle() = bundleContext_.getBundles()
        If bundleArray IsNot Nothing Then
            Me.f_logUtil.putF("bundleArray: " & JR.str(bundleArray.Length), Me, "getInputAutomationModuleServices")
            If True Then
            Dim index As Integer = 0
            Do While index < bundleArray.Length
                Dim bundle_ As Bundle = bundleArray(index)
                vector_.add(bundle_.getSymbolicName())
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
        End If
        Return vector_
        End Function
    

        Public Overloads Function isInstalled(ByVal symbolicName As String) As Boolean
        Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_START) & JR.str(symbolicName), Me, "isInstalled")
        Dim list_ As BasicArrayList = Me.getInstalledJarSymbolicNameBasicArrayList()
        Dim size As Integer = list_.size()
        Dim nextSymbolicName As String = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            nextSymbolicName = CType(list_.[get](index), String)
            If JString.compareTo(nextSymbolicName, symbolicName) = 0 Then
                Return True
            End If
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return False
        End Function
    

        Public Overloads Function findNewModules() As BasicArrayList
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "findNewModules")
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        Dim hashMap As HashMap = Me.getAllJarSymbolicNameHashMap()
        Me.f_logUtil.putF("All: " & JR.str(hashMap), Me, "findNewModules")
        Dim [set] As [Set] = hashMap.keySet()
        Dim symbolicNameArray As Object() = [set].toArray()
        Dim size As Integer = symbolicNameArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim symbolicName As String = CType(symbolicNameArray(index), String)
            If Not (Me.isInstalled(symbolicName)) Then
                vector_.add(hashMap.[get](symbolicName))
            End If
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        Return vector_
        End Function
    

        Public Overloads Function install(ByVal url_ As URL) As Bundle
        Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_START) & JR.str(url_), Me, "install")
        Dim bundleContext_ As BundleContext = InputAutomationBundleActivator.getBundleContext()
        Return bundleContext_.installBundle(JR.toString(url_))
        End Function
    

        Public Overridable Overloads Sub run()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_RUN)
            Me.setRunning(True)
            Dim timeHelper As TimeDelayHelper = New TimeDelayHelper(1000)
            Do While Me.isRunning()
                timeHelper.setStartTimeTNT()
                Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_ELAPSED) & JR.str(timeHelper.getElapsedTNT()), Me, Me.f_commonStrings.f_RUN)
                Me.updateModules()
                GoTo jbreak6
            jcontinue6:
            Loop
            jbreak6:
            Me.f_logUtil.putF(Me.f_commonStrings.f_END, Me, Me.f_commonStrings.f_RUN)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_RUN, e)
            Else
                Throw
            End If
        End Try
        End Sub

        Private Function jimpl_RunnableInterface_isRunning_1() As Boolean Implements RunnableInterface.isRunning
            Return Me.isRunning()
        End Function

        Private Sub jimpl_RunnableInterface_setRunning_2(ByVal jp0 As Boolean) Implements RunnableInterface.setRunning
            Me.setRunning(jp0)
        End Sub

        Private Sub jimpl_RunnableInterface_setThread_3(ByVal jp0 As Thread) Implements RunnableInterface.setThread
            Me.setThread(jp0)
        End Sub

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

End Namespace

