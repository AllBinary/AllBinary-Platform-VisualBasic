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

    Public Class CssElementView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_TITLE_u5 As String
        Public f_DESCRIPTION_u11 As String
        Public f_value As String
        Public f_title_u0 As String
        Public f_description_u0 As String
        Public f_cssElementVector As BasicArrayList
        Public f_cssPropertyVector As BasicArrayList

        Private Sub jfields_CssElementView()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_TITLE_u5 = "title"
            Me.f_DESCRIPTION_u11 = "description"
        End Sub
    

        Public Sub New()
            Me.jfields_CssElementView()
        Me.f_cssPropertyVector = New BasicArrayListD()
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Me.f_title_u0 = stringUtil_.f_EMPTY_STRING
        Me.f_description_u0 = stringUtil_.f_EMPTY_STRING
        Me.f_value = stringUtil_.f_EMPTY_STRING
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            Me.jfields_CssElementView()
        Try
            Dim valueNode As Node = DomSearchHelper.getNode(DomData.f_VALUE, node_.getChildNodes())
            Me.f_value = DomNodeHelper.getTextNodeValue(valueNode)
            Dim titleValueNode As Node = DomSearchHelper.getNodeNoThrow(Me.f_TITLE_u5, node_.getChildNodes())
            If titleValueNode IsNot Nothing Then
                Me.f_title_u0 = DomNodeHelper.getTextNodeValue(titleValueNode)
            Else
                Dim stringUtil_ As StringUtil = StringUtil.getInstance()
                Me.f_title_u0 = stringUtil_.f_EMPTY_STRING
            End If
            Dim descriptionValueNode As Node = DomSearchHelper.getNodeNoThrow(Me.f_DESCRIPTION_u11, node_.getChildNodes())
            If descriptionValueNode IsNot Nothing Then
                Me.f_description_u0 = DomNodeHelper.getTextNodeValue(descriptionValueNode)
            Else
                Me.f_description_u0 = StringUtil.getInstance().f_EMPTY_STRING
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF(JR.toString(New StringMaker().append("Value: ").append(Me.f_value).append(("" & ChrW(10) & "Title: ")).append(Me.f_title_u0).append(("" & ChrW(10) & "Description: ")).append(Me.f_description_u0)), Me, Me.f_commonStrings.f_CONSTRUCTOR)
            End If
            Dim cssElementStyleNodeVector As BasicArrayList = DomSearchHelper.getAllNodes(CssElementData.getInstance().f_NAME, node_.getChildNodes())
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Child Css Elements: " & JR.str(cssElementStyleNodeVector.size()), Me, "CssElementView()")
            End If
            Me.f_cssElementVector = CssElementsValidationFactory.getInstance(cssElementStyleNodeVector)
            Dim nodeList As NodeList = node_.getChildNodes()
            Me.f_cssPropertyVector = CssPropertiesValidationFactory.getInstance(nodeList)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put(JR.toString(New StringMaker().append("Value: ").append(Me.f_value).append(("" & ChrW(10) & "Title: ")).append(Me.f_title_u0).append(("" & ChrW(10) & "Description: ")).append(Me.f_description_u0)), Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            End If
            Throw JR.toThrow(New JException("CssElementView"))
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getValue() As String
        Return Me.f_value
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(DomData.f_VALUE, Me.f_value)
        hashMap.put(Me.f_TITLE_u5, Me.f_title_u0)
        hashMap.put(Me.f_DESCRIPTION_u11, Me.f_description_u0)
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim hashMap As HashMap = Me.toHashMap()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("CssView HashMap: " & JR.str(JR.toString(hashMap)), Me, "toXmlNode")
        End If
        Dim node_ As Node = ModDomHelper.createNodeWithValueNodes(document_, CssElementData.getInstance().f_NAME, hashMap)
        Dim size As Integer = Me.f_cssPropertyVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim cssPropertyDomNodeInterface As DomNodeInterface = CType(Me.f_cssPropertyVector.[get](index), DomNodeInterface)
            node_.appendChild(cssPropertyDomNodeInterface.toXmlNode(document_))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim size2 As Integer = Me.f_cssElementVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size2
            Dim cssElementDomNodeInterface As DomNodeInterface = CType(Me.f_cssElementVector.[get](index), DomNodeInterface)
            node_.appendChild(cssElementDomNodeInterface.toXmlNode(document_))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return node_
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

