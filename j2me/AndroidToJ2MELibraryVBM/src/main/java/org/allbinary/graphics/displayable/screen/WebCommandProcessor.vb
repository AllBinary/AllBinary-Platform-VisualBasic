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
        Public f_WEB_VIEW_ACTIVITY As String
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
            Me.f_WEB_VIEW_ACTIVITY = "org.allbinary.android.activity.WebViewActivity"
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As WebCommandProcessor
        Return WebCommandProcessor.f_instance
        End Function
    

        Public Overridable Overloads Sub process(ByVal midletCommandListener As CommandListener, ByVal command_ As Command, ByVal canvas_ As Canvas)
        Try
            Dim context As Context = CType(Me.f_aboutCommandProcessor.getContext(), Context)
            Dim intent As Intent = New Intent(context, TsUtil.getInstance().getClassClassLoader(Me).loadClass(Me.f_WEB_VIEW_ACTIVITY))
            intent.putExtra(Me.f_aboutCommandProcessor.f_URL, CType(Me.f_list.removeAt(0), String))
            intent.setFlags(Intent.f_FLAG_ACTIVITY_NEW_TASK)
            context.startActivity(intent)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JClassNotFoundException Then
                Dim e As JClassNotFoundException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "process", e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

