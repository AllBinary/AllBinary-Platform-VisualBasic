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

    Public Class TimeCreatedView
        Implements DomNodeInterface
        Public f_timeCreated As TimeCreated
    

        Public Sub New(ByVal timeCreated As TimeCreated)
        Me.setTimeCreated(timeCreated)
        End Sub
    

        Public Sub New(ByVal node As Node)
        Me.setTimeCreated(New TimeCreated(DomNodeHelper.getTextNodeValue(node)))
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document As Document) As Node
        Return ModDomHelper.createTextNode(document, EntryData.getInstance().f_TIMECREATED, JR.toString(Me.getTimeCreated()))
        End Function
    

        Public Overridable Overloads Function getTimeCreated() As TimeCreated
        Return Me.f_timeCreated
        End Function
    

        Public Overridable Overloads Sub setTimeCreated(ByVal timeCreated As TimeCreated)
        Me.f_timeCreated = timeCreated
        End Sub

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

