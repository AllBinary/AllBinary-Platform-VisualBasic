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

    Public Class KeySpecFactory
        Public f_DES As String
        Public f_DESEDE As String
        Public f_BLOWFISH As String
        Public Shared f_instance As KeySpecFactory

        Shared Sub New()
            KeySpecFactory.f_instance = New KeySpecFactory()
        End Sub

        Private Sub jfields_KeySpecFactory()
            Me.f_DES = "DES"
            Me.f_DESEDE = "DESede"
            Me.f_BLOWFISH = "Blowfish"
        End Sub
    

        Public Shared Overloads Function getInstance() As KeySpecFactory
        Return KeySpecFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_KeySpecFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal algorithm As String, ByVal keyData As SByte()) As KeySpec
        Try
            Dim tsUtil_ As TsUtil = TsUtil.getInstance()
            If tsUtil_.compareTo(algorithm, Me.f_DES) = 0 Then
                Return New DESKeySpec(keyData)
            ElseIf tsUtil_.compareTo(algorithm, Me.f_DESEDE) = 0 Then
                Return New DESedeKeySpec(keyData)
            Else
                Throw JR.toThrow(New JRuntimeException())
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.putOE(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_GET_INSTANCE, e)
            Throw JR.toThrow(New JRuntimeException())
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

