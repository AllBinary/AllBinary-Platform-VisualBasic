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

    Public Class TransformInfoObjectConfig
        Implements TransformInfoObjectConfigInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_ownerTransformInfoInterface As TransformInfoInterface
        Public f_document As Document
        Public f_outputTypeName As String

        Private Sub jfields_TransformInfoObjectConfig()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            Me.jfields_TransformInfoObjectConfig()
        Me.f_ownerTransformInfoInterface = transformInfoInterface_
        Me.createDocument()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("TransformInfo: ")
            If Me.f_ownerTransformInfoInterface IsNot Nothing Then
                stringBuffer.append(Me.f_ownerTransformInfoInterface.getName())
            Else
                stringBuffer.append("No Owner!?#@")
            End If
            stringBuffer.append(("" & ChrW(10) & "Constructed with document: "))
            stringBuffer.append(JR.toString(Me))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "Constructor(TransformInfoInterface)")
        End If
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal document_ As Document)
            Me.jfields_TransformInfoObjectConfig()
        Me.f_ownerTransformInfoInterface = transformInfoInterface_
        Me.f_document = document_
        Dim node_ As Node = DomSearchHelper.getNodeNoThrow(OutputTypeData.getInstance().f_NAME, Me.getRootNode().getChildNodes())
        If node_ IsNot Nothing Then
            Me.setOutputTypeName(DomNodeHelper.getTextNodeValue(node_))
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("TransformInfo: ")
            If Me.f_ownerTransformInfoInterface IsNot Nothing Then
                stringBuffer.append(Me.f_ownerTransformInfoInterface.getName())
            Else
                stringBuffer.append("No Owner!?#@")
            End If
            stringBuffer.append(("" & ChrW(10) & "Constructed with document: "))
            stringBuffer.append(JR.toString(Me))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "Constructor(TransformInfoInterface, Document)")
        End If
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal name As String, ByVal type As String)
            Me.jfields_TransformInfoObjectConfig()
        Me.f_ownerTransformInfoInterface = transformInfoInterface_
        Me.createDocument()
        Dim configNameAttr As Attr = Me.f_document.createAttribute(TransformInfoObjectConfigData.getInstance().f_NAME)
        configNameAttr.setValue(name)
        Dim objectConfigNode As Node = Me.f_document.getElementsByTagName(TransformInfoObjectConfigData.getInstance().f_NAME).item(0)
        objectConfigNode.appendChild(configNameAttr)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("TransformInfo: ")
            If Me.f_ownerTransformInfoInterface IsNot Nothing Then
                stringBuffer.append(Me.f_ownerTransformInfoInterface.getName())
            Else
                stringBuffer.append("No Owner!?#@")
            End If
            stringBuffer.append(("" & ChrW(10) & "Constructed with document: "))
            stringBuffer.append(JR.toString(Me))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "Constructor(TransformInfoInterface, name, type)")
        End If
        End Sub
    

        Public Overloads Sub createDocument()
        Me.f_document = DomDocumentHelper.create()
        Dim objectConfigNode As Node = Me.f_document.createElement(TransformInfoObjectConfigData.getInstance().f_NAME)
        Me.f_document.appendChild(objectConfigNode)
        End Sub
    

        Public Overridable Overloads Function getTransformInfoInterface() As TransformInfoInterface
        Return Me.f_ownerTransformInfoInterface
        End Function
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Return Me.f_document
        End Function
    

        Public Overridable Overloads Sub setDocument(ByVal document_ As Document)
        Me.f_document = document_
        End Sub
    

        Public Overridable Overloads Function containsView(ByVal transformInfoInterface_ As TransformInfoInterface) As Boolean
        Dim objectConfigNode As Node = Me.f_document.getElementsByTagName(TransformInfoObjectConfigData.getInstance().f_NAME).item(0)
        Dim viewNodeList As NodeList = objectConfigNode.getChildNodes()
        Dim numberOfViews As Integer = viewNodeList.getLength()
        If True Then
        Dim index As Integer = 0
        Do While index < numberOfViews
            Dim viewNode As Node = viewNodeList.item(index)
            Dim viewAttributes As NamedNodeMap = viewNode.getAttributes()
            Dim attrNode As Attr = CType(viewAttributes.getNamedItem(TransformInfoData.getInstance().f_NAME), Attr)
            If JString.compareTo(transformInfoInterface_.getName(), attrNode.getValue()) = 0 Then
                Return True
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return False
        End Function
    

        Public Overloads Function getTemplateAttributes() As NamedNodeMap
        Dim componentNode As Node = Me.f_document.getElementsByTagName(TransformInfoObjectConfigData.getInstance().f_NAME).item(0)
        Return componentNode.getAttributes()
        End Function
    

        Public Overridable Overloads Function getName() As String
        Dim attrNode As Attr = CType(Me.getTemplateAttributes().getNamedItem(TransformInfoObjectConfigData.getInstance().f_NAME), Attr)
        Return attrNode.getValue()
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Dim attrNode As Attr = CType(Me.getTemplateAttributes().getNamedItem(TransformInfoObjectConfigData.getInstance().f_NAME), Attr)
        attrNode.setValue(name)
        End Sub
    

        Public Overloads Function getNodeVector(ByVal nodeName As String) As BasicArrayList
        Dim componentsNodeList As NodeList = Me.f_document.getElementsByTagName(nodeName)
        If (componentsNodeList IsNot Nothing) AndAlso (componentsNodeList.getLength() > 0) Then
            Dim viewNodeVector As BasicArrayList = DomSearchHelper.getAllNodes(TransformInfoData.getInstance().f_NAME, componentsNodeList.item(0).getChildNodes())
            Dim numberOfViews As Integer = viewNodeVector.size()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Number Of ")
                stringBuffer.append(nodeName)
                stringBuffer.append(" Nodes: ")
                stringBuffer.appendint(numberOfViews)
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "getNodeVector(nodename)")
            End If
            Return viewNodeVector
        End If
        Return New BasicArrayListD()
        End Function
    

        Public Overloads Function getTransformDomNodes(ByVal nodeName As String) As BasicArrayList
        Dim viewVector As BasicArrayList = New BasicArrayListD()
        Dim viewNodeVector As BasicArrayList = Me.getNodeVector(nodeName)
        Dim size As Integer = viewNodeVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim viewNode As Node = CType(viewNodeVector.[get](index), Node)
            viewVector.add(New TransformInfoDomNode(viewNode))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return viewVector
        End Function
    

        Public Overridable Overloads Function getTransforms(ByVal nodeName As String) As BasicArrayList
        Dim viewVector As BasicArrayList = New BasicArrayListD()
        Dim viewNodeVector As BasicArrayList = Me.getNodeVector(nodeName)
        Dim size As Integer = viewNodeVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim viewNode As Node = CType(viewNodeVector.[get](index), Node)
            viewVector.add(New TransformInfoDomNode(viewNode).getTransformInfoInterface())
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return viewVector
        End Function
    

        Public Overridable Overloads Function getTransformsGroup(ByVal group_u0 As String) As BasicArrayList
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Started: " & JR.str(group_u0), Me, "getTransformsGroup()")
        End If
        Dim viewVector As BasicArrayList = New BasicArrayListD()
        Dim GROUP_u5 As String = TransformInfosData.getInstance().f_GROUP
        Dim componentsNodeList As NodeList = Me.f_document.getElementsByTagName(GROUP_u5)
        If (componentsNodeList IsNot Nothing) AndAlso (componentsNodeList.getLength() > 0) Then
            Dim componentsNode As Node = componentsNodeList.item(0)
            Dim length As Integer = componentsNodeList.getLength()
            If True Then
            Dim index As Integer = 0
            Do While index < length
                Dim node_ As Node = componentsNodeList.item(index)
                Dim attributes As NamedNodeMap = node_.getAttributes()
                Dim attrNode As Attr = CType(attributes.getNamedItem(GROUP_u5), Attr)
                Dim value As String = attrNode.getValue()
                If JString.compareTo(value, group_u0) = 0 Then
                    componentsNode = node_
                    GoTo jbreak4
                End If
            jcontinue4:
                index += 1
            Loop
            End If
            jbreak4:
            Dim viewNodeVector As BasicArrayList = DomSearchHelper.getAllNodes(TransformInfoData.getInstance().f_NAME, componentsNode.getChildNodes())
            Dim numberOfViews As Integer = viewNodeVector.size()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Number Of Nodes: " & JR.str(numberOfViews), Me, "getTransformsGroup()")
            End If
            Dim size As Integer = viewNodeVector.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim viewNode As Node = CType(viewNodeVector.[get](index), Node)
                viewVector.add(New TransformInfoDomNode(viewNode))
            jcontinue5:
                index += 1
            Loop
            End If
            jbreak5:
        Else
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                If componentsNodeList Is Nothing Then
                    Me.f_logUtil.putF("Number Of Nodes: NULL", Me, "getTransformsGroup()")
                Else
                    Me.f_logUtil.putF("Number Of Nodes: 0", Me, "getTransformsGroup()")
                End If
            End If
        End If
        Return viewVector
        End Function
    

        Public Overridable Overloads Function getTransformDomNodes() As BasicArrayList
        Return Me.getTransformDomNodes(TransformInfosData.getInstance().f_GROUP)
        End Function
    

        Public Overridable Overloads Function getTransforms() As BasicArrayList
        Return Me.getTransforms(TransformInfosData.getInstance().f_NAME)
        End Function
    

        Public Overridable Overloads Function getGroupTransforms() As BasicArrayList
        Return Me.getTransforms(TransformInfosData.getInstance().f_GROUP)
        End Function
    

        Public Overridable Overloads Function getParentTransforms() As BasicArrayList
        Return Me.getTransforms(TransformInfoData.getInstance().f_PARENT)
        End Function
    

        Public Overloads Function getRootNode() As Node
        Return Me.f_document.getElementsByTagName(TransformInfoObjectConfigData.getInstance().f_NAME).item(0)
        End Function
    

        Public Overridable Overloads Sub setOutputTypeName(ByVal outputTypeName As String)
        Me.f_outputTypeName = outputTypeName
        End Sub
    

        Public Overridable Overloads Function getOutputTypeName() As String
        Return Me.f_outputTypeName
        End Function
    

        Public Overridable Overloads Function getInputOutputTypeName() As String
        Dim node_ As Node = DomSearchHelper.getNode(InputOutputTypeData.getInstance().f_NAME, Me.getRootNode().getChildNodes())
        Return DomNodeHelper.getTextNodeValue(node_)
        End Function
    

        Public Overridable Overloads Function getInputOutputTypeFile() As String
        Dim node_ As Node = DomSearchHelper.getNode(InputOutputTypeData.getInstance().f_FILE, Me.getRootNode().getChildNodes())
        Return DomNodeHelper.getTextNodeValue(node_)
        End Function
    

        Public Overridable Overloads Function getImportUriPath() As String
        Dim node_ As Node = DomSearchHelper.getNode(XslData.getInstance().f_ROOT_IMPORT_URI, Me.getRootNode().getChildNodes())
        Return DomNodeHelper.getTextNodeValue(node_)
        End Function
    

        Public Overrides Function ToString() As String
        Try
            If Me.f_document IsNot Nothing Then
                Return XmlDocumentHelper.toString(Me.f_document)
            Else
                Return Nothing
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.putF("DOM Document error", Me, Me.f_commonStrings.f_TOSTRING)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_TransformInfoObjectConfigInterface_containsView_1(ByVal jp0 As TransformInfoInterface) As Boolean Implements TransformInfoObjectConfigInterface.containsView
            Return Me.containsView(jp0)
        End Function

        Private Function jimpl_TransformInfoObjectConfigInterface_getName_2() As String Implements TransformInfoObjectConfigInterface.getName
            Return Me.getName()
        End Function

        Private Function jimpl_TransformInfoObjectConfigInterface_getTransformsGroup_3(ByVal jp0 As String) As BasicArrayList Implements TransformInfoObjectConfigInterface.getTransformsGroup
            Return Me.getTransformsGroup(jp0)
        End Function

        Private Function jimpl_TransformInfoObjectConfigInterface_getTransforms_4() As BasicArrayList Implements TransformInfoObjectConfigInterface.getTransforms
            Return Me.getTransforms()
        End Function

        Private Function jimpl_TransformInfoObjectConfigInterface_getParentTransforms_5() As BasicArrayList Implements TransformInfoObjectConfigInterface.getParentTransforms
            Return Me.getParentTransforms()
        End Function

        Private Function jimpl_TransformInfoObjectConfigInterface_getGroupTransforms_6() As BasicArrayList Implements TransformInfoObjectConfigInterface.getGroupTransforms
            Return Me.getGroupTransforms()
        End Function

        Private Function jimpl_TransformInfoObjectConfigInterface_getOutputTypeName_7() As String Implements TransformInfoObjectConfigInterface.getOutputTypeName
            Return Me.getOutputTypeName()
        End Function

        Private Sub jimpl_TransformInfoObjectConfigInterface_setOutputTypeName_8(ByVal jp0 As String) Implements TransformInfoObjectConfigInterface.setOutputTypeName
            Me.setOutputTypeName(jp0)
        End Sub

        Private Function jimpl_TransformInfoObjectConfigInterface_getInputOutputTypeName_9() As String Implements TransformInfoObjectConfigInterface.getInputOutputTypeName
            Return Me.getInputOutputTypeName()
        End Function

        Private Function jimpl_TransformInfoObjectConfigInterface_getInputOutputTypeFile_10() As String Implements TransformInfoObjectConfigInterface.getInputOutputTypeFile
            Return Me.getInputOutputTypeFile()
        End Function

        Private Function jimpl_TransformInfoObjectConfigInterface_getImportUriPath_11() As String Implements TransformInfoObjectConfigInterface.getImportUriPath
            Return Me.getImportUriPath()
        End Function

        Private Function jimpl_DomDocumentMappingInterface_toXmlDoc_1() As Document Implements DomDocumentMappingInterface.toXmlDoc
            Return Me.toXmlDoc()
        End Function
    End Class

End Namespace

