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

    Public Class LastKeyAIVisitor
        Inherits Visitor
        Public f_logUtil As LogUtil
        Public f_TRUE As Object

        Private Sub jfields_LastKeyAIVisitor()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_TRUE = BooleanFactory.getInstance().f_TRUE
        End Sub
    

        Public Sub New()
            Me.jfields_LastKeyAIVisitor()
        End Sub
    

        Public Overloads Overrides Function visit(ByVal anyType As Object) As Object
        Try
            Dim basicAI_ As BasicAI = CType(anyType, BasicAI)
            Dim key As Integer = basicAI_.getLastKey()
            If key <> (-1) Then
                basicAI_.processKeyAI(key)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_VISIT, e)
            Else
                Throw
            End If
        End Try
        Return Me.f_TRUE
        End Function
    End Class

End Namespace

