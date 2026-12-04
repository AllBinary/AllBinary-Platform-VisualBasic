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

    Public Class TitleView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_title As String
        Public Const f_NAME As String = "None"

        Private Sub jfields_TitleView()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_TitleView()
        Me.f_title = TitleView.f_NAME
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            Me.jfields_TitleView()
        Dim titleTextNode As Node = DomSearchHelper.getNode(TitleData.getInstance().f_TEXT, node_.getChildNodes())
        Dim valueNode As Node = DomSearchHelper.getNode(DomData.f_VALUE, titleTextNode.getChildNodes())
        Me.f_title = DomNodeHelper.getTextNodeValue(valueNode)
        If StringValidationUtil.getInstance().isEmpty(Me.f_title) Then
            Me.f_title = TitleView.f_NAME
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Title: " & JR.str(Me.getTitle()), Me, "Consructor()")
        End If
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            Me.jfields_TitleView()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("HashMap: " & JR.str(JR.toString(hashMap)), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Me.getFormData(hashMap)
        End Sub
    

        Public Overridable Overloads Function getTitle() As String
        Return Me.f_title
        End Function
    

        Public Overridable Overloads Sub getFormData(ByVal hashMap As HashMap)
        Me.f_title = CType(hashMap.[get](TitleData.getInstance().f_TEXT), String)
        If StringValidationUtil.getInstance().isEmpty(Me.f_title) Then
            Me.f_title = TitleView.f_NAME
        End If
        End Sub
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(TitleData.getInstance().f_TEXT, Me.getTitle())
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim hashMap As HashMap = Me.toHashMap()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("TitleView HashMap: " & JR.str(JR.toString(hashMap)), Me, "toXmlNode()")
        End If
        Return ModDomHelper.createNameValueNodes(document_, TitleData.getInstance().f_NAME, hashMap)
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

