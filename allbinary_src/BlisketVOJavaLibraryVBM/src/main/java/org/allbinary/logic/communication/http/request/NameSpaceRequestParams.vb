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

    Public Class NameSpaceRequestParams
        Inherits RequestParams
        Public f_logUtil As LogUtil

        Private Sub jfields_NameSpaceRequestParams()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            MyBase.New()
            Me.jfields_NameSpaceRequestParams()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            Me.f_logUtil.putF("Constructing empty", Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Sub New(ByVal httpServletRequest As HttpServletRequest)
            MyBase.New(httpServletRequest)
            Me.jfields_NameSpaceRequestParams()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            Me.f_logUtil.putF("Constructing from HttpServletRequest", Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Sub New(ByVal pageContext As PageContext)
            MyBase.New(pageContext)
            Me.jfields_NameSpaceRequestParams()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            Me.f_logUtil.putF("Constructing from PageContext", Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Overloads Function createPackageNode(ByVal document_ As Document, ByVal packageName As String, ByVal packagePropertiesHashMap As HashMap) As Node
        Dim node_ As Node = document_.createElement(packageName)
        Dim propertyKeySet As [Set] = packagePropertiesHashMap.keySet()
        Dim propertyKeySetArray As Object() = propertyKeySet.toArray()
        Dim size As Integer = propertyKeySetArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim propertyName As String = CType(propertyKeySetArray(index), String)
            Dim propertyValue As String = CType(packagePropertiesHashMap.[get](propertyName), String)
            Dim propertyNode As Node = ModDomHelper.createTextNode(document_, propertyName, propertyValue)
            node_.appendChild(propertyNode)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return node_
        End Function
    

        Public Overloads Function createPackageMultiNode(ByVal document_ As Document, ByVal nameSpaceRequestParam_ As NameSpaceRequestParam, ByVal packageName As String, ByVal packagePropertiesHashMap As HashMap) As Node
        Dim beginIndex As Integer = JString.indexOf(packageName, "["c)
        Dim indexValue As String = JString.substring(packageName, beginIndex + 1, JString.length(packageName) - 1)
        Dim multiElementPackage As String = JString.substring(packageName, 0, beginIndex)
        Dim selectedValue As String = nameSpaceRequestParam_.getValue()
        Dim propertyValue As String = CType(packagePropertiesHashMap.[get](DomData.f_VALUE), String)
        If JString.compareTo(propertyValue, NameSpaceRequestParamData.f_VALUE) <> 0 Then
            selectedValue = propertyValue
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            Me.f_logUtil.putF(JR.str(("" & ChrW(10) & "Appending Multinode Element: ")) & JR.str(multiElementPackage) & "[" & JR.str(indexValue) & "] " & JR.str(selectedValue), Me, "createPackageMultiNode")
        End If
        Dim nextNode As Node = ModDomHelper.createNameValueNodes(document_, multiElementPackage, selectedValue)
        Dim indexNode As Node = ModDomHelper.createTextNode(document_, DomData.f_INDEX, indexValue)
        nextNode.appendChild(indexNode)
        Return nextNode
        End Function
    

        Public Overloads Function getRootNode(ByVal rootElementPackage As String, ByVal packagePropertiesHashMap As HashMap, ByVal document_ As Document) As Node
        Dim rootNode As Node = DomSearchHelper.getNodeNoThrow(rootElementPackage, document_.getChildNodes())
        If rootNode Is Nothing Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                Me.f_logUtil.putF(JR.str(("" & ChrW(10) & "Appending Document Root: ")) & JR.str(("" & ChrW(10) & "ElementName: ")) & JR.str(rootElementPackage) & JR.str(("" & ChrW(10) & "Properties: ")) & JR.str(JR.toString(packagePropertiesHashMap)), Me, "getRootNode")
            End If
            Dim node_ As Node = Me.createPackageNode(document_, rootElementPackage, packagePropertiesHashMap)
            document_.appendChild(node_)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                Me.f_logUtil.putF(JR.str(("" & ChrW(10) & "Appended Document Created: ")) & JR.str(XmlDocumentHelper.toString(document_)), Me, "getRootNode")
            End If
            Return node_
        Else
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                Me.f_logUtil.putF(("" & ChrW(10) & "Using Existing Root Node"), Me, "getRootNode")
            End If
            Return rootNode
        End If
        End Function
    

        Public Overloads Function addNewProperties(ByVal document_ As Document, ByVal node_ As Node, ByVal nextPackagePropertiesHashMap As HashMap) As Node
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(("" & ChrW(10) & "Adding Any New Properties: ")).append(JR.toString(nextPackagePropertiesHashMap)).append(("" & ChrW(10) & "to node: ")).append(node_.getNodeName())), Me, "addNewProperties")
        End If
        Dim propertyNameSet As [Set] = nextPackagePropertiesHashMap.keySet()
        Dim propertyNameSetArray As Object() = propertyNameSet.toArray()
        Dim size As Integer = propertyNameSetArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim nextPropertyName As String = CType(propertyNameSetArray(index), String)
            Dim propertyValue As String = StringUtil.getInstance().getNonNull(CType(nextPackagePropertiesHashMap.[get](nextPropertyName), String))
            Dim valueNode As Node = DomSearchHelper.getNodeNoThrow(nextPropertyName, node_.getChildNodes())
            If valueNode IsNot Nothing Then
                Dim existingElementNodeTextNodeValue As String = DomNodeHelper.getTextNodeValue(valueNode)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                    Me.f_logUtil.putF(JR.str(("" & ChrW(10) & "If property: " & """" & "")) & JR.str(nextPropertyName) & JR.str((" is the same as:" & ChrW(10) & "")) & "Node: " & JR.str(node_.getNodeName()) & " then: " & JR.str(propertyValue) & "==" & JR.str(existingElementNodeTextNodeValue), Me, "addNewProperties")
                End If
                If JString.compareTo(propertyValue, existingElementNodeTextNodeValue) <> 0 Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                        Me.f_logUtil.putF("At least one Property from NameSpaceRequest Package was different from Node", Me, "addNewProperties")
                    End If
                    Throw JR.toThrow(New JException("Property Modifications Should Not Occur"))
                End If
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                    Me.f_logUtil.putF("Adding a new Property: " & JR.str(nextPropertyName) & "=" & JR.str(propertyValue), Me, "addNewProperties")
                End If
                Dim newPropertyNode As Node = ModDomHelper.createTextNode(document_, nextPropertyName, propertyValue)
                node_.appendChild(newPropertyNode)
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return node_
        End Function
    

        Public Overloads Function isElementValueTextNodeEqual(ByVal nextPackagePropertiesHashMap As HashMap, ByVal node_ As Node) As Boolean
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            Me.f_logUtil.putF(JR.str(("" & ChrW(10) & "Comparing the value property in: ")) & JR.str(JR.toString(nextPackagePropertiesHashMap)) & JR.str(("" & ChrW(10) & "to node child leaves of node: ")) & JR.str(node_.getNodeName()), Me, "isElementValueTextNodeEqual")
        End If
        Dim propertyValue As String = CType(nextPackagePropertiesHashMap.[get](DomData.f_VALUE), String)
        Dim valueNode As Node = DomSearchHelper.getNodeNoThrow(DomData.f_VALUE, node_.getChildNodes())
        If valueNode IsNot Nothing Then
            Dim existingElementNodeTextNodeValue As String = DomNodeHelper.getTextNodeValue(valueNode)
            If JString.compareTo(propertyValue, existingElementNodeTextNodeValue) = 0 Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                    Me.f_logUtil.putF("Value Node is the same", Me, "isElementValueTextNodeEqual")
                End If
                Return True
            End If
        Else
            Return True
        End If
        Return False
        End Function
    

        Public Overloads Function isElementValueTextNodeUnique(ByVal nextPackagePropertiesHashMap As HashMap, ByVal elementNodeVector As BasicArrayList) As Integer
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            Me.f_logUtil.putF(JR.str(("" & ChrW(10) & "Comparing Properties of: ")) & JR.str(elementNodeVector.size()) & " Nodes", Me, "isElementValueTextNodeUnique")
        End If
        Dim size As Integer = elementNodeVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim existingElementNode As Node = CType(elementNodeVector.[get](index), Node)
            If Me.isElementValueTextNodeEqual(nextPackagePropertiesHashMap, existingElementNode) Then
                Return index
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return -1
        End Function
    

        Public Overloads Function addChildren(ByVal document_ As Document, ByVal rootNode As Node, ByVal nameSpaceRequestParam_ As NameSpaceRequestParam) As Document
        Dim node_ As Node = rootNode
        Dim packageVector As BasicArrayList = nameSpaceRequestParam_.getPackages()
        Dim size As Integer = packageVector.size()
        If True Then
        Dim index As Integer = 1
        Do While index < size
            Dim nextPackageName As String = CType(packageVector.[get](index), String)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                Me.f_logUtil.putF(JR.toString(New StringMaker().append(("" & ChrW(10) & "Trying to Add Child to Node: ")).append(node_.getNodeName()).append(("" & ChrW(10) & "with new PackageName: ")).append(nextPackageName)), Me, "addChildren")
            End If
            Dim nextPackagePropertiesHashMap As HashMap = nameSpaceRequestParam_.getPackageProperties(index)
            Dim elementNodeVector As BasicArrayList = DomSearchHelper.getAllNodesNoThrow(nextPackageName, node_.getChildNodes())
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                Me.f_logUtil.putF(JR.str(("" & ChrW(10) & "Document Contains ")) & JR.str(elementNodeVector.size()) & " Node(s) With Same Name", Me, "addChildren")
            End If
            Dim isElementValueTextNodeUniqueIndex As Integer = Me.isElementValueTextNodeUnique(nextPackagePropertiesHashMap, elementNodeVector)
            If ((elementNodeVector.size() = 0) OrElse (isElementValueTextNodeUniqueIndex = (-1))) AndAlso (Not (JString.endsWith(nextPackageName, CommonSeps.getInstance().f_BRACKET_CLOSE))) Then
                Dim nextNode As Node = Me.createPackageNode(document_, nextPackageName, nextPackagePropertiesHashMap)
                node_.appendChild(nextNode)
                node_ = nextNode
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                    Me.f_logUtil.putF(JR.str(("" & ChrW(10) & "Appended Package: ")) & JR.str(node_.getNodeName()), Me, "addChildren")
                    Me.f_logUtil.putF(JR.str(("" & ChrW(10) & "Appended Document Created: ")) & JR.str(XmlDocumentHelper.toString(document_)), Me, "addChildren")
                End If
            ElseIf JString.endsWith(nextPackageName, CommonSeps.getInstance().f_BRACKET_CLOSE) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                    Me.f_logUtil.putF("Package is MultiNode: just append", Me, "addChildren")
                End If
                Dim nextNode As Node = Me.createPackageMultiNode(document_, nameSpaceRequestParam_, nextPackageName, nextPackagePropertiesHashMap)
                node_.appendChild(nextNode)
                node_ = nextNode
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                    Me.f_logUtil.putF(JR.str(("" & ChrW(10) & "Appended Multinode Element: ")) & JR.str(XmlDocumentHelper.toString(document_)), Me, "addChildren")
                End If
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                    Me.f_logUtil.putF("Value Node already exists: Now compare (properties to leaf nodes)", Me, "addChildren")
                End If
                Dim nodeNameDuplicateNode As Node = CType(elementNodeVector.[get](isElementValueTextNodeUniqueIndex), Node)
                node_ = Me.addNewProperties(document_, nodeNameDuplicateNode, nextPackagePropertiesHashMap)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                    Me.f_logUtil.putF(("" & ChrW(10) & "Duplicate Node Found: Moving to next child ^"), Me, "addChildre")
                End If
            End If
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return document_
        End Function
    

        Public Overloads Function addNameSpace(ByVal key As String, ByVal value As String, ByVal document_ As Document) As Document
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("NameSpace key: ").append(key).append(" Value: ").append(value)), Me, "addNameSpace")
        End If
        Dim nameSpaceRequestParam_ As NameSpaceRequestParam = New NameSpaceRequestParam(key, value)
        Dim packageVector As BasicArrayList = nameSpaceRequestParam_.getPackages()
        Dim size As Integer = packageVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim packageName As String = CType(packageVector.[get](index), String)
            Dim packagePropertiesHashMap As HashMap = nameSpaceRequestParam_.getPackageProperties(packageVector.indexOf(packageName))
            Dim rootNode As Node = Me.getRootNode(packageName, packagePropertiesHashMap, document_)
            If index < (size - 1) Then
                Return Me.addChildren(document_, CType(rootNode, Node), nameSpaceRequestParam_)
            End If
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        Return document_
        End Function
    

        Public Overloads Overrides Function toHashMap() As HashMap
        Dim document_ As Document = DomDocumentHelper.create()
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        Dim keys As [Set] = Me.getMap().keySet()
        Dim keyArray As Object() = keys.toArray()
        Dim keySize As Integer = keyArray.Length
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            Me.f_logUtil.putF("NameSpace Request Size: " & JR.str(keys.size()), Me, "toHashMap")
        End If
        If True Then
        Dim i As Integer = 0
        Do While i < keySize
            Dim key As String = CType(keyArray(i), String)
            Dim anyType As Object = Me.getMap().[get](key)
            Dim className As String = CType(JR.getClass(anyType), String)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                Me.f_logUtil.putF("Request Param Class: " & JR.str(className), Me, "toHashMap")
            End If
            If TypeOf Me.getMap().[get](key) Is String Then
                Dim value As String = CType(Me.getMap().[get](key), String)
                If JString.indexOf(key, NameSpaceRequestParamData.f_NAME) < 0 Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                        Me.f_logUtil.putF("Not NameSpace key: " & JR.str(key) & " Value: " & JR.str(value), Me, "toHashMap()")
                    End If
                    hashMap.put(JString.newString(key), JString.newString(value))
                Else
                    document_ = Me.addNameSpace(JString.newString(key), JString.newString(value), document_)
                End If
            ElseIf TypeOf Me.getMap().[get](key) Is String() Then
                Dim values As String() = CType(Me.getMap().[get](key), String())
                If JString.indexOf(key, NameSpaceRequestParamData.f_NAME) < 0 Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                        Me.f_logUtil.putF("Not NameSpace key: " & JR.str(key) & " Value: " & JR.str(values(0)), Me, "toHashMap()")
                    End If
                    hashMap.put(JString.newString(key), JString.newString(values(0)))
                Else
                    document_ = Me.addNameSpace(JString.newString(key), JString.newString(values(0)), document_)
                End If
            End If
        jcontinue6:
            i += 1
        Loop
        End If
        jbreak6:
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            Me.f_logUtil.putF("NameSpaceRequestParams: " & JR.str(JR.toString(Me.getMap())) & JR.str(("" & ChrW(10) & "toHashMap(): ")) & JR.str(JR.toString(hashMap)) & JR.str(("" & ChrW(10) & "Document Created: ")) & JR.str(XmlDocumentHelper.toString(document_)), Me, "toHashMap()")
        End If
        hashMap.put(NameSpaceRequestParamData.f_DOCUMENT, document_)
        Return hashMap
        End Function
    End Class

End Namespace

