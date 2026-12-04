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
        Public f_idGeneratorEntity As IdGeneratorEntity
        Public f_name As String
        Public Const f_EXT As String = ".unq"

        Private Sub jfields_UniqueIdGenerator()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_UniqueIdGenerator()
        Me.f_idGeneratorEntity = CType(IdGeneratorEntityFactory.getInstance(), IdGeneratorEntity)
        End Sub
    

        Public Overridable Overloads Sub initialize(ByVal value As Integer)
        Try
            Dim vector_ As BasicArrayList = New BasicArrayListD()
            vector_.add(Me.f_name)
            vector_.add(JString.toString(JLong.valueOf(value)))
            Me.f_idGeneratorEntity.insert(vector_)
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
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Function getNext() As String
        Try
            Dim idLong As Object = Me.f_idGeneratorEntity.[get](Me.f_name)
            Dim newValue As Object = JLong.valueOf(JR.longValue(idLong) + 1)
            Me.f_idGeneratorEntity.update(Me.f_name, newValue)
            Return JR.toString(idLong)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_IDLOGGING) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "getNext", e)
            End If
            Return "Error"
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_IdGeneratorInterface_getNext_1() As String Implements IdGeneratorInterface.getNext
            Return Me.getNext()
        End Function
    End Class

End Namespace

