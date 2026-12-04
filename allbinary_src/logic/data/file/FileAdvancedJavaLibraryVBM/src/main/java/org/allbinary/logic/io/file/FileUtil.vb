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

    Public Class FileUtil
        Public f_logUtil As LogUtil
        Public f_directory As Directory
        Public f_logConfigTypeFactory As LogConfigTypeFactory
        Public f_commonStrings As CommonStrings
        Public f_streamUtil As StreamUtil
        Public f_WRITE_LABEL As String
        Public f_DATA_LABEL As String
        Public f_WRITE_METHOD As String
        Public Shared f_instance As FileUtil

        Shared Sub New()
            FileUtil.f_instance = New FileUtil()
        End Sub

        Private Sub jfields_FileUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_directory = Directory.getInstance()
            Me.f_logConfigTypeFactory = LogConfigTypeFactory.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_streamUtil = StreamUtil.getInstance()
            Me.f_WRITE_LABEL = "Write file: "
            Me.f_DATA_LABEL = " data: "
            Me.f_WRITE_METHOD = "write"
        End Sub
    

        Public Shared Overloads Function getInstance() As FileUtil
        Return FileUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_FileUtil()
        End Sub
    

        Public Overridable Overloads Sub write(ByVal inputStream_ As InputStream, ByVal file_ As AbFile)
        Dim dataOutputStream_ As AbDataOutputStream = DataOutputStreamFactory.getInstance().getInstanceForAbFile(file_)
        Me.write(inputStream_, dataOutputStream_)
        End Sub
    

        Public Overridable Overloads Sub write(ByVal inputStream_ As InputStream, ByVal dataOutputStream_ As AbDataOutputStream)
        Try
            dataOutputStream_ = CType(StreamUtil.getInstance().[get](inputStream_, dataOutputStream_, New SByte((16384) - 1) {}), AbDataOutputStream)
            dataOutputStream_.flush()
        Finally
            StreamUtil.getInstance().close(dataOutputStream_)
        End Try
        End Sub
    

        Public Overridable Overloads Sub write(ByVal inputStream_ As InputStream, ByVal dataOutputStream_ As AbDataOutputStream, ByVal buffer As SByte())
        Try
            dataOutputStream_ = CType(StreamUtil.getInstance().[get](inputStream_, dataOutputStream_, buffer), AbDataOutputStream)
            dataOutputStream_.flush()
        Finally
            StreamUtil.getInstance().close(dataOutputStream_)
        End Try
        End Sub
    

        Public Overloads Sub copy(ByVal dataInputStream As AbFileInputStream, ByVal dataOutputStream_ As AbDataOutputStream)
        Try
            dataOutputStream_ = CType(StreamUtil.getInstance().[get](dataInputStream, dataOutputStream_, New SByte((16384) - 1) {}), AbDataOutputStream)
            dataOutputStream_.flush()
        Finally
            StreamUtil.getInstance().close(dataOutputStream_)
            StreamUtil.getInstance().close(dataInputStream)
        End Try
        End Sub
    

        Public Overloads Function fixPath(ByVal file_ As AbFile, ByVal path As AbPath, ByVal realPath As AbPath, ByVal cloud As String) As AbPath
        Dim beginIndex As Integer = JString.indexOf(file_.getPath(), cloud) + JString.length(cloud)
        Dim endIndex As Integer = JString.indexOf(file_.getPath(), file_.getName())
        Dim fixedPathString As String = JR.str(realPath.toFileSystemString()) & JR.str(JString.substring(file_.getPath(), beginIndex, endIndex))
        Dim fixedPath As AbPath = New AbPath(fixedPathString, StringUtil.getInstance().f_EMPTY_STRING)
        Me.f_directory.create(fixedPath)
        Dim string_ As String = fixedPath.toFileSystemString()
        If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
            Me.f_logUtil.putF(string_, Me, "fixPath")
        End If
        Dim outPath As AbPath = New AbPath(string_, file_.getName())
        Return outPath
        End Function
    

        Public Overridable Overloads Sub copyToCloud(ByVal file_ As AbFile, ByVal path As AbPath, ByVal realPath As AbPath, ByVal cloud As String)
        Me.copyToCloud(file_, path, realPath, cloud, False, False)
        End Sub
    

        Public Overridable Overloads Sub copyToCloud(ByVal file_ As AbFile, ByVal path As AbPath, ByVal realPath As AbPath, ByVal cloud As String, ByVal overwriteNewer As Boolean, ByVal overwriteAll As Boolean)
        Try
            Dim outPath As AbPath = Me.fixPath(file_, path, realPath, cloud)
            Dim outFile As AbFile = AbFile.createAbFileFromAbPath(outPath)
            If Not (Me.copyPrepare(file_, outFile, overwriteNewer, overwriteAll)) Then
                Return
            Else
                If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append("Out File: ")
                    stringBuffer.append(outFile.getPath())
                    stringBuffer.append(" In File: ")
                    stringBuffer.append(file_.getPath())
                    stringBuffer.append(" to cloud.")
                    Me.f_logUtil.putF(JR.toString(stringBuffer), FileUtil.getInstance(), "copyToCloud")
                End If
            End If
            Dim dataOutputStream_ As AbDataOutputStream = DataOutputStreamFactory.getInstance().getInstanceForAbFile(outFile)
            Dim fileInputStream As AbFileInputStream = New AbFileLocalInputStream(file_)
            Me.copy(fileInputStream, dataOutputStream_)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILEERROR) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Error Copying File File: ")
                stringBuffer.append(JR.toString(file_))
                stringBuffer.append(" to cloud.")
                Me.f_logUtil.put(JR.toString(stringBuffer), FileUtil.getInstance(), "copyToCloud", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub copyToCloud(ByVal file_ As AbFile, ByVal outFile As AbFile)
        Me.copyToCloud(file_, outFile, False, False)
        End Sub
    

        Public Overridable Overloads Sub copyToCloud(ByVal file_ As AbFile, ByVal outFile As AbFile, ByVal overwriteNewer As Boolean, ByVal overwriteAll As Boolean)
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            If Not (Me.copyPrepare(file_, outFile, overwriteNewer, overwriteAll)) Then
                Return
            Else
                If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
                    stringBuffer.delete(0, stringBuffer.length())
                    stringBuffer.append("Out File: ")
                    stringBuffer.append(outFile.getPath())
                    stringBuffer.append(" In File: ")
                    stringBuffer.append(file_.getPath())
                    stringBuffer.append(" to cloud.")
                    Me.f_logUtil.putF(JR.toString(stringBuffer), FileUtil.getInstance(), "copyToCloud")
                End If
            End If
            Dim dataOutputStream_ As AbDataOutputStream = DataOutputStreamFactory.getInstance().getInstanceForAbFile(outFile)
            Dim fileInputStream As AbFileInputStream = New AbFileLocalInputStream(file_)
            Me.copy(fileInputStream, dataOutputStream_)
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILEERROR) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Error Copying File File: ")
                stringBuffer.append(JR.toString(file_))
                stringBuffer.append(" to cloud.")
                Me.f_logUtil.put(JR.toString(stringBuffer), FileUtil.getInstance(), "copyToCloud", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Function copyPrepare(ByVal fromFile As AbFile, ByVal toFile As AbFile, ByVal overwriteNewer As Boolean, ByVal overwriteAll As Boolean) As Boolean
        If toFile.exists() Then
            Dim stringBuffer As StringMaker = New StringMaker()
            If overwriteAll Then
                If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
                    stringBuffer.delete(0, stringBuffer.length())
                    stringBuffer.append("Overwriting File: ")
                    stringBuffer.append(toFile.getPath())
                    Me.f_logUtil.putF(JR.toString(stringBuffer), FileUtil.getInstance(), "copyFile")
                End If
                toFile.delete()
                toFile.createNewFile()
            ElseIf (toFile.lastModified() < fromFile.lastModified()) AndAlso overwriteNewer Then
                If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
                    stringBuffer.delete(0, stringBuffer.length())
                    stringBuffer.append("Newer by: ")
                    stringBuffer.appendlong(fromFile.lastModified() - toFile.lastModified())
                    stringBuffer.append("ms ")
                    stringBuffer.append("Copying File: ")
                    stringBuffer.append(toFile.getPath())
                    Me.f_logUtil.putF(JR.toString(stringBuffer), FileUtil.getInstance(), "copyFile")
                End If
                toFile.delete()
                toFile.createNewFile()
            Else
                If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
                    stringBuffer.delete(0, stringBuffer.length())
                    stringBuffer.append("File Already Exists")
                    If overwriteNewer Then
                        stringBuffer.append(" And Is Not Older")
                    Else
                        stringBuffer.append(" And Not A In Overwrite Mode")
                    End If
                    stringBuffer.append(CommonLabels.getInstance().f_COLON_SEP)
                    stringBuffer.append(toFile.getPath())
                    Me.f_logUtil.putF(JR.toString(stringBuffer), FileUtil.getInstance(), "copyFile")
                End If
                Return False
            End If
        Else
            toFile.createNewFile()
        End If
        Return True
        End Function
    

        Public Overloads Sub copyFile(ByVal fromFile As AbFile, ByVal toFile As AbFile)
        Me.copyFile(fromFile, toFile, False, False)
        End Sub
    

        Public Overloads Sub copyFile(ByVal fromFile As AbFile, ByVal toFile As AbFile, ByVal overwriteNewer As Boolean, ByVal overwriteAll As Boolean)
        Try
            If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Copying ")
                stringBuffer.appendlong(fromFile.length())
                stringBuffer.append(" bytes from File: ")
                stringBuffer.append(fromFile.getPath())
                stringBuffer.append(" to: ")
                stringBuffer.append(toFile.getPath())
                Me.f_logUtil.putF(JR.toString(stringBuffer), FileUtil.getInstance(), "copyFile")
            End If
            If Not (Me.copyPrepare(fromFile, toFile, overwriteNewer, overwriteAll)) Then
                Return
            End If
            Dim dataOutputStream_ As AbDataOutputStream = DataOutputStreamFactory.getInstance().getInstanceForAbFile(toFile)
            Dim fileInputStream As AbFileInputStream = AbFileInputStream.createFromAbFile(fromFile)
            Me.copy(fileInputStream, dataOutputStream_)
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILEERROR) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Error Copying File fromFile: ")
                stringBuffer.append(JR.toString(fromFile))
                stringBuffer.append(" to: ")
                stringBuffer.append(JR.toString(toFile))
                Me.f_logUtil.put(JR.toString(stringBuffer), FileUtil.getInstance(), "copyFile", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Function getNewDirectory(ByVal fromFile As AbFile) As String
        Dim newDirectory As String = fromFile.getPath()
        Dim separatorChar As String = FilePathData.getInstance().f_PATH_START
        If AbIOSystem.getInstance().isType("com.vobject.appengine.java.io") Then
            separatorChar = AbPathData.getInstance().f_SEPARATOR
        End If
        Dim lastIndex As Integer = JString.lastIndexOf(newDirectory, separatorChar)
        If lastIndex >= JString.length(newDirectory) Then
            newDirectory = JString.substring(newDirectory, 0, JString.length(newDirectory) - 1)
            lastIndex = JString.lastIndexOf(newDirectory, separatorChar)
        End If
        Return JString.substring(newDirectory, lastIndex, JString.length(newDirectory))
        End Function
    

        Public Overridable Overloads Sub copyDirectoryPortion(ByVal fromDirectoryAbPath As AbPath, ByVal toDirectoryAbPath As AbPath, ByVal overwriteNewer As Boolean, ByVal overwriteAll As Boolean, ByVal current As Integer, ByVal total As Integer)
        Dim file_ As AbFile = AbFile.createAbFileFromAbPath(fromDirectoryAbPath)
        If Not (file_.isDirectory()) Then
            Throw JR.toThrow(New JException("Not a directory: " & JR.str(file_.getPath())))
        End If
        Dim fileList As BasicArrayList = Me.f_directory.search(file_, True)
        Dim size As Integer = fileList.size()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Searched: ")
        stringBuffer.append(file_.getPath())
        stringBuffer.append(" Total: ")
        stringBuffer.appendint(size)
        Dim portion As Integer = (size \ total) + 1
        Dim start As Integer = portion * current
        Dim [end] As Integer = start + portion
        If [end] > size Then
            [end] = size
        End If
        stringBuffer.append(" Section: ")
        stringBuffer.appendint(start)
        stringBuffer.append(" - ")
        stringBuffer.appendint([end])
        If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
            Me.f_logUtil.putF(JR.toString(stringBuffer), FileUtil.getInstance(), "copySomeFilesToDirectory()")
        End If
        Dim nextFile As AbFile = Nothing
        If True Then
        Dim index As Integer = start
        Do While index < [end]
            nextFile = CType(fileList.[get](index), AbFile)
            If nextFile.isDirectory() Then
            Else
                Dim path As String = New AbPath(nextFile.getPath(), StringUtil.getInstance().f_EMPTY_STRING).getPath()
                Dim beginIndex As Integer = JString.length(fromDirectoryAbPath.getPath())
                If JString.indexOf(path, URLGLOBALS.getWebappPath()) < 0 Then
                    beginIndex = beginIndex - JString.length(New AbPath(URLGLOBALS.getWebappPath(), StringUtil.getInstance().f_EMPTY_STRING).getPath())
                End If
                Dim newPath As String = JR.str(toDirectoryAbPath.toFileSystemString()) & JR.str(JString.substring(path, beginIndex))
                Dim toFile As AbFile = AbFile.createAbFileFromAbPath(New AbPath(newPath, StringUtil.getInstance().f_EMPTY_STRING))
                Me.copyFile(nextFile, toFile, overwriteNewer, overwriteAll)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Sub copyDirectory(ByVal fromFile As AbFile, ByVal [to] As AbFile)
        Try
            If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Copying Directory from: ")
                stringBuffer.append(fromFile.getPath())
                stringBuffer.append(" to: ")
                stringBuffer.append([to].getPath())
                Me.f_logUtil.putF(JR.toString(stringBuffer), FileUtil.getInstance(), "copyDirectory")
            End If
            Dim newDirectory As String = FileUtil.getNewDirectory(fromFile)
            Dim newDirectoryAbPath As AbPath = New AbPath(JR.str([to].getPath()) & JR.str(AbPathData.getInstance().f_SEPARATOR) & JR.str(newDirectory), StringUtil.getInstance().f_EMPTY_STRING)
            If Not (Me.f_directory.create(newDirectoryAbPath)) Then
                Throw JR.toThrow(New JException("Failed to create directory: " & JR.str(newDirectoryAbPath)))
            End If
            Dim fileArray As AbFile() = FileWrapperUtil.wrapFiles(fromFile.listFiles())
            Dim size As Integer = fileArray.Length
            If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Copying ")
                stringBuffer.appendint(size)
                stringBuffer.append(" files from: ")
                stringBuffer.append(fromFile.getPath())
                stringBuffer.append(" to: ")
                stringBuffer.append([to].getPath())
                Me.f_logUtil.putF(JR.toString(stringBuffer), FileUtil.getInstance(), "copyDirectory")
            End If
            Dim file_ As AbFile = Nothing
            If True Then
            Dim index As Integer = 0
            Do While index < size
                file_ = fileArray(index)
                If file_.isFile() Then
                    Me.copyFile(file_, AbFile.createAbFilePathAndName(JR.toString(newDirectoryAbPath), file_.getName()))
                ElseIf file_.isDirectory() Then
                    Me.copyDirectory(file_, AbFile.createAbFileFromAbPath(newDirectoryAbPath))
                Else
                    Throw JR.toThrow(New JException("File Copy Error"))
                End If
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILEERROR) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Error Copying Directory fromFile: ")
                stringBuffer.append(JR.toString(fromFile))
                stringBuffer.append(" to: ")
                stringBuffer.append(JR.toString([to]))
                Me.f_logUtil.put(JR.toString(stringBuffer), FileUtil.getInstance(), "copyDirectory", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function copy(ByVal fromAbPath As AbPath, ByVal [to] As AbPath) As Boolean
        Dim COPY_ As String = "copy"
        Try
            If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Copying AbPaths from: ")
                stringBuffer.append(JR.toString(fromAbPath))
                stringBuffer.append(" to: ")
                stringBuffer.append(JR.toString([to]))
                Me.f_logUtil.putF(JR.toString(stringBuffer), FileUtil.getInstance(), COPY_)
            End If
            If fromAbPath Is Nothing Then
                Throw JR.toThrow(New JException("Cannot Copy From A Null Location"))
            End If
            If [to] Is Nothing Then
                Throw JR.toThrow(New JException("Cannot Copy To A Null Location"))
            End If
            Dim fromLocationFile As AbFile = AbFile.createAbFileFromAbPath(fromAbPath)
            Dim toLocationFile As AbFile = AbFile.createAbFileFromAbPath([to])
            If fromLocationFile.isFile() Then
                If toLocationFile.isDirectory() Then
                    Dim file_ As AbFile = AbFile.createAbFileWithChild(toLocationFile, fromLocationFile.getName())
                    Me.copyFile(fromLocationFile, file_)
                    If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
                        Dim stringBuffer As StringMaker = New StringMaker()
                        stringBuffer.append("Copied file=")
                        stringBuffer.append(fromLocationFile.getName())
                        stringBuffer.append(" from: ")
                        stringBuffer.append(fromLocationFile.getPath())
                        stringBuffer.append(" to: ")
                        stringBuffer.append(toLocationFile.getPath())
                        Me.f_logUtil.putF(JR.toString(stringBuffer), FileUtil.getInstance(), COPY_)
                    End If
                Else
                    Me.copyFile(fromLocationFile, toLocationFile)
                    If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
                        Dim stringBuffer As StringMaker = New StringMaker()
                        stringBuffer.append("Copied file with new name ")
                        stringBuffer.append(" from: ")
                        stringBuffer.append(fromLocationFile.getPath())
                        stringBuffer.append(" to: ")
                        stringBuffer.append(toLocationFile.getPath())
                        Me.f_logUtil.putF(JR.toString(stringBuffer), FileUtil.getInstance(), COPY_)
                    End If
                End If
            ElseIf fromLocationFile.isDirectory() AndAlso toLocationFile.isDirectory() Then
                If JString.charAt(fromAbPath.toFileSystemString(), JString.length(fromAbPath.toFileSystemString()) - 1) = File.f_separatorChar Then
                    If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
                        Me.f_logUtil.putF("Copying subdirectories", FileUtil.getInstance(), COPY_)
                    End If
                    Dim fileArray As AbFile() = FileWrapperUtil.wrapFiles(fromLocationFile.listFiles())
                    If True Then
                    Dim index As Integer = 0
                    Do While index < fileArray.Length
                        Dim file_ As AbFile = fileArray(index)
                        If file_.isFile() Then
                            Dim aFile As AbFile = AbFile.createAbFileWithChild(toLocationFile, file_.getName())
                            Me.copyFile(file_, aFile)
                        ElseIf file_.isDirectory() Then
                            Me.copyDirectory(file_, toLocationFile)
                        Else
                            Throw JR.toThrow(New JException("File Copy Error"))
                        End If
                    jcontinue3:
                        index += 1
                    Loop
                    End If
                    jbreak3:
                    If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
                        Me.f_logUtil.putF("Copied subdirectories", FileUtil.getInstance(), COPY_)
                    End If
                Else
                    If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
                        Me.f_logUtil.putF("Copyinhg directory", FileUtil.getInstance(), COPY_)
                    End If
                    Me.copyDirectory(fromLocationFile, toLocationFile)
                    If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILE) Then
                        Me.f_logUtil.putF("Copied directory", FileUtil.getInstance(), COPY_)
                    End If
                End If
            End If
            Return True
        Catch jex8 As System.Exception
            Dim jt8 As Object = JR.throwable(jex8)
            If TypeOf jt8 Is JException Then
                Dim e As JException = jt8
            If LogConfigTypes.f_LOGGING.contains(Me.f_logConfigTypeFactory.f_FILEERROR) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Error Copying fromAbPath: ")
                stringBuffer.append(JR.toString(fromAbPath))
                stringBuffer.append(" to: ")
                stringBuffer.append(JR.toString([to]))
                Me.f_logUtil.put(JR.toString(stringBuffer), FileUtil.getInstance(), COPY_, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function shouldSkip(ByVal file_ As AbFile, ByVal skipFiles As String()) As Boolean
        Dim size As Integer = skipFiles.Length
        Dim skipFile As String = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            skipFile = skipFiles(index)
            If JString.compareTo(file_.getPath(), skipFile) = 0 Then
                Return True
            End If
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return False
        End Function
    

        Public Overridable Overloads Sub write(ByVal filePath As String, ByVal string_ As String)
        Dim dataOutputStream_ As AbDataOutputStream = Nothing
        Try
            PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_WRITE_LABEL).append(filePath).append(Me.f_DATA_LABEL).append(string_)), Me, Me.f_WRITE_METHOD)
            Dim fileInputStreamFactory As FileStreamFactory = FileStreamFactory.getInstance()
            Dim fileOutputStream As OutputStream = fileInputStreamFactory.getFileOutputStreamInstance(StringUtil.getInstance().f_EMPTY_STRING, filePath)
            dataOutputStream_ = New AbDataOutputStream(fileOutputStream)
            dataOutputStream_.write(JString.getBytes(string_), 0, JString.length(string_))
            dataOutputStream_.flush()
        Finally
            StreamUtil.getInstance().close(dataOutputStream_)
        End Try
        End Sub
    

        Public Overridable Overloads Function loadFileAsList(ByVal file_ As AbFile, ByVal max As Integer, ByVal byteArray1 As SByte()) As BasicArrayList
        Return FileUtil2.getInstance().loadFileAsList(file_, max, byteArray1)
        End Function
    End Class

End Namespace

