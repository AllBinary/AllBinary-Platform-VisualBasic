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

    Public Class AbFileItem
        Implements FileItem
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_name As String
        Public f_fieldName As String
        Public f_byteArray As SByte()

        Private Sub jfields_AbFileItem()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal name As String, ByVal fieldName As String, ByVal byteArray As SByte())
            Me.jfields_AbFileItem()
        Me.f_name = name
        Me.f_fieldName = fieldName
        Me.f_byteArray = byteArray
        End Sub
    

        Public Overridable Overloads Function getInputStream() As InputStream
        Throw JR.toThrow(New JIOException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Function getContentType() As String
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function isInMemory() As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function getSize() As Long
        Return Me.f_byteArray.Length
        End Function
    

        Public Overridable Overloads Function [get]() As SByte()
        Return Me.f_byteArray
        End Function
    

        Public Overridable Overloads Function getString(ByVal encoding As String) As String
        Return JString.newString(Me.f_byteArray, encoding)
        End Function
    

        Public Overridable Overloads Function getString() As String
        Try
            Return FileItemUtil.getInstance().getString(Me.f_byteArray)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getString", e)
            End If
            Return StringUtil.getInstance().f_EMPTY_STRING
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub write(ByVal file_ As File)
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Sub write(ByVal file_ As AbFile)
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Sub delete()
        ForcedLogUtil.log(Me.f_commonStrings.f_NOT_IMPLEMENTED, "delete()")
        End Sub
    

        Public Overridable Overloads Function getFieldName() As String
        Return Me.f_fieldName
        End Function
    

        Public Overridable Overloads Sub setFieldName(ByVal name As String)
        Me.f_fieldName = name
        End Sub
    

        Public Overridable Overloads Function isFormField() As Boolean
        If StringValidationUtil.getInstance().isEmpty(Me.f_fieldName) Then
            Return False
        Else
            Return True
        End If
        End Function
    

        Public Overridable Overloads Sub setFormField(ByVal state As Boolean)
        End Sub
    

        Public Overridable Overloads Function getOutputStream() As OutputStream
        Throw JR.toThrow(New JIOException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Function getHeaders() As FileItemHeaders
        Throw JR.toThrow(New JRuntimeException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Sub setHeaders(ByVal fih As FileItemHeaders)
        Throw JR.toThrow(New JRuntimeException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    End Class

End Namespace

