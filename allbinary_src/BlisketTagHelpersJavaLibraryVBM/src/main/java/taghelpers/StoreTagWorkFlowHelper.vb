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

    Public Class StoreTagWorkFlowHelper
        Inherits TagHelper
        Public f_logUtil As LogUtil
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_storeWorkFlowInterface As StoreWorkFlowInterface

        Private Sub jfields_StoreTagWorkFlowHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_abeClientInformation = ServiceClientInformationInterfaceFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_StoreTagWorkFlowHelper()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
            Me.f_logUtil.putF("Properties: " & JR.str(JR.toString(hashMap)), Me, "StoreTagWorkFlowHelper()")
        End If
        Me.f_storeWorkFlowInterface = StoreTagWorkFlowFactory.getInstance().getInstance(Me.f_abeClientInformation, hashMap, pageContext)
        End Sub
    

        Public Overridable Overloads Function process() As Object
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                Me.f_logUtil.putF("Process", Me, Me.f_commonStrings.f_PROCESS)
            End If
            Return Me.f_storeWorkFlowInterface.process()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to process workflow: "
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "view()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

