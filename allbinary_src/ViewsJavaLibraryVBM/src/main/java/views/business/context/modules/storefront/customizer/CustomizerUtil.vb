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

    Public Class CustomizerUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As CustomizerUtil

        Shared Sub New()
            CustomizerUtil.f_instance = New CustomizerUtil()
        End Sub

        Private Sub jfields_CustomizerUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As CustomizerUtil
        Return CustomizerUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_CustomizerUtil()
        End Sub
    

        Public Overridable Overloads Function getTransformInfoInterfaceToCustomize(ByVal customizerTransformInfoInterface As TransformInfoInterface, ByVal transformInfoInterface As TransformInfoInterface) As TransformInfoInterface
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("View Name: " & JR.str(customizerTransformInfoInterface.getName()), Me, "getTransformInfoInterfaceToCustomize()")
        End If
        Dim transformInfoEntityInterface As TransformInfoEntity = TransformInfoEntityBuilder.getInstance()
        Dim viewName As String = transformInfoInterface.getName()
        Dim httpTransformInfoInterface As TransformInfoHttpInterface = CType(customizerTransformInfoInterface, TransformInfoHttpInterface)
        Dim customizedTransformInfoInterface As TransformInfoInterface = transformInfoEntityInterface.[get](viewName, httpTransformInfoInterface.getPropertiesHashMap(), httpTransformInfoInterface.getPageContext())
        Return customizedTransformInfoInterface
        End Function
    

        Public Overridable Overloads Function getTransformInfoObjectConfigComponentNodesToCustomize(ByVal customizerTransformInfoInterface As TransformInfoInterface, ByVal transformInfoInterface As TransformInfoInterface) As BasicArrayList
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("View Name: " & JR.str(customizerTransformInfoInterface.getName()), Me, "getTransformInfoObjectConfigComponentNodesToCustomize()")
        End If
        Dim transformInfoEntityInterface As TransformInfoEntity = TransformInfoEntityBuilder.getInstance()
        Dim viewName As String = transformInfoInterface.getName()
        Dim httpTransformInfoInterface As TransformInfoHttpInterface = CType(customizerTransformInfoInterface, TransformInfoHttpInterface)
        Dim customizedTransformInfoInterface As TransformInfoInterface = transformInfoEntityInterface.[get](viewName, httpTransformInfoInterface.getPropertiesHashMap(), httpTransformInfoInterface.getPageContext())
        Return Me.getTransformInfoObjectConfigComponentNodes(customizedTransformInfoInterface)
        End Function
    

        Public Overridable Overloads Function getTransformInfoObjectConfigComponentNodes(ByVal transformInfoInterface As TransformInfoInterface) As BasicArrayList
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("View Name: " & JR.str(transformInfoInterface.getName()), Me, "getTransformInfoObjectConfigComponentNodes()")
        End If
        Dim transformInfoObjectConfigInterface As TransformInfoObjectConfigInterface = transformInfoInterface.getObjectConfigInterface()
        Return transformInfoObjectConfigInterface.getTransforms()
        End Function
    

        Public Overridable Overloads Function getTransformInfoObjectConfigGroupComponentNodes(ByVal transformInfoInterface As TransformInfoInterface) As BasicArrayList
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("View Name: " & JR.str(transformInfoInterface.getName()), Me, "getTransformInfoObjectConfigComponentNodes()")
        End If
        Dim transformInfoObjectConfigInterface As TransformInfoObjectConfigInterface = transformInfoInterface.getObjectConfigInterface()
        Return transformInfoObjectConfigInterface.getGroupTransforms()
        End Function
    

        Public Overridable Overloads Sub insert(ByVal transformInfoInterface As TransformInfoInterface, ByVal domNodeInterface As DomNodeInterface)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("View Name: " & JR.str(transformInfoInterface.getName()), Me, "insert()")
        End If
        Dim transformInfoEntityInterface As TransformInfoEntity = TransformInfoEntityBuilder.getInstance()
        Dim allViewsToBeModified As BasicArrayList = Me.getTransformInfoObjectConfigGroupComponentNodes(transformInfoInterface)
        Dim document As Document = DomDocumentHelper.create()
        document.appendChild(domNodeInterface.toXmlNode(document))
        Dim documentString As String = XmlDocumentHelper.toString(document)
        Dim stringBuffer As StringMaker = New StringMaker()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            stringBuffer.append("Total Views For Modification: ")
            stringBuffer.appendint(allViewsToBeModified.size())
            stringBuffer.append(" New Xml/Data: ")
            stringBuffer.append(documentString)
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "insert()")
        End If
        transformInfoInterface.setData(documentString)
        Dim size As Integer = allViewsToBeModified.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim transformInfo As TransformInfo = CType(allViewsToBeModified.[get](index), TransformInfo)
            Dim viewNameOfViewToBeModified As String = transformInfo.getName()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append(transformInfoInterface.getName())
                stringBuffer.append(" is modifying view: ")
                stringBuffer.append(viewNameOfViewToBeModified)
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "insert()")
            End If
            Dim httpTransformInfoInterface As TransformInfoHttpInterface = CType(transformInfoInterface, TransformInfoHttpInterface)
            Dim specifiedTransformInfoInterface As TransformInfoInterface = transformInfoEntityInterface.[get](viewNameOfViewToBeModified, httpTransformInfoInterface.getPropertiesHashMap(), httpTransformInfoInterface.getPageContext())
            If specifiedTransformInfoInterface Is Nothing Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    stringBuffer.delete(0, stringBuffer.length())
                    stringBuffer.append(transformInfoInterface.getName())
                    stringBuffer.append(" is unable to add data to view: ")
                    stringBuffer.append(viewNameOfViewToBeModified)
                    stringBuffer.append(" since it does not exist")
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "insert()")
                End If
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF(JR.str(transformInfoInterface.getName()) & " is adding data to view: " & JR.str(viewNameOfViewToBeModified), Me, "insert()")
                End If
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    stringBuffer.delete(0, stringBuffer.length())
                    stringBuffer.append(viewNameOfViewToBeModified)
                    stringBuffer.append(" is changing data in ")
                    stringBuffer.append(JR.toString(specifiedTransformInfoInterface.getDataFilePath()))
                    stringBuffer.append((" to the following data:" & ChrW(10) & ""))
                    stringBuffer.append(documentString)
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "insert()")
                End If
                Me.write(specifiedTransformInfoInterface, documentString)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub write(ByVal specifiedTransformInfoInterface As TransformInfoInterface, ByVal documentString As String)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("View Name: " & JR.str(specifiedTransformInfoInterface.getName()), Me, "write()")
        End If
        Dim transformInfoEntityInterface As TransformInfoEntity = TransformInfoEntityBuilder.getInstance()
        specifiedTransformInfoInterface.setData(documentString)
        transformInfoEntityInterface.update(specifiedTransformInfoInterface.toHashMap())
        End Sub
    

        Public Overridable Overloads Function getViewDataForComponentsInObjectConfig(ByVal transformInfoInterface As TransformInfoInterface) As Document
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("View Name: " & JR.str(transformInfoInterface.getName()), Me, "getViewDataForComponentsInObjectConfig()")
        End If
        Dim transformInfoObjectConfigInterface As TransformInfoObjectConfigInterface = transformInfoInterface.getObjectConfigInterface()
        Dim allViewsToBeModified As BasicArrayList = transformInfoObjectConfigInterface.getGroupTransforms()
        Dim transformInfoEntityInterface As TransformInfoEntity = TransformInfoEntityBuilder.getInstance()
        Dim size As Integer = allViewsToBeModified.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim nextTransformInfoInterface As TransformInfo = CType(allViewsToBeModified.[get](index), TransformInfo)
            Dim viewNameOfViewToBeModified As String = nextTransformInfoInterface.getName()
            Dim httpTransformInfoInterface As TransformInfoHttpInterface = CType(transformInfoInterface, TransformInfoHttpInterface)
            Dim specifiedTransformInfoInterface As TransformInfoInterface = transformInfoEntityInterface.[get](viewNameOfViewToBeModified, httpTransformInfoInterface.getPropertiesHashMap(), httpTransformInfoInterface.getPageContext())
            Return specifiedTransformInfoInterface.getDataDocument()
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Throw JR.toThrow(New JException("No Components Specified in ObjectConfig"))
        End Function
    End Class

End Namespace

