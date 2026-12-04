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

    Public Class CssPropertyView
        Implements DomNodeInterface
        Public f_commonStrings As CommonStrings
        Public f_cssProperty As CssProperty

        Private Sub jfields_CssPropertyView()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal name As String)
            Me.jfields_CssPropertyView()
        Me.f_cssProperty = New CssProperty(name)
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            Me.jfields_CssPropertyView()
        Me.f_cssProperty = New CssProperty(node_)
        End Sub
    

        Public Sub New(ByVal cssProperty_ As CssProperty)
            Me.jfields_CssPropertyView()
        Me.f_cssProperty = cssProperty_
        End Sub
    

        Public Overridable Overloads Function getProperty() As CssProperty
        Return Me.f_cssProperty
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Return Me.f_cssProperty.toXmlNode(document_)
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

