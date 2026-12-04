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

    Public Class AbSqlTableUtil
        Public f_logUtil As LogUtil
        Public f_EXTENSION As String
        Public f_END As String
        Public f_SAVING_BACKUP_PATH As String
        Public f_FILE_LABEL As String
        Public f_METHOD_RESTORE_TABLE As String
        Public f_METHOD_BACKUP_TABLE As String
        Public f_METHOD_BACKUP_FILE As String
        Public f_METHOD_GET_OUTPUT_STREAM As String
        Public f_TABLE_CREATION_SUCCESS As String
        Public f_DROPPED_SUCCESS As String
        Public f_SAVING As String
        Public f_APPENDING As String
        Public f_TABLE_LABEL As String
        Public f_BACKUP_SUCCESS As String
        Public f_ERROR_CREATING As String
        Public f_TOTAL_LABEL As String
        Public f_SECTION_LABEL As String
        Public f_DASH As String
        Public f_PORTION_RESTORED As String
        Public f_specialCharArray As Char()
        Public f_NEW_LINE As String
        Public f_stringUtil As StringUtil
        Public f_commonStrings As CommonStrings
        Public f_commonSeps As CommonSeps
        Public f_sqlStrings As SqlStrings
        Public Shared f_instance As AbSqlTableUtil

        Shared Sub New()
            AbSqlTableUtil.f_instance = New AbSqlTableUtil()
        End Sub

        Public Sub New()
            Me.jfields_AbSqlTableUtil()
        End Sub

        Private Sub jfields_AbSqlTableUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_EXTENSION = ".adb"
            Me.f_END = ("')" & ChrW(10) & "")
            Me.f_SAVING_BACKUP_PATH = "Saving Backup: Path: "
            Me.f_FILE_LABEL = " File: "
            Me.f_METHOD_RESTORE_TABLE = "restoreTable()"
            Me.f_METHOD_BACKUP_TABLE = "backupTable()"
            Me.f_METHOD_BACKUP_FILE = "backupFile()"
            Me.f_METHOD_GET_OUTPUT_STREAM = "getOutputStream()"
            Me.f_TABLE_CREATION_SUCCESS = "Table Creation Successful: "
            Me.f_DROPPED_SUCCESS = " Dropped Successfully"
            Me.f_SAVING = "Saving: "
            Me.f_APPENDING = "Appending: "
            Me.f_TABLE_LABEL = "Table: "
            Me.f_BACKUP_SUCCESS = " Backup Success"
            Me.f_ERROR_CREATING = "Error Creating: "
            Me.f_TOTAL_LABEL = " Total: "
            Me.f_SECTION_LABEL = " Section: "
            Me.f_DASH = " - "
            Me.f_PORTION_RESTORED = " Portion Restored"
            Me.f_specialCharArray = New Char() {ChrW(10), ChrW(12), ChrW(13)}
            Me.f_NEW_LINE = ("" & "\" & "n")
            Me.f_stringUtil = StringUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_sqlStrings = SqlStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As AbSqlTableUtil
        Return AbSqlTableUtil.f_instance
        End Function
    

        Public Overloads Function getOutputStream(ByVal backupPath As String, ByVal tableName As String) As OutputStream
        Try
            Dim fileName As String = JR.str(tableName) & JR.str(Me.f_EXTENSION)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(JR.str(Me.f_SAVING) & JR.str(tableName), Me, Me.f_METHOD_GET_OUTPUT_STREAM)
            End If
            Dim backupFilePath As AbPath = New AbPath(backupPath, fileName)
            Dim backupFile As AbFile = AbFile.createAbFile(backupFilePath)
            If backupFile.exists() Then
                Me.backupFile(backupFilePath, backupPath, tableName)
                backupFile.delete()
            End If
            backupFile.createNewFile()
            Dim outputStream_ As OutputStream = New AbFileOutputStream(backupFile)
            Return outputStream_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put("Create File", Me, Me.f_METHOD_GET_OUTPUT_STREAM, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function backupFile(ByVal path As AbPath, ByVal backupPath As String, ByVal tableName As String) As Boolean
        Try
            Dim calendar_ As Calendar = Calendar.getInstance()
            Dim timeLong As Object = JR.boxLong(calendar_.getTimeInMillis())
            Dim time As String = JR.toString(timeLong)
            Dim stringBuffer As StringMaker = New StringMaker()
            Dim fileName As String = JR.str(tableName) & JR.str(Me.f_EXTENSION)
            stringBuffer.append(backupPath)
            stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
            stringBuffer.append(time)
            Dim backupAbPath As AbPath = New AbPath(JR.toString(stringBuffer))
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append(Me.f_SAVING_BACKUP_PATH)
                stringBuffer.append(backupAbPath.toFileSystemString())
                stringBuffer.append(Me.f_FILE_LABEL)
                stringBuffer.append(fileName)
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_METHOD_BACKUP_FILE)
            End If
            Directory.create(backupAbPath)
            Dim backupFileBak As AbFile = AbFile.createAbFile(backupAbPath.toFileSystemString())
            backupFileBak.createNewFile()
            FileUtil.getInstance().copy(path, backupAbPath)
            Return True
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_METHOD_BACKUP_FILE, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function convertNewLines(ByVal value As String) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim index As Integer = 0
        Dim lastIndex As Integer = 0
        Do While index < JString.length(value)
            index = JString.indexOf(value, Me.f_specialCharArray(0), lastIndex)
            If index <> (-1) Then
                Dim nextLine As String = JString.substring(value, lastIndex, index - 1)
                stringBuffer.append(nextLine)
                stringBuffer.append(Me.f_NEW_LINE)
                lastIndex = index + 1
            Else
                GoTo jbreak1
            End If
        jcontinue1:
        Loop
        jbreak1:
        If lastIndex < JString.length(value) Then
            stringBuffer.append(JString.substring(value, lastIndex, JString.length(value)))
        End If
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function backupTable(ByVal abSqlTable_ As AbSqlTable) As String
        Dim tableName As String = abSqlTable_.getTableName()
        Try
            Dim count As Integer = 0
            Dim sqlStatement As String = JR.str(Me.f_sqlStrings.f_SELECT_ALL_FROM) & JR.str(tableName)
            Dim path As String = JR.str(URLGLOBALS.getMainPath()) & JR.str(PATH_GLOBALS.getInstance().f_BACKUP_PATH)
            If Not (Directory.create(New AbPath(path))) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Me.f_logUtil.putF(JR.str(Me.f_ERROR_CREATING) & JR.str(path), Me, Me.f_METHOD_BACKUP_TABLE)
                End If
            End If
            Dim rset As ResultSet = abSqlTable_.executeSQLStatement(sqlStatement)
            Dim rsmd As ResultSetMetaData = rset.getMetaData()
            Dim colNum As Integer = rsmd.getColumnCount()
            Dim QUERY_START As String = JR.toString(New StringBuilder().append(Me.f_sqlStrings.f_INSERT_INTO).append(tableName).append(Me.f_sqlStrings.f_VALUES))
            Dim stringBuffer As StringMaker = New StringMaker()
            Dim outputStream_ As OutputStream = Me.getOutputStream(path, tableName)
            Do While rset.[next]()
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append(QUERY_START)
                If True Then
                Dim i As Integer = 1
                Do While i < colNum
                    Dim value As String = rset.getString(i)
                    stringBuffer.append(Me.convertNewLines(value))
                    stringBuffer.append(Me.f_sqlStrings.f_SINGLE_QUOTE_COMMA_SEP)
                jcontinue3:
                    i += 1
                Loop
                End If
                jbreak3:
                stringBuffer.append(rset.getString(colNum))
                stringBuffer.append(Me.f_END)
                Dim sqlStatementLine As String = JR.toString(stringBuffer)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Me.f_logUtil.putF(JR.str(Me.f_APPENDING) & JR.str(sqlStatementLine), Me, Me.f_METHOD_BACKUP_TABLE)
                End If
                outputStream_.write(JString.getBytes(sqlStatementLine))
            jcontinue2:
            Loop
            jbreak2:
            StreamUtil.getInstance().close(outputStream_)
            Return JR.str(Me.f_TABLE_LABEL) & JR.str(tableName) & JR.str(Me.f_BACKUP_SUCCESS)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(("Backup Table Failed" & ChrW(10) & "SQL Statement"), Me, Me.f_METHOD_BACKUP_TABLE, e)
            End If
            Return JR.str(Me.f_TABLE_LABEL) & JR.str(tableName) & " Backup Failed"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function restoreTable(ByVal abSqlTable_ As AbSqlTable, ByVal portion_ As Portion) As String
        Dim tableName As String = abSqlTable_.getTableName()
        Try
            Dim path As String = JR.str(URLGLOBALS.getMainPath()) & JR.str(PATH_GLOBALS.getInstance().f_BACKUP_PATH)
            Dim current As Integer = portion_.getCurrent().intValue()
            If current = 0 Then
                If Directory.create(New AbPath(path)) Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                        Me.f_logUtil.putF(JR.str(Me.f_ERROR_CREATING) & JR.str(path), Me, Me.f_METHOD_RESTORE_TABLE)
                    End If
                End If
            End If
            Dim backupFile As AbFile = AbFile.createAbFile(path, JR.str(tableName) & JR.str(Me.f_EXTENSION))
            Dim bufferedLineReader_ As BufferedLineReader = New BufferedLineReader(backupFile)
            Dim size As Long = bufferedLineReader_.getSize()
            Dim section As Long = (size \ portion_.getTotal().intValue()) + 1
            Dim start As Long = section * current
            Dim [end] As Long = start + section
            If [end] > size Then
                [end] = size
            End If
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(Me.f_TOTAL_LABEL)
            stringBuffer.append(size)
            stringBuffer.append(Me.f_SECTION_LABEL)
            stringBuffer.append(start)
            stringBuffer.append(Me.f_DASH)
            stringBuffer.append([end])
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_METHOD_RESTORE_TABLE)
            End If
            bufferedLineReader_.readUpToLines(start)
            Dim line As String = Me.f_stringUtil.f_EMPTY_STRING
            Do While (bufferedLineReader_.getCurrent() < [end]) AndAlso bufferedLineReader_.ready()
                line = bufferedLineReader_.readLine()
                If JString.length(line) > 1 Then
                    abSqlTable_.executeSQLStatement(line)
                End If
            jcontinue4:
            Loop
            jbreak4:
            stringBuffer.append(Me.f_commonSeps.f_SPACE)
            stringBuffer.append(Me.f_TABLE_LABEL)
            stringBuffer.append(tableName)
            stringBuffer.append(Me.f_PORTION_RESTORED)
            Return JR.toString(stringBuffer)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGERROR) Then
                Me.f_logUtil.put(("Restore Table Failed" & ChrW(10) & "SQL Statement"), Me, Me.f_METHOD_RESTORE_TABLE, e)
            End If
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(Me.f_TABLE_LABEL)
            stringBuffer.append(tableName)
            stringBuffer.append(" Restoration Failed")
            Return JR.toString(stringBuffer)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

