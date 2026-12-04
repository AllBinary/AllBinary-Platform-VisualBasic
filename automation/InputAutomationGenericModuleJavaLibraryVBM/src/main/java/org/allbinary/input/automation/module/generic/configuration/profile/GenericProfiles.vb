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

    Public Class GenericProfiles
        Implements DomNodeInterface, DomDocumentMappingInterface
        Public f_logUtil As LogUtil
        Public f_hashMap As HashMap
        Public f_profilesDefaultListModelHelper As DefaultListModelHelper
        Public f_fileName As String
        Public Const f_DEFAULT_PROFILES_PATH As String = "./modules/configs/profiles/"
        Public Shared f_DEFAULT_PROFILE_ACTIONS_PATH As String
        Public Shared f_DEFAULT_FILE As String

        Shared Sub New()
            GenericProfiles.f_DEFAULT_PROFILE_ACTIONS_PATH = JR.str(GenericProfiles.f_DEFAULT_PROFILES_PATH) & "actions/"
            GenericProfiles.f_DEFAULT_FILE = JR.str(GenericProfiles.f_DEFAULT_PROFILES_PATH) & "profiles.xml"
        End Sub

        Private Sub jfields_GenericProfiles()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal fileName As String)
            Me.jfields_GenericProfiles()
        Me.f_fileName = fileName
        Me.f_profilesDefaultListModelHelper = New DefaultListModelHelper()
        Me.f_hashMap = StdUtil.getInstance().createHashMap()
        If New File(fileName).isFile() Then
            Dim bytes As SByte() = New SByte((100000) - 1) {}
            Dim idFile As FileInputStream = New FileInputStream(fileName)
            Dim length As Integer = idFile.read(bytes)
            Dim data As String = JString.newString(bytes)
            Dim endIndex As Integer = JString.lastIndexOf(data, AscW(">"c))
            Dim document_ As Document = DomDocumentHelper.create(JString.substring(data, 0, endIndex + 1))
            Dim nodeList As NodeList = document_.getElementsByTagName(GenericProfilesData.f_NAME)
            Me.f_logUtil.putF("Number Of Profiles Specified: " & JR.str(nodeList.getLength()), Me, "Contructor")
            If nodeList IsNot Nothing Then
                Me.initProfiles(nodeList.item(0))
            Else
                Throw JR.toThrow(New JException(JR.str(GenericProfileActionData.f_NAME) & " Name Node Node Children"))
            End If
            Me.f_logUtil.putF("Loaded: " & JR.str(Me.f_hashMap.size()) & " Configuration Profile Actions", Me, "Contructor")
        Else
            Me.f_logUtil.putF("No Generic Profile: " & JR.str(fileName), Me, "Contructor")
        End If
        Me.getDefaultListModelHelper().initDefaultModelList()
        End Sub
    

        Public Overloads Sub initProfiles(ByVal node_ As Node)
        Dim nodeList As NodeList = node_.getChildNodes()
        If True Then
        Dim index As Integer = 0
        Do While index < nodeList.getLength()
            Dim profileNameNode As Node = nodeList.item(index)
            If profileNameNode.getNodeName().compareTo(GenericProfileData.f_NAME) = 0 Then
                Dim genericProfile_ As GenericProfile = New GenericProfile(profileNameNode)
                Me.f_hashMap.put(genericProfile_.getName(), genericProfile_)
                Me.getDefaultListModelHelper().add(genericProfile_.getName())
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Function getDefaultListModelHelper() As DefaultListModelHelper
        Return Me.f_profilesDefaultListModelHelper
        End Function
    

        Public Overridable Overloads Function [get](ByVal name As String) As GenericProfile
        Dim genericProfile_ As GenericProfile = CType(Me.f_hashMap.[get](name), GenericProfile)
        If genericProfile_ Is Nothing Then
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF("No Generic Profile Named: " & JR.str(name) & " availability was: " & JR.str(Me.f_hashMap), Me, commonStrings_.f_GET)
        End If
        Return genericProfile_
        End Function
    

        Public Overridable Overloads Sub add(ByVal name As String)
        Me.f_hashMap.put(name, New GenericProfile(name))
        Me.getDefaultListModelHelper().add(name)
        Me.getDefaultListModelHelper().initDefaultModelList()
        Me.save()
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal name As String)
        Me.f_hashMap.remove(name)
        Me.getDefaultListModelHelper().remove(name)
        Me.getDefaultListModelHelper().initDefaultModelList()
        Me.save()
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = document_.createElement(GenericProfilesData.f_NAME)
        Dim [set] As [Set] = Me.f_hashMap.keySet()
        Dim nameArray As Object() = [set].toArray()
        Dim size As Integer = nameArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim genericProfile_ As GenericProfile = CType(Me.f_hashMap.[get](CType(nameArray(index), String)), GenericProfile)
            node_.appendChild(genericProfile_.toXmlNode(document_))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return node_
        End Function
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Dim document_ As Document = DomDocumentHelper.create()
        Dim node_ As Node = Me.toXmlNode(document_)
        document_.appendChild(node_)
        Return document_
        End Function
    

        Public Overridable Overloads Sub save()
        Dim idFile As FileOutputStream = New FileOutputStream(Me.f_fileName)
        Dim idOutData As DataOutputStream = New DataOutputStream(idFile)
        Dim documentString As String = XmlDocumentHelper.toString(Me.toXmlDoc())
        idOutData.writeBytes(documentString)
        End Sub

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function

        Private Function jimpl_DomDocumentMappingInterface_toXmlDoc_1() As Document Implements DomDocumentMappingInterface.toXmlDoc
            Return Me.toXmlDoc()
        End Function
    End Class

End Namespace

