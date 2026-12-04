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
' III
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class MetaValidation
        Inherits Validation
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_label As String
        Public f_name As String
        Public f_httpEquiv As String
        Public f_content As String

        Private Sub jfields_MetaValidation()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal htmlMetaAttributeData_ As HtmlMetaAttributeData, ByVal label As String, ByVal attributeValue As String, ByVal contentValue As String)
            Me.jfields_MetaValidation()
        Me.f_label = label
        If JR.equals(htmlMetaAttributeData_, HtmlMetaAttributeDataFactory.getInstance().f_HTTP_EQUIV) Then
            Me.f_httpEquiv = attributeValue
        ElseIf JR.equals(htmlMetaAttributeData_, HtmlMetaAttributeDataFactory.getInstance().f_NAME) Then
            Me.f_name = attributeValue
        End If
        Me.f_content = contentValue
        End Sub
    

        Public Sub New(ByVal document_ As Document)
            Me.jfields_MetaValidation()
        Throw JR.toThrow(New JException(CommonStrings.getInstance().f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overloads Overrides Function isValid() As Object
        Try
            Dim valid As Object = True
            Return valid
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put("Failed to validate form", Me, Me.f_commonStrings.f_IS_VALID, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function validationInfo() As String
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            Return JR.toString(stringBuffer)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put("Failed to generate validation error info", Me, "validationInfo()", e)
            End If
            Return "Error Validating Form"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overloads Overrides Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        Dim htmlMetaAttributeDataFactory_ As HtmlMetaAttributeDataFactory = HtmlMetaAttributeDataFactory.getInstance()
        hashMap.put(JString.toString(HtmlMetaData.getInstance().f_LABEL), Me.f_label)
        hashMap.put(JR.toString(htmlMetaAttributeDataFactory_.f_NAME), Me.f_name)
        hashMap.put(JR.toString(htmlMetaAttributeDataFactory_.f_HTTP_EQUIV), Me.f_httpEquiv)
        hashMap.put(JR.toString(htmlMetaAttributeDataFactory_.f_CONTENT), Me.f_content)
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = ModDomHelper.createNameValueNodes(document_, JR.toString(HtmlMetaData.getInstance().f_NAME), Me.toHashMap())
        Return node_
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

