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

    Public Class ZipFileUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public Shared f_instance As ZipFileUtil

        Shared Sub New()
            ZipFileUtil.f_instance = New ZipFileUtil()
        End Sub

        Public Sub New()
            Me.jfields_ZipFileUtil()
        End Sub

        Private Sub jfields_ZipFileUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ZipFileUtil
        Return ZipFileUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub create(ByVal outFilename As String, ByVal fileBasicArrayList As BasicArrayList)
        Try
            Dim zipFile As AbFile = AbFile.createAbFile(outFilename)
            If zipFile.exists() Then
                zipFile.delete()
            End If
            zipFile.createNewFile()
            Dim outputStream_ As ZipOutputStream = New ZipOutputStream(AbFileOutputStream.createFromAbFile(zipFile))
            Dim streamUtil_ As StreamUtil = StreamUtil.getInstance()
            Dim stringBuffer As StringMaker = New StringMaker()
            Dim byteArray As SByte() = New SByte((16384) - 1) {}
            Dim fileInputStream As AbFileInputStream = Nothing
            Dim size As Integer = fileBasicArrayList.size()
            Dim current As Integer = 0
            If True Then
            Dim i As Integer = 0
            Do While i < size
                Dim file_ As AbFile = CType(fileBasicArrayList.[get](i), AbFile)
                If file_.isDirectory() Then
                ElseIf file_.isFile() Then
                    stringBuffer.delete(0, stringBuffer.length())
                    stringBuffer.appendint(current)
                    stringBuffer.append(" Creating Zip File Entry: ")
                    stringBuffer.append(file_.getPath())
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "create()")
                    Try
                        fileInputStream = AbFileInputStream.createFromAbFile(file_)
                        outputStream_.putNextEntry(New ZipEntry(file_.getPath()))
                        streamUtil_.[get](fileInputStream, outputStream_, byteArray)
                        outputStream_.closeEntry()
                        streamUtil_.close(fileInputStream)
                    Catch jex2 As System.Exception
                        Dim jt2 As Object = JR.throwable(jex2)
                        If TypeOf jt2 Is JException Then
                            Dim e As JException = jt2
                        Me.f_logUtil.putF("Skipping File (Probably Local): " & JR.str(file_.getPath()), Me, "create()")
                        Else
                            Throw
                        End If
                    End Try
                End If
                current += 1
            jcontinue1:
                i += 1
            Loop
            End If
            jbreak1:
            streamUtil_.close(outputStream_)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "create", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub unzip(ByVal path As String, ByVal zipFile As AbFile, ByVal fileName As String)
        Dim buffer As SByte() = New SByte((16384) - 1) {}
        Dim inputStream_ As ZipInputStream = Nothing
        Try
            inputStream_ = New ZipInputStream(AbFileInputStream.createFromAbFile(zipFile))
            Dim zipEntry As ZipEntry = Nothing
            Dim stringBuffer As StringMaker = New StringMaker()
            Dim fileUtil_ As FileUtil = FileUtil.getInstance()
            Do While (JR.assign(zipEntry, inputStream_.getNextEntry())) IsNot Nothing
                Dim entryName As String = zipEntry.getName()
                If zipEntry.isDirectory() Then
                Else
                    Dim entryFile As AbFile = AbFile.createAbFile(JR.str(path) & JR.str(entryName))
                    stringBuffer.delete(0, stringBuffer.length())
                    stringBuffer.append("ZipEntry Name: ")
                    stringBuffer.append(entryName)
                    stringBuffer.append(" isFile: ")
                    stringBuffer.appendboolean(entryFile.isFile())
                    stringBuffer.append(" isDirectory: ")
                    stringBuffer.appendboolean(entryFile.isDirectory())
                    stringBuffer.append(" getParent: ")
                    stringBuffer.append(entryFile.getParent())
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "unzip")
                    Dim dataOutputStream_ As AbDataOutputStream = DataOutputStreamFactory.getInstance().getInstanceForAbFile(entryFile)
                    fileUtil_.write(inputStream_, dataOutputStream_, buffer)
                End If
                inputStream_.closeEntry()
            jcontinue2:
            Loop
            jbreak2:
        Finally
            StreamUtil.getInstance().close(inputStream_)
        End Try
        End Sub
    End Class

End Namespace

