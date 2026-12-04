' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class FileItemUtil
        Public f_logUtil As LogUtil
        Public f_DEFAULT_CHARSET As String
        Public Shared f_instance As FileItemUtil

        Shared Sub New()
            FileItemUtil.f_instance = New FileItemUtil()
        End Sub

        Public Sub New()
            Me.jfields_FileItemUtil()
        End Sub

        Private Sub jfields_FileItemUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_DEFAULT_CHARSET = "ISO-8859-1"
        End Sub
    

        Public Shared Overloads Function getInstance() As FileItemUtil
        Return FileItemUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getString(ByVal byteArray As SByte()) As String
        Return JString.newString(byteArray, Me.f_DEFAULT_CHARSET)
        End Function
    

        Public Overridable Overloads Function getString(ByVal fileItem As FileItemStream) As String
        Return JString.newString(Me.getBytes(fileItem), Me.f_DEFAULT_CHARSET)
        End Function
    

        Public Overridable Overloads Function getBytes(ByVal fileItem As FileItemStream) As SByte()
        Dim streamUtil_ As StreamUtil = StreamUtil.getInstance()
        Dim inputStream_ As InputStream = Nothing
        Dim outputStream_ As ByteArrayOutputStream = Nothing
        Try
            inputStream_ = fileItem.openStream()
            outputStream_ = New ByteArrayOutputStream()
            If fileItem.isFormField() Then
                Me.f_logUtil.putF("FileItemStream FieldName: " & JR.str(fileItem.getFieldName()), Me, "write()")
            Else
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Uploaded File FieldName: ")
                stringBuffer.append(fileItem.getFieldName())
                stringBuffer.append(" name = ")
                stringBuffer.append(fileItem.getName())
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "write()")
            End If
            outputStream_ = CType(streamUtil_.[get](inputStream_, outputStream_, New SByte((16384) - 1) {}), ByteArrayOutputStream)
            Return outputStream_.toByteArray()
        Finally
            streamUtil_.close(outputStream_)
            streamUtil_.close(inputStream_)
        End Try
        End Function
    

        Public Overridable Overloads Sub write(ByVal fileItem As FileItem, ByVal file_ As AbFile)
        fileItem.write(AbFileNativeUtil.[get](file_))
        End Sub
    End Class

End Namespace

