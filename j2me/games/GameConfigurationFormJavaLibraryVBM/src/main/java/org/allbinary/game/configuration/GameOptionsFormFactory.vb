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

    Public Class GameOptionsFormFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As GameOptionsFormFactory

        Shared Sub New()
            GameOptionsFormFactory.f_instance = New GameOptionsFormFactory()
        End Sub

        Private Sub jfields_GameOptionsFormFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_GameOptionsFormFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As GameOptionsFormFactory
        Return GameOptionsFormFactory.f_instance
        End Function
    

        Public Overridable Overloads Function init(ByVal commandListener As CommandListener, ByVal title As String, ByVal backgrounBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor) As CommandForm
        Try
            Return New GameOptionsForm(commandListener, title, backgrounBasicColor, foregroundBasicColor)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings.f_EXCEPTION, Me, commonStrings.f_INIT, e)
            Return CommandForm.getNullCommandForm()
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

