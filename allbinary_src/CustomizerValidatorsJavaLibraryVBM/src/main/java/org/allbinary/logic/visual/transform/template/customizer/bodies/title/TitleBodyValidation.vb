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
' legally bound to the AllBinary Open License Version 1 leIIgal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class TitleBodyValidation
        Inherits Validation
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_body As String
        Public f_titleValidation As TitleNotRequiredValidation

        Private Sub jfields_TitleBodyValidation()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_TitleBodyValidation()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Me.f_body = stringUtil_.f_EMPTY_STRING
        Me.f_titleValidation = New TitleNotRequiredValidation()
        End Sub
    

        Public Sub New(ByVal document_ As Document)
            Me.jfields_TitleBodyValidation()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_CONSTRUCTOR, Me, "Constructor(document)")
        End If
        Dim nodeList As NodeList = document_.getElementsByTagName(BodyData.getInstance().f_NAME)
        If True Then
        Dim index As Integer = 0
        Do While index < nodeList.getLength()
            Dim aBodyNode As Node = nodeList.item(index)
            Dim aBodyValueNode As Node = DomSearchHelper.getNode(DomData.f_VALUE, aBodyNode.getChildNodes())
            Me.f_body = DomNodeHelper.getTextNodeValue(aBodyValueNode)
            Dim titleNode As Node = DomSearchHelper.getNode(TitleData.getInstance().f_NAME, aBodyNode.getChildNodes())
            Me.f_titleValidation = New TitleNotRequiredValidation(titleNode)
            If index > 1 Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("To Many Body Nodes", Me, Me.f_commonStrings.f_CONSTRUCTOR)
                End If
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            Me.jfields_TitleBodyValidation()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "Constructor(hashmap)")
        End If
        Me.getFormData(hashMap)
        End Sub
    

        Public Overridable Overloads Sub getFormData(ByVal hashMap As HashMap)
        Me.f_body = CType(hashMap.[get](BodyData.getInstance().f_NAME), String)
        Me.f_titleValidation = New TitleNotRequiredValidation(hashMap)
        End Sub
    

        Public Overloads Overrides Function isValid() As Object
        Try
            Dim isValid_ As Object = True
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("TitleBodyValidation", Me, Me.f_commonStrings.f_IS_VALID)
            End If
            If Not (StringValidationUtil.getInstance().isValidNotRequired(Me.f_body, BodyData.getInstance().f_MIN, AbSqlData.f_MAXBLOB)) Then
                isValid_ = False
            End If
            If Not (Me.f_titleValidation.isValid().booleanValue()) Then
                isValid_ = False
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("TitleBodyValidation: " & JR.str(isValid_), Me, Me.f_commonStrings.f_IS_VALID)
            End If
            Return isValid_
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
            If True Then
                stringBuffer.append("Error: Data submitted is < ")
                stringBuffer.appendint(BodyData.getInstance().f_MIN)
                stringBuffer.append(" or > ")
                stringBuffer.appendint(AbSqlData.f_MAXBLOB)
            End If
            Return JR.toString(stringBuffer)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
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
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Title Body: " & JR.str(Me.f_body), Me, "toXmlNode(document)")
        End If
        Dim node_ As Node = ModDomHelper.createNameValueNodes(document_, BodyData.getInstance().f_NAME, Me.f_body)
        node_.appendChild(Me.f_titleValidation.toXmlNode(document_))
        Return node_
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

