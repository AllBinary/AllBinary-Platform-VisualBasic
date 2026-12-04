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

    Public Class CssPropertyValues
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_propertyValueVector As BasicArrayList

        Private Sub jfields_CssPropertyValues()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_CssPropertyValues()
        Me.f_propertyValueVector = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            Me.jfields_CssPropertyValues()
        Dim indexPropertyValueHashMap As HashMap = StdUtil.getInstance().createHashMap()
        Me.f_propertyValueVector = New BasicArrayListD()
        Dim cssPropertyNodeVector As BasicArrayList = DomSearchHelper.getAllNodes(CssPropertyValueData.getInstance().f_NAME, node_.getChildNodes())
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_STYLE) Then
            Me.f_logUtil.putF("Number Of Properties: " & JR.str(cssPropertyNodeVector.size()), Me, "CssProperties()")
        End If
        Dim size As Integer = cssPropertyNodeVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim cssPropertyValueNode As Node = CType(cssPropertyNodeVector.[get](index), Node)
            Dim valueNode As Node = DomSearchHelper.getNode(DomData.f_VALUE, cssPropertyValueNode.getChildNodes())
            Dim propertyValue As String = DomNodeHelper.getTextNodeValue(valueNode)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_STYLE) Then
                Me.f_logUtil.putF("Property Value: " & JR.str(propertyValue), Me, "CssProperties()")
            End If
            Dim indexNode As Node = DomSearchHelper.getNode(DomData.f_INDEX, cssPropertyValueNode.getChildNodes())
            Dim indexValue As String = DomNodeHelper.getTextNodeValue(indexNode)
            indexPropertyValueHashMap.put(indexValue, propertyValue)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim size2 As Integer = indexPropertyValueHashMap.keySet().size()
        If True Then
        Dim index As Integer = 0
        Do While index < size2
            Dim indexInt As Object = JR.boxInteger(index)
            Dim propertyValue As String = CType(indexPropertyValueHashMap.[get](JR.toString(indexInt)), String)
            Me.f_propertyValueVector.add(propertyValue)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim cssPropertyValueData_ As CssPropertyValueData = CssPropertyValueData.getInstance()
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim size As Integer = Me.f_propertyValueVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim value As String = CType(Me.f_propertyValueVector.[get](index), String)
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append(cssPropertyValueData_.f_NAME)
            stringBuffer.append(commonSeps_.f_BRACKET_OPEN)
            stringBuffer.appendint(index)
            stringBuffer.append(commonSeps_.f_BRACKET_CLOSE)
            hashMap.put(JR.toString(stringBuffer), value)
            index += 1
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Dim hashMap As HashMap = Me.toHashMap()
            Me.f_logUtil.putF("CssPropertyValues HashMap: " & JR.str(JR.toString(hashMap)), Me, "toXmlNode()")
        End If
        Return ModDomHelper.createNameValueIndexNodes(document_, CssPropertyData.getInstance().f_VALUES, CssPropertyValueData.getInstance().f_NAME, Me.f_propertyValueVector)
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

