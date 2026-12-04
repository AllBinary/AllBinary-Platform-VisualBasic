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

    Public Class LogConfig
        Public f_isEnabled As Boolean
        Public f_name As String
        Public f_description As String
        Public f_path As String
        Public f_fileName As String
    

        Public Sub New(ByVal aName As String, ByVal aDescription As String, ByVal aPath As String, ByVal aFileName As String)
        Me.f_isEnabled = False
        Me.f_name = aName
        Me.f_description = aDescription
        Me.f_path = aPath
        Me.f_fileName = aFileName
        End Sub
    

        Public Sub New(ByVal node_ As Node)
        Dim enabledValueNode As Node = DomSearchHelper.getNode(EntryData.getInstance().f_ENABLE, node_.getChildNodes())
        Dim isEnabledString As String = DomNodeHelper.getTextNodeValue(enabledValueNode)
        Me.f_isEnabled = BooleanUtil.getInstance().getFromString(isEnabledString)
        Dim logConfigData_ As LogConfigData = LogConfigData.getInstance()
        Dim nameValueNode As Node = DomSearchHelper.getNode(logConfigData_.f_NAME, node_.getChildNodes())
        Me.f_name = DomNodeHelper.getTextNodeValue(nameValueNode)
        Dim descriptionValueNode As Node = DomSearchHelper.getNode(logConfigData_.f_DESCRIPTION, node_.getChildNodes())
        Me.f_description = DomNodeHelper.getTextNodeValue(descriptionValueNode)
        Dim fileValueNode As Node = DomSearchHelper.getNode(logConfigData_.f_FILE, node_.getChildNodes())
        Me.f_fileName = DomNodeHelper.getTextNodeValue(fileValueNode)
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function isEnabled() As Boolean
        Return Me.f_isEnabled
        End Function
    

        Public Overridable Overloads Sub enable()
        Me.f_isEnabled = True
        End Sub
    

        Public Overridable Overloads Sub disable()
        Me.f_isEnabled = False
        End Sub
    

        Public Overridable Overloads Function getDescription() As String
        Return Me.f_description
        End Function
    

        Public Overridable Overloads Function getFileName() As String
        Return Me.f_fileName
        End Function
    

        Public Overridable Overloads Sub setName(ByVal value As String)
        Me.f_name = value
        End Sub
    

        Public Overridable Overloads Sub setDescription(ByVal value As String)
        Me.f_description = value
        End Sub
    

        Public Overridable Overloads Sub setPath(ByVal value As String)
        Me.f_path = value
        End Sub
    

        Public Overridable Overloads Sub setFileName(ByVal value As String)
        Me.f_fileName = value
        End Sub
    

        Public Overloads Function getDoc() As Document
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(URLGLOBALS.getWebappPath())
        stringBuffer.append(PATH_GLOBALS.getInstance().f_INIT_PATH)
        stringBuffer.append(Me.getFileName())
        Dim file_ As AbFile = AbFile.createAbFile(JR.toString(stringBuffer))
        Dim document_ As Document = DomDocumentHelper.create(New AbFileLocalInputStream(file_))
        Return document_
        End Function
    

        Public Overridable Overloads Function getTypeVector() As BasicArrayList
        Dim logKeyVector As BasicArrayList = New BasicArrayListD()
        Dim document_ As Document = Me.getDoc()
        Dim logConfigTypesNodeList As NodeList = document_.getElementsByTagName(LogConfigTypesData.getInstance().f_NAME)
        Dim logConfigTypesNode As Node = logConfigTypesNodeList.item(0)
        Dim logConfigTypeNodeVector As BasicArrayList = DomSearchHelper.getAllNodes(LogConfigTypeData.getInstance().f_NAME, logConfigTypesNode.getChildNodes())
        Dim size As Integer = logConfigTypeNodeVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim node_ As Node = CType(logConfigTypeNodeVector.[get](i), Node)
            Dim logType As LogConfigType = LogConfigTypes.getInstance(node_)
            logKeyVector.add(logType)
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Return logKeyVector
        End Function
    End Class

End Namespace

