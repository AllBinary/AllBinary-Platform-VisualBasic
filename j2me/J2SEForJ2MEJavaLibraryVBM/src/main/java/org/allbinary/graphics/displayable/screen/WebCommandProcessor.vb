' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2022 AllBinary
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

    Public Class WebCommandProcessor
        Public f_logUtil As LogUtil
        Public f_aboutCommandProcessor As AboutCommandProcessor
        Public f_list As BasicArrayList
        Public Shared f_instance As WebCommandProcessor

        Shared Sub New()
            WebCommandProcessor.f_instance = New WebCommandProcessor()
        End Sub

        Public Sub New()
            Me.jfields_WebCommandProcessor()
        End Sub

        Private Sub jfields_WebCommandProcessor()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_aboutCommandProcessor = AboutCommandProcessor.getInstance()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As WebCommandProcessor
        Return WebCommandProcessor.f_instance
        End Function
    

        Public Overridable Overloads Sub process(ByVal midletCommandListener As CommandListener, ByVal command_ As Command, ByVal canvas_ As Canvas)
        Try
            If Desktop.isDesktopSupported() AndAlso Desktop.getDesktop().isSupported(Desktop.f_Action.f_BROWSE) Then
                Desktop.getDesktop().browse(New URI(CType(Me.f_list.removeAt(0), String)))
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_PROCESS, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

