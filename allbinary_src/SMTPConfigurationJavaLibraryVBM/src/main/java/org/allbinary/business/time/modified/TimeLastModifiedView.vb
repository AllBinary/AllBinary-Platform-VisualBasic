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

    Public Class TimeLastModifiedView
        Implements DomNodeInterface
        Public f_timeLastModified As TimeLastModified
    

        Public Sub New(ByVal timeLastModified_ As TimeLastModified)
        Me.setTimeLastModified(timeLastModified_)
        End Sub
    

        Public Sub New(ByVal node_ As Node)
        Me.setTimeLastModified(New TimeLastModified(DomNodeHelper.getTextNodeValue(node_)))
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Return ModDomHelper.createTextNode(document_, EntryData.getInstance().f_TIMECREATED, JR.toString(Me.getTimeLastModified()))
        End Function
    

        Public Overridable Overloads Function getTimeLastModified() As TimeLastModified
        Return Me.f_timeLastModified
        End Function
    

        Public Overridable Overloads Sub setTimeLastModified(ByVal timeLastModified_ As TimeLastModified)
        Me.f_timeLastModified = timeLastModified_
        End Sub

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

