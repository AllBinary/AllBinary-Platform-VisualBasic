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

    Public Class UniqueIdGenerator
        Implements IdGeneratorInterface
        Public f_logUtil As LogUtil
        Public f_newFile As AbFile
        Public f_id As Long
        Public Const f_EXT As String = ".unq"

        Private Sub jfields_UniqueIdGenerator()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_id = 0
        End Sub
    

        Public Sub New()
            Me.jfields_UniqueIdGenerator()
        End Sub
    

        Public Overridable Overloads Sub initialize(ByVal value As Integer)
        Try
            Me.f_newFile.createNewFile()
            Dim idData As AbDataOutputStream = DataOutputStreamFactory.getInstance().getInstanceForAbFile(Me.f_newFile)
            idData.writeLong(value)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_IDLOGGING) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "initialize", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub setFile(ByVal filePathName As String, ByVal name As String)
        Me.f_newFile = AbFile.createAbFile(filePathName)
        End Sub
    

        Public Overridable Overloads Function getNext() As String
        Dim idData As AbDataInputStream = Nothing
        Dim idOutData As AbDataOutputStream = Nothing
        Try
            Dim idFile As AbFileInputStream = AbFileInputStream.createFromAbFile(Me.f_newFile)
            idData = New AbDataInputStream(idFile)
            Me.f_id = idData.readLong()
            Dim idOutFile As AbFileOutputStream = AbFileOutputStream.createFromAbFile(Me.f_newFile)
            idOutData = New AbDataOutputStream(idOutFile)
            idOutData.writeLong(Me.f_id + 1)
            Dim idLong As Object = JR.boxLong(Me.f_id)
            Return JR.toString(idLong)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_IDLOGGING) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "getNext", e)
            End If
            Return "Error"
            Else
                Throw
            End If
        Finally
            StreamUtil.getInstance().close(idData)
            StreamUtil.getInstance().close(idOutData)
        End Try
        End Function

        Private Function jimpl_IdGeneratorInterface_getNext_1() As String Implements IdGeneratorInterface.getNext
            Return Me.getNext()
        End Function
    End Class

End Namespace

