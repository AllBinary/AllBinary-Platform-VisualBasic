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

    Public Class DatabaseEncoder
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function encode(ByVal value As SByte()) As String
        Try
            Dim array As SByte() = value
            Dim stringBuffer As StringMaker = New StringMaker()
            If True Then
            Dim index As Integer = 0
            Do While index < array.Length
                stringBuffer.append(JR.toString(JR.boxByte(array(index))))
                If index < (array.Length - 1) Then
                    stringBuffer.append(CommonSeps.getInstance().f_SPACE)
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Return JR.toString(stringBuffer)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.putOE(commonStrings_.f_EXCEPTION, "DatabaseEncoder", "decode", e)
            Return StringUtil.getInstance().f_EMPTY_STRING
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Function decode(ByVal value As String) As SByte()
        Try
            Dim tokenizer_ As Tokenizer = New Tokenizer(CommonSeps.getInstance().f_SPACE)
            Dim vector As BasicArrayList = tokenizer_.getTokensFromString(value, New BasicArrayListD())
            Dim size As Integer = vector.size()
            Dim decode_ As SByte() = New SByte((size) - 1) {}
            Dim byteOfData As String = Nothing
            If True Then
            Dim index As Integer = 0
            Do While index < size
                byteOfData = CType(vector.f_objectArray(index), String)
                decode_(index) = JByte.parseByte(byteOfData)
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
            Return decode_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.putSE(commonStrings_.f_EXCEPTION, "DatabaseEncoder", "decode", e)
            Return NullUtil.getInstance().f_NULL_BYTE_ARRAY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

