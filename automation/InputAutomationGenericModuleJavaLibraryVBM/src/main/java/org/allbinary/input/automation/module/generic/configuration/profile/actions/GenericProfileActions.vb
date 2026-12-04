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

    Public Class GenericProfileActions
        Implements DomNodeInterface, DomDocumentMappingInterface
        Public f_logUtil As LogUtil
        Public f_commonFileStrings As CommonDataFileStrings
        Public f_name As String
        Public f_genericProfileActionsJPanel As GenericProfileActionsJPanel
        Public f_actionsDefaultListModelHelper As DefaultListModelHelper
        Public f_hashMap As HashMap
        Public Shared f_DEFAULT_PROFILE_ACTIONS_PATH As String

        Shared Sub New()
            GenericProfileActions.f_DEFAULT_PROFILE_ACTIONS_PATH = JR.str(GenericProfiles.f_DEFAULT_PROFILES_PATH) & "actions/"
        End Sub

        Private Sub jfields_GenericProfileActions()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonFileStrings = CommonDataFileStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal genericProfileActionsJPanel_ As GenericProfileActionsJPanel, ByVal name As String)
            Me.jfields_GenericProfileActions()
        Me.setName(name)
        Me.init(genericProfileActionsJPanel_)
        Me.load()
        End Sub
    

        Public Sub New(ByVal genericProfileActionsJPanel_ As GenericProfileActionsJPanel, ByVal abPath_ As AbPath, ByVal name As String)
            Me.jfields_GenericProfileActions()
        Me.setName(name)
        Me.init(genericProfileActionsJPanel_)
        Me.load()
        End Sub
    

        Public Sub New(ByVal genericProfileActionsJPanel_ As GenericProfileActionsJPanel, ByVal fileInputStream As FileInputStream, ByVal name As String)
            Me.jfields_GenericProfileActions()
        Me.setName(name)
        Me.init(genericProfileActionsJPanel_)
        Me.fileInit(fileInputStream)
        End Sub
    

        Public Overloads Sub init(ByVal genericProfileActionsJPanel_ As GenericProfileActionsJPanel)
        Me.setGenericProfileActionsJPanel(genericProfileActionsJPanel_)
        Me.f_actionsDefaultListModelHelper = New DefaultListModelHelper()
        Me.setHashMap(New HashMap())
        End Sub
    

        Public Overridable Overloads Sub save()
        Dim idFile As FileOutputStream = New FileOutputStream(JR.str(GenericProfileActions.f_DEFAULT_PROFILE_ACTIONS_PATH) & JR.str(Me.getName()) & JR.str(Me.f_commonFileStrings.f__XML))
        Dim idOutData As DataOutputStream = New DataOutputStream(idFile)
        idOutData.writeBytes(XmlDocumentHelper.toString(Me.toXmlDoc()))
        End Sub
    

        Public Overridable Overloads Function getFile(ByVal name As String) As File
        Dim fileName As String = JR.str(GenericProfileActions.f_DEFAULT_PROFILE_ACTIONS_PATH) & JR.str(name) & JR.str(Me.f_commonFileStrings.f__XML)
        Return New File(fileName)
        End Function
    

        Public Overloads Sub load()
        Dim file_ As File = Me.getFile(Me.getName())
        If file_.isFile() Then
            Dim idFile As FileInputStream = New FileInputStream(file_)
            Me.fileInit(idFile)
        Else
            Me.f_logUtil.putF("No Profile: " & JR.str(file_.getAbsolutePath()), Me, "Contructor")
        End If
        End Sub
    

        Public Overloads Sub fileInit(ByVal fileInputStream As FileInputStream)
        Dim bytes As SByte() = New SByte((100000) - 1) {}
        Dim length As Integer = fileInputStream.read(bytes)
        Dim data As String = JString.newString(bytes)
        Dim endIndex As Integer = JString.lastIndexOf(data, AscW(">"c))
        Dim document_ As Document = DomDocumentHelper.create(JString.substring(data, 0, endIndex + 1))
        Dim nameNodeList As NodeList = document_.getElementsByTagName(GenericProfileActionsData.f_NAME)
        Me.f_logUtil.putF("Number Of Profiles Specified: " & JR.str(nameNodeList.getLength()), Me, "Contructor")
        If True Then
        Dim index As Integer = 0
        Do While index < nameNodeList.getLength()
            Dim node_ As Node = nameNodeList.item(index)
            Dim nodeList As NodeList = node_.getChildNodes()
            If nodeList IsNot Nothing Then
                Me.initActions(nodeList)
            Else
                Throw JR.toThrow(New JException(JR.str(GenericProfileActionData.f_NAME) & " Name Node Node Children"))
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_logUtil.putF("Loaded: " & JR.str(Me.getHashMap().size()) & " Configuration Profile Action(s)", Me, "Contructor")
        Me.getDefaultListModelHelper().initDefaultModelList()
        End Sub
    

        Public Overloads Sub initActions(ByVal nodeList As NodeList)
        If True Then
        Dim index As Integer = 0
        Do While index < nodeList.getLength()
            Dim actionNode As Node = nodeList.item(index)
            If actionNode IsNot Nothing Then
                Dim genericConfigurationProfileAction As GenericProfileAction = New GenericProfileAction(Me.getGenericProfileActionsJPanel().getGenericProfileActionJPanel(), actionNode)
                Me.getHashMap().put(genericConfigurationProfileAction.getName(), genericConfigurationProfileAction)
                Me.getDefaultListModelHelper().add(genericConfigurationProfileAction.getName())
            Else
                Throw JR.toThrow(New JException(JR.str(GenericProfileActionData.f_NAME) & " Node Null"))
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Function getDefaultListModelHelper() As DefaultListModelHelper
        Return Me.f_actionsDefaultListModelHelper
        End Function
    

        Public Overridable Overloads Function getAction(ByVal string_ As String) As GenericProfileAction
        Return CType(Me.getHashMap().[get](string_), GenericProfileAction)
        End Function
    

        Public Overridable Overloads Sub add(ByVal name As String)
        Dim genericProfileAction_ As GenericProfileAction = New GenericProfileAction(name)
        Me.getHashMap().put(genericProfileAction_.getName(), genericProfileAction_)
        Me.getDefaultListModelHelper().add(genericProfileAction_.getName())
        Me.getDefaultListModelHelper().initDefaultModelList()
        Me.save()
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal name As String)
        Me.getHashMap().remove(name)
        Me.getDefaultListModelHelper().remove(name)
        Me.getDefaultListModelHelper().initDefaultModelList()
        Me.save()
        End Sub
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        Me.f_logUtil.putF("HashMap: " & JR.str(JR.toString(hashMap)), Me, "toHashMap()")
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = document_.createElement(GenericProfileActionsData.f_NAME)
        Dim [set] As [Set] = Me.getHashMap().keySet()
        Dim actionNameArray As Object() = [set].toArray()
        Dim size As Integer = actionNameArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim nextActionName As String = CType(actionNameArray(index), String)
            Dim nextGenericProfileAction As GenericProfileAction = CType(Me.getAction(nextActionName), GenericProfileAction)
            node_.appendChild(nextGenericProfileAction.toXmlNode(document_))
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return node_
        End Function
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Dim document_ As Document = DomDocumentHelper.create()
        Dim node_ As Node = Me.toXmlNode(document_)
        document_.appendChild(node_)
        Return document_
        End Function
    

        Public Overridable Overloads Function getGenericProfileActionsJPanel() As GenericProfileActionsJPanel
        Return Me.f_genericProfileActionsJPanel
        End Function
    

        Public Overridable Overloads Sub setGenericProfileActionsJPanel(ByVal genericProfileActionsJPanel_ As GenericProfileActionsJPanel)
        Me.f_genericProfileActionsJPanel = genericProfileActionsJPanel_
        End Sub
    

        Public Overridable Overloads Function getHashMap() As HashMap
        Return Me.f_hashMap
        End Function
    

        Public Overridable Overloads Sub setHashMap(ByVal hashMap As HashMap)
        Me.f_hashMap = hashMap
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function

        Private Function jimpl_DomDocumentMappingInterface_toXmlDoc_1() As Document Implements DomDocumentMappingInterface.toXmlDoc
            Return Me.toXmlDoc()
        End Function
    End Class

End Namespace

