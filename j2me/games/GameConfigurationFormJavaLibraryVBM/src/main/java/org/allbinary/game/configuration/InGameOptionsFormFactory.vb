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

    Public Class InGameOptionsFormFactory
        Public f_logUtil As LogUtil
        Public f_SINGLETON As CommandForm
        Public Shared f_instance As Object

        Shared Sub New()
            InGameOptionsFormFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Public Sub New()
            Me.jfields_InGameOptionsFormFactory()
        End Sub

        Private Sub jfields_InGameOptionsFormFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_SINGLETON = CommandForm.getNullCommandForm()
        End Sub
    

        Public Shared Overloads Function getInstance() As InGameOptionsFormFactory
        If JR.same(InGameOptionsFormFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            InGameOptionsFormFactory.f_instance = New InGameOptionsFormFactory()
        End If
        Return CType(InGameOptionsFormFactory.f_instance, InGameOptionsFormFactory)
        End Function
    

        Public Overridable Overloads Sub init(ByVal commandListener_ As CommandListener, ByVal initInterface_ As Init, ByVal title As String, ByVal backgrounBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
        Try
            If JR.same(Me.f_SINGLETON, CommandForm.getNullCommandForm()) Then
                initInterface_.init()
                Me.f_SINGLETON = New InGameOptionsForm(commandListener_, title, backgrounBasicColor, foregroundBasicColor)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_INIT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function [get]() As CommandForm
        Return Me.f_SINGLETON
        End Function
    End Class

End Namespace

