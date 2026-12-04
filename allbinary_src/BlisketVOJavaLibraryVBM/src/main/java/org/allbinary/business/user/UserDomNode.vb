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

    Public Class UserDomNode
        Implements DomNodeInterface
        Public f_dataMappingInterface As TableMappingInterface
    

        Public Sub New(ByVal dataMappingInterface As TableMappingInterface)
        Me.f_dataMappingInterface = dataMappingInterface
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim EMPTY_STRING As String = StringUtil.getInstance().f_EMPTY_STRING
        Dim hashMap As HashMap = Me.f_dataMappingInterface.toHashMap()
        hashMap.put(EntryData.getInstance().f_LASTMODIFIED, EMPTY_STRING)
        hashMap.put(EntryData.getInstance().f_ENCRYPTION, EMPTY_STRING)
        hashMap.put(UserData.f_PASSWORD, EMPTY_STRING)
        Return ModDomHelper.createNameValueNodes(document_, UserData.f_NAME, hashMap)
        End Function
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Return Nothing
        End Function
    

        Public Overridable Overloads Function view() As String
        Return Nothing
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

