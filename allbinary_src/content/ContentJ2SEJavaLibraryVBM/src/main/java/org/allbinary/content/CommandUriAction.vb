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

    Public Class CommandUriAction
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_hashtable As ABHashtable
        Public Shared f_instance As CommandUriAction

        Shared Sub New()
            CommandUriAction.f_instance = New CommandUriAction()
        End Sub

        Public Sub New()
            Me.jfields_CommandUriAction()
        End Sub

        Private Sub jfields_CommandUriAction()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_hashtable = StdUtil.getInstance().createHashtable()
        End Sub
    

        Public Shared Overloads Function getInstance() As CommandUriAction
        Return CommandUriAction.f_instance
        End Function
    

        Public Overridable Overloads Sub add(ByVal command_ As Command, ByVal url As String)
        Me.f_hashtable.put(command_, url)
        End Sub
    

        Public Overridable Overloads Sub process(ByVal command_ As Command)
        Try
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_PROCESS, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getIntent(ByVal command_ As Command) As Intent
        Dim url As String = CType(Me.f_hashtable.[get](command_), String)
        Return Me.f_intent
        End Function
    End Class

End Namespace

