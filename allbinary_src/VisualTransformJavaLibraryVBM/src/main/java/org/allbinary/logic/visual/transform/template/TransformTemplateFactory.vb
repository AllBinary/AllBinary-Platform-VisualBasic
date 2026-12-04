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

    Public Class TransformTemplateFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As TransformTemplateFactory

        Shared Sub New()
            TransformTemplateFactory.f_instance = New TransformTemplateFactory()
        End Sub

        Private Sub jfields_TransformTemplateFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As TransformTemplateFactory
        Return TransformTemplateFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TransformTemplateFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal templateName As String, ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext) As TransformTemplateInterface
        Try
            Dim transformInfoEntity_ As TransformInfoEntity = TransformInfoEntityBuilder.getInstance()
            Dim transformInfoInterface_ As TransformInfoInterface = transformInfoEntity_.[get](templateName, propertiesHashMap, pageContext)
            Return CType(TransformInfoObjectFactory.getInstance().getInstance(abeClientInformation, transformInfoInterface_), TransformTemplateInterface)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed To Get Instance"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Me.f_logUtil.put(JR.str([error]) & JR.str(templateName) & "->TemplateFactory", Me, "getInstance(viewName, HashMap, PageContext)", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

