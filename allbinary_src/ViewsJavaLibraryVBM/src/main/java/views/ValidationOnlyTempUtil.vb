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

    Public Class ValidationOnlyTempUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As ValidationOnlyTempUtil

        Shared Sub New()
            ValidationOnlyTempUtil.f_instance = New ValidationOnlyTempUtil()
        End Sub

        Private Sub jfields_ValidationOnlyTempUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ValidationOnlyTempUtil
        Return ValidationOnlyTempUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ValidationOnlyTempUtil()
        End Sub
    

        Public Overridable Overloads Function view(ByVal validationComponentInterface_ As ValidationComponentInterface) As String
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("View Name: " & JR.str(validationComponentInterface_.getTransformInfoInterface().getName()), Me, "view()")
            End If
            Return StringUtil.getInstance().f_EMPTY_STRING
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "view()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

