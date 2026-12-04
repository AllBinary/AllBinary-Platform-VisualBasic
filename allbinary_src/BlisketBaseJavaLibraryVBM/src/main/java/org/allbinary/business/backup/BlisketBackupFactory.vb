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

    Public Class BlisketBackupFactory
        Public f_logUtil As LogUtil
        Public f_stringUtil As StringUtil
        Public f_commonStrings As CommonStrings
        Public f_directory As Directory
        Public Shared f_instance As BlisketBackupFactory

        Shared Sub New()
            BlisketBackupFactory.f_instance = New BlisketBackupFactory()
        End Sub

        Public Sub New()
            Me.jfields_BlisketBackupFactory()
        End Sub

        Private Sub jfields_BlisketBackupFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_stringUtil = StringUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_directory = Directory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As BlisketBackupFactory
        Return BlisketBackupFactory.f_instance
        End Function
    

        Public Overloads Function getFileBasicArrayList(ByVal pathString As String) As BasicArrayList
        Dim path As AbPath = New AbPath(pathString, Me.f_stringUtil.f_EMPTY_STRING)
        Dim file_ As AbFile = AbFile.createAbFileFromAbPath(path)
        Return Me.f_directory.search(file_, True)
        End Function
    

        Public Overridable Overloads Sub backup()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "backup()")
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(URLGLOBALS.getWebappPath())
            stringBuffer.append(PATH_GLOBALS.getInstance().f_BACKUP_PATH)
            Dim backupPath As String = JR.toString(stringBuffer)
            Dim path As AbPath = New AbPath(backupPath, Me.f_stringUtil.f_EMPTY_STRING)
            Dim fileBasicArrayList As BasicArrayList = Me.getFileBasicArrayList(backupPath)
            Me.backup(fileBasicArrayList, JR.str(path.toFileSystemString()) & "backup.zip")
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "backup()", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub backupViews()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "backupViews()")
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(URLGLOBALS.getWebappPath())
            stringBuffer.append(PATH_GLOBALS.getInstance().f_BACKUP_PATH)
            Dim backupPath As String = JR.toString(stringBuffer)
            Dim path As AbPath = New AbPath(backupPath, Me.f_stringUtil.f_EMPTY_STRING)
            Dim fileBasicArrayList As BasicArrayList = New BasicArrayListD()
            Dim storeFrontsEntity_ As StoreFrontsEntity = StoreFrontsEntityFactory.getInstance().getStoreFrontsEntityInstance()
            Dim storeFrontNamesBasicArrayList As BasicArrayList = storeFrontsEntity_.getStoreFrontNames()
            Dim size As Integer = storeFrontNamesBasicArrayList.size()
            Dim nextStore As String = Nothing
            Dim viewsPath As String = Nothing
            If True Then
            Dim index As Integer = 0
            Do While index < size
                nextStore = CType(storeFrontNamesBasicArrayList.[get](index), String)
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append(URLGLOBALS.getWebappPath())
                stringBuffer.append(PATH_GLOBALS.getInstance().f_VIEWS_PATH)
                stringBuffer.append(nextStore)
                viewsPath = JR.toString(stringBuffer)
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append("Backup Store Views: ")
                stringBuffer.append(nextStore)
                stringBuffer.append(" from: ")
                stringBuffer.append(viewsPath)
                PreLogUtil.put(JR.toString(stringBuffer), Me, "backupViews()")
                fileBasicArrayList.addAllList(Me.getFileBasicArrayList(viewsPath))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Me.backup(fileBasicArrayList, JR.str(path.toFileSystemString()) & "backupViews.zip")
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "backupViews()", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub backupResources()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "backupResources()")
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(URLGLOBALS.getWebappPath())
            stringBuffer.append(PATH_GLOBALS.getInstance().f_BACKUP_PATH)
            Dim backupPath As String = JR.toString(stringBuffer)
            Dim path As AbPath = New AbPath(backupPath, Me.f_stringUtil.f_EMPTY_STRING)
            Dim fileBasicArrayList As BasicArrayList = New BasicArrayListD()
            Dim storeFrontsEntity_ As StoreFrontsEntity = StoreFrontsEntityFactory.getInstance().getStoreFrontsEntityInstance()
            Dim storeFrontNamesBasicArrayList As BasicArrayList = storeFrontsEntity_.getStoreFrontNames()
            Dim size As Integer = storeFrontNamesBasicArrayList.size()
            Dim nextStore As String = Nothing
            Dim storeFrontInterface_ As StoreFrontInterface = Nothing
            Dim resourcesPath As String = Nothing
            If True Then
            Dim index As Integer = 0
            Do While index < size
                nextStore = CType(storeFrontNamesBasicArrayList.[get](index), String)
                storeFrontInterface_ = storeFrontsEntity_.getStoreFrontInterface(nextStore)
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append(URLGLOBALS.getWebappPath())
                stringBuffer.append(storeFrontInterface_.getCurrentHostNamePath())
                stringBuffer.append(storeFrontInterface_.getCategoryPath())
                resourcesPath = JR.toString(stringBuffer)
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append("Backup Store Resrouces: ")
                stringBuffer.append(nextStore)
                stringBuffer.append(" from: ")
                stringBuffer.append(resourcesPath)
                PreLogUtil.put(JR.toString(stringBuffer), Me, "backupResources()")
                fileBasicArrayList.addAllList(Me.getFileBasicArrayList(resourcesPath))
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
            Me.backup(fileBasicArrayList, JR.str(path.toFileSystemString()) & "backupResources.zip")
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "backupResources()", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub backupJsps()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "backupJsps()")
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(URLGLOBALS.getWebappPath())
            stringBuffer.append(PATH_GLOBALS.getInstance().f_BACKUP_PATH)
            Dim backupPath As String = JR.toString(stringBuffer)
            Dim path As AbPath = New AbPath(backupPath, Me.f_stringUtil.f_EMPTY_STRING)
            Dim fileBasicArrayList As BasicArrayList = New BasicArrayListD()
            Dim storeFrontsEntity_ As StoreFrontsEntity = StoreFrontsEntityFactory.getInstance().getStoreFrontsEntityInstance()
            Dim storeFrontNamesBasicArrayList As BasicArrayList = storeFrontsEntity_.getStoreFrontNames()
            Dim size As Integer = storeFrontNamesBasicArrayList.size()
            Dim nextStore As String = Nothing
            If True Then
            Dim index As Integer = 0
            Do While index < size
                nextStore = CType(storeFrontNamesBasicArrayList.[get](index), String)
                PreLogUtil.put("Backup Store Jsps: " & JR.str(nextStore), Me, "backupJsps()")
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append(URLGLOBALS.getWebappPath())
                stringBuffer.append(nextStore)
                fileBasicArrayList.addAllList(Me.getFileBasicArrayList(JR.toString(stringBuffer)))
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
            Me.backup(fileBasicArrayList, JR.str(path.toFileSystemString()) & "backupJsps.zip")
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "backupJsps()", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub backup(ByVal fileBasicArrayList As BasicArrayList, ByVal zipFile As String)
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append("ZipFile: ")
            stringBuffer.append(zipFile)
            stringBuffer.append(" BasicArrayList: ")
            stringBuffer.appendint(fileBasicArrayList.size())
            PreLogUtil.put("Creating Backup Zip File: " & JR.str(JR.toString(stringBuffer)), Me, "backup()")
            ZipFileUtil.getInstance().create(zipFile, fileBasicArrayList)
            Me.f_logUtil.putF("Created Backup Zip File", Me, "backup()")
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "backup()", e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

