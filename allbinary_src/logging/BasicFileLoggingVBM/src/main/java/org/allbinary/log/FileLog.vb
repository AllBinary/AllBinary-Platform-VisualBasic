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

    Public Class FileLog
        Public Shared f_stringUtil As StringUtil
        Public Const f_logLength As Long = 33000000
        Public Const f_logPath As String = ("g:" & "\" & "log" & "\" & "")
        Public Shared f_extension As String
        Public Shared f_fileName As String
        Public Shared f_backupFileName As String
        Public Const f_ORG_ALLBINARY As String = "org.allbinary: "
        Public Shared f_firstTime As Boolean
        Public Shared f_logFile As File
        Public Shared f_logFileBak As File
        Public Shared f_fileOut As BufferedWriter
        Public Shared f_backupIndex As Integer

        Shared Sub New()
            FileLog.f_stringUtil = StringUtil.getInstance()
            FileLog.f_extension = JString.newString("dat")
            FileLog.f_fileName = JString.newString("log." & JR.str(FileLog.f_extension))
            FileLog.f_backupFileName = JString.concat(FileLog.f_fileName, ".bak")
            FileLog.f_firstTime = True
            FileLog.f_logFile = New File(FileLog.f_logPath, FileLog.f_fileName)
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function createLogFile() As Boolean
        Try
            FileLog.f_logFile = New File(FileLog.f_logPath, FileLog.f_fileName)
            If Not (FileLog.f_firstTime) Then
                FileLog.f_fileOut = New BufferedWriter(New FileWriter(FileLog.f_logFile))
            Else
                FileLog.f_firstTime = False
                Dim raFile As RandomAccessFile = New RandomAccessFile(FileLog.f_logFile, "rw")
                raFile.seek(raFile.length())
                FileLog.f_fileOut = New BufferedWriter(New FileWriter(raFile.getFD()))
            End If
            Dim canWrite As Boolean = FileLog.f_logFile.canWrite()
            Return canWrite
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            JSystem.f_out.println("Error Creating Log: " & JR.str(e))
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Function createLogFileBackup() As Boolean
        Try
            Dim stringMaker_ As StringMaker = New StringMaker()
            FileLog.f_logFileBak = New File(FileLog.f_logPath, JR.toString(stringMaker_.append(FileLog.f_backupFileName).append(CommonSeps.getInstance().f_PERIOD).appendint(FileLog.f_backupIndex)))
            Do While FileLog.f_logFileBak.isFile()
                FileLog.f_backupIndex += 1
                stringMaker_.delete(0, stringMaker_.length())
                FileLog.f_logFileBak = New File(FileLog.f_logPath, JR.toString(stringMaker_.append(FileLog.f_backupFileName).append(CommonSeps.getInstance().f_PERIOD).appendint(FileLog.f_backupIndex)))
            jcontinue1:
            Loop
            jbreak1:
            Dim line As String = ""
            Dim tmpOut As BufferedWriter = New BufferedWriter(New FileWriter(FileLog.f_logFileBak))
            Dim tmpIn As BufferedReader = New BufferedReader(New FileReader(FileLog.f_logFile))
            Do While tmpIn.ready()
                line = tmpIn.readLine()
                tmpOut.write(line, 0, JString.length(line))
                tmpOut.newLine()
            jcontinue2:
            Loop
            jbreak2:
            tmpOut.flush()
            tmpOut.close()
            tmpIn.close()
            FileLog.f_logFile.delete()
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            JSystem.f_out.println("Error Creating Backup: " & JR.str(e))
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Function put(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String) As String
        Return FileLog.put(specialMessage, anyType, functionName, Nothing)
        End Function
    

        Public Shared Overloads Function put(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String, ByVal exception_ As JThrowable) As String
        Try
            If FileLog.f_firstTime = True Then
                FileLog.createLogFileBackup()
                If FileLog.createLogFile() = False Then
                    Return JString.newString("Log File Creation Error")
                End If
            End If
            Dim length As Long = FileLog.f_logFile.length()
            If length > FileLog.f_logLength Then
                If (Not ((FileLog.createLogFileBackup()))) OrElse (FileLog.createLogFile() = False) Then
                    Return JString.newString("Couldn't Create a Backup file")
                End If
            End If
            Dim className As String = JString.newString(FileLog.f_stringUtil.f_NULL_STRING)
            If functionName Is Nothing Then
            functionName = JString.newString(FileLog.f_stringUtil.f_NULL_STRING)
            End If
            If specialMessage Is Nothing Then
            specialMessage = JString.newString(FileLog.f_stringUtil.f_NULL_STRING)
            End If
            If JR.getClass(anyType) IsNot Nothing Then
            className = JString.newString(JR.getClass(anyType))
            End If
            Dim message As String = LogFormatUtil.getInstance().[get](className, functionName, specialMessage, exception_)
            FileLog.f_fileOut.write(message, 0, JString.length(message))
            FileLog.f_fileOut.newLine()
            FileLog.f_fileOut.flush()
            Return JString.newString(JR.str(FileLog.f_ORG_ALLBINARY) & JR.str(message))
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Return JString.newString("Error: " & JR.str(e))
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Function put(ByVal specialMessage As String, ByVal className As String, ByVal functionName As String) As String
        Return FileLog.put(specialMessage, className, functionName, Nothing)
        End Function
    

        Public Shared Overloads Function put(ByVal specialMessage As String, ByVal className As String, ByVal functionName As String, ByVal exception_ As JException) As String
        Try
            If FileLog.f_firstTime = True Then
                FileLog.createLogFileBackup()
                If FileLog.createLogFile() = False Then
                    Return JString.newString("Log File Creation Error")
                End If
            End If
            Dim length As Long = FileLog.f_logFile.length()
            If length > FileLog.f_logLength Then
                If (Not ((FileLog.createLogFileBackup()))) OrElse (FileLog.createLogFile() = False) Then
                    Return JString.newString("Couldn't Create a Backup file")
                End If
            End If
            If functionName Is Nothing Then
            functionName = JString.newString(FileLog.f_stringUtil.f_NULL_STRING)
            End If
            If specialMessage Is Nothing Then
            specialMessage = JString.newString(FileLog.f_stringUtil.f_NULL_STRING)
            End If
            Dim message As String = LogFormatUtil.getInstance().[get](className, functionName, specialMessage, exception_)
            FileLog.f_fileOut.write(message, 0, JString.length(message))
            FileLog.f_fileOut.newLine()
            FileLog.f_fileOut.flush()
            Return JString.newString(JR.str(FileLog.f_ORG_ALLBINARY) & JR.str(message))
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Return JString.newString("Error: " & JR.str(e))
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Function getFilePath() As String
        Return JR.str(FileLog.f_logPath) & JR.str(FileLog.f_fileName)
        End Function
    End Class

End Namespace

