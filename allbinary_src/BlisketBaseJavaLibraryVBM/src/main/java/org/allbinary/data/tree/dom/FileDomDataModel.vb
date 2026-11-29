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

    Public Class FileDomDataModel
        Implements DomNodeInterface
        Public f_file As AbFile
    

        Public Sub New(ByVal file As AbFile)
        Me.f_file = file
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document As Document) As Node
        Dim tableMappingInterface As TableMappingInterface = CType(New FileTableMapping(Me.f_file), TableMappingInterface)
        Dim hashMap As HashMap = tableMappingInterface.toHashMap()
        Return ModDomHelper.createNodeWithValueNodes(document, "file", hashMap)
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

