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

    Public Class GenericBodyCustomizerView
        Inherits HttpStoreComponentView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_body As GenericBodyValidation
        Public Const f_NAME As String = "None"

        Private Sub jfields_GenericBodyCustomizerView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_GenericBodyCustomizerView()
        
        End Sub
    

        Public Overridable Overloads Sub addDomNodeInterfaces()
        Me.addDomNodeInterface(CType(Me.f_body, DomNodeInterface))
        Me.addDomNodeInterface(CType(Me, DomNodeInterface))
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim pageName As String = TransformTemplateCustomizerUtil.getInstance().getPageNameHack(Me.getTransformInfoInterface().getName(), Me.getWeblisketSession().getStoreName())
        If StringValidationUtil.getInstance().isEmpty(pageName) Then
            pageName = GenericBodyCustomizerView.f_NAME
        End If
        Return ModDomHelper.createNameValueNodes(document_, PageData.getInstance().f_NAME, pageName)
        End Function
    

        Public Overloads Overrides Function view() As String
        Try
            Me.addDomNodeInterfaces()
            Dim success As String = XmlDocumentHelper.toString(Me.getDoc())
            Dim result As String = New StoreTransformer(Me.f_abeClientInformation, Me.getTransformInfoInterface()).translate(success)
            Return StringEscapeUtils.unescapeHtml3(result)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "view()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

