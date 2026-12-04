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

    Public Class TextItemUserIdentifierVisitor
        Inherits Visitor
        Public f_logUtil As LogUtil

        Private Sub jfields_TextItemUserIdentifierVisitor()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_TextItemUserIdentifierVisitor()
        End Sub
    

        Public Overloads Overrides Function visit(ByVal anyType As Object) As Object
        Dim value As String = CType(anyType, String)
        If JString.length(value) < 2 Then
            Dim charValue As Char = JString.charAt(value, 0)
            Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
            If stringValidationUtil_.isNumber(value) Then
                Return BooleanFactory.getInstance().f_TRUE
            ElseIf Me.isLetter(charValue) Then
                Return BooleanFactory.getInstance().f_TRUE
            Else
                Try
                    TextNotificationUtil.getInstance().fireError("Only Letters & Numbers Allowed")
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
                Return BooleanFactory.getInstance().f_FALSE
            End If
        Else
            Return BooleanFactory.getInstance().f_FALSE
        End If
        End Function
    

        Public Overridable Overloads Function isLetter(ByVal charValue As Char) As Boolean
        Dim value As Integer = CInt(AscW(charValue))
        Return ((value > 64) AndAlso (value < 91)) OrElse ((value > 96) AndAlso (value < 123))
        End Function
    End Class

End Namespace

