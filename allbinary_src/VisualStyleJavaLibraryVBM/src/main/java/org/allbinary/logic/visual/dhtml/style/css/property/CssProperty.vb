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

    Public Class CssProperty
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_propertyName As String
        Public f_cssPropertyValues As CssPropertyValues

        Private Sub jfields_CssProperty()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal name As String)
            Me.jfields_CssProperty()
        Me.f_propertyName = name
        Me.f_cssPropertyValues = New CssPropertyValues()
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            Me.jfields_CssProperty()
        Dim propertyNode As Node = DomSearchHelper.getNode(DomData.f_VALUE, node_.getChildNodes())
        Me.f_propertyName = DomNodeHelper.getTextNodeValue(propertyNode)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_STYLE) Then
            Me.f_logUtil.putF("Name: " & JR.str(Me.getName()), Me, "CssProperty()")
        End If
        Dim propertyValuesNode As Node = DomSearchHelper.getNode(CssPropertyData.getInstance().f_VALUES, node_.getChildNodes())
        Me.f_cssPropertyValues = New CssPropertyValues(propertyValuesNode)
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_propertyName
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(CssPropertyData.getInstance().f_NAME, Me.f_propertyName)
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim hashMap As HashMap = Me.toHashMap()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("CssView HashMap: " & JR.str(JR.toString(hashMap)), Me, "toXmlNode()")
        End If
        Dim node_ As Node = ModDomHelper.createNameValueNodes(document_, CssPropertyData.getInstance().f_NAME, Me.f_propertyName)
        node_.appendChild(Me.f_cssPropertyValues.toXmlNode(document_))
        Return node_
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

